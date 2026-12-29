Imports System.Collections.Generic
Imports System.Data
Imports Microsoft.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms

Public Class Nodo

    Private NotInheritable Class ModoArbolTag
        Public ReadOnly Modo As Integer
        Public Sub New(ByVal modo As Integer)
            Me.Modo = modo
        End Sub
    End Class

    Public Const NODO_CARGA_PENDIENTE_KEY As String = "__LAZY_LOAD__"
    Private Const PROFUNDIDAD_INICIAL_LAZY As Integer = 2

    Private Shared ReadOnly _cacheLock As New Object()
    Private Shared _cacheRaizActivos As TreeNode = Nothing
    Private Shared _cacheRaizTodos As TreeNode = Nothing
    Private Shared _cacheRaizMantSi As TreeNode = Nothing
    Private Shared _dicRaizActivos As Dictionary(Of String, TreeNode) = Nothing
    Private Shared _dicRaizTodos As Dictionary(Of String, TreeNode) = Nothing
    Private Shared _dicRaizMantSi As Dictionary(Of String, TreeNode) = Nothing
    Private Shared ReadOnly _modoPorRaiz As New System.Runtime.CompilerServices.ConditionalWeakTable(Of TreeNode, ModoArbolTag)()

    Public Shared Sub InvalidarCacheNodos()
        SyncLock _cacheLock
            _cacheRaizActivos = Nothing
            _cacheRaizTodos = Nothing
            _cacheRaizMantSi = Nothing
            _dicRaizActivos = Nothing
            _dicRaizTodos = Nothing
            _dicRaizMantSi = Nothing
        End SyncLock
    End Sub

    Private Shared Function ConstruirIndiceNodos(ByVal raiz As TreeNode) As Dictionary(Of String, TreeNode)
        Dim dic As New Dictionary(Of String, TreeNode)(StringComparer.OrdinalIgnoreCase)
        If raiz Is Nothing Then Return dic
        Dim pila As New Stack(Of TreeNode)()
        pila.Push(raiz)
        While pila.Count > 0
            Dim actual As TreeNode = pila.Pop()
            If Not String.IsNullOrEmpty(actual.Name) AndAlso actual.Name <> NODO_CARGA_PENDIENTE_KEY AndAlso Not dic.ContainsKey(actual.Name) Then
                dic(actual.Name) = actual
            End If
            For i As Integer = actual.Nodes.Count - 1 To 0 Step -1
                pila.Push(actual.Nodes(i))
            Next
        End While
        Return dic
    End Function

    Private Shared Sub GuardarCacheArbol(ByVal modo As Integer, ByVal raizCompleta As TreeNode)
        If raizCompleta Is Nothing OrElse raizCompleta.Nodes.Count = 0 Then Exit Sub
        Dim clon As TreeNode = DirectCast(raizCompleta.Clone(), TreeNode)
        Dim dic As Dictionary(Of String, TreeNode) = ConstruirIndiceNodos(clon)
        SyncLock _cacheLock
            Select Case modo
                Case 2
                    _cacheRaizTodos = clon
                    _dicRaizTodos = dic
                Case 3
                    _cacheRaizMantSi = clon
                    _dicRaizMantSi = dic
                Case Else
                    _cacheRaizActivos = clon
                    _dicRaizActivos = dic
            End Select
        End SyncLock
    End Sub

    Private Shared Function ObtenerRaizCache(ByVal modo As Integer) As TreeNode
        SyncLock _cacheLock
            Select Case modo
                Case 2 : Return _cacheRaizTodos
                Case 3 : Return _cacheRaizMantSi
                Case Else : Return _cacheRaizActivos
            End Select
        End SyncLock
    End Function

    Private Shared Function ObtenerNodoCachePorId(ByVal idNodo As String, ByVal modo As Integer) As TreeNode
        If String.IsNullOrEmpty(idNodo) Then Return Nothing
        SyncLock _cacheLock
            Dim dic As Dictionary(Of String, TreeNode) = Nothing
            Select Case modo
                Case 2 : dic = _dicRaizTodos
                Case 3 : dic = _dicRaizMantSi
                Case Else : dic = _dicRaizActivos
            End Select
            If dic Is Nothing Then Return Nothing
            Dim encontrado As TreeNode = Nothing
            dic.TryGetValue(idNodo, encontrado)
            Return encontrado
        End SyncLock
    End Function

    Private Shared Sub RegistrarModoRaiz(ByVal nodoRaiz As TreeNode, ByVal modo As Integer)
        If nodoRaiz Is Nothing Then Exit Sub
        _modoPorRaiz.Remove(nodoRaiz)
        _modoPorRaiz.Add(nodoRaiz, New ModoArbolTag(modo))
    End Sub

    Private Shared Sub CopiarHijosDiferido(ByVal origen As TreeNode, ByVal destino As TreeNode, ByVal modo As Integer, ByVal profundidad As Integer)
        If origen Is Nothing OrElse destino Is Nothing Then Exit Sub
        If destino.Name = "1" Then RegistrarModoRaiz(destino, modo)
        destino.Nodes.Clear()
        If origen.Nodes.Count = 0 Then Exit Sub

        If profundidad <= 0 Then
            destino.Nodes.Add(New TreeNode(String.Empty) With {.Name = NODO_CARGA_PENDIENTE_KEY, .Tag = modo})
            Exit Sub
        End If

        Dim listaHijos As New List(Of TreeNode)(origen.Nodes.Count)
        For Each hijo As TreeNode In origen.Nodes
            Dim clon As New TreeNode(hijo.Text) With {.Name = hijo.Name}
            If profundidad > 1 Then
                CopiarHijosDiferido(hijo, clon, modo, profundidad - 1)
            ElseIf hijo.Nodes.Count > 0 Then
                clon.Nodes.Add(New TreeNode(String.Empty) With {.Name = NODO_CARGA_PENDIENTE_KEY, .Tag = modo})
            End If
            listaHijos.Add(clon)
        Next
        destino.Nodes.AddRange(listaHijos.ToArray())
    End Sub

    Public Shared Sub AlExpandirNodoDiferido(ByVal sender As Object, ByVal e As TreeViewCancelEventArgs)
        If e Is Nothing OrElse e.Node Is Nothing Then Exit Sub
        MaterializarHijosSiPendiente(TryCast(sender, TreeView), e.Node)
    End Sub

    Private Shared Sub MaterializarHijosSiPendiente(ByVal arbol As TreeView, ByVal nodo As TreeNode)
        If nodo Is Nothing OrElse nodo.Nodes.Count <> 1 Then Exit Sub
        Dim placeholder As TreeNode = nodo.Nodes(0)
        If placeholder.Name <> NODO_CARGA_PENDIENTE_KEY Then Exit Sub

        Dim modo As Integer = 1
        If TypeOf placeholder.Tag Is Integer Then
            modo = CInt(placeholder.Tag)
        End If

        Dim origenReal As TreeNode = ObtenerNodoCachePorId(nodo.Name, modo)
        If arbol IsNot Nothing Then arbol.BeginUpdate()
        Try
            If origenReal IsNot Nothing Then
                CopiarHijosDiferido(origenReal, nodo, modo, PROFUNDIDAD_INICIAL_LAZY)
                If arbol IsNot Nothing AndAlso arbol.CheckBoxes AndAlso nodo.Checked Then
                    For Each h As TreeNode In nodo.Nodes
                        If h.Name <> NODO_CARGA_PENDIENTE_KEY Then h.Checked = True
                    Next
                End If
            Else
                nodo.Nodes.Clear()
            End If
        Finally
            If arbol IsNot Nothing Then arbol.EndUpdate()
        End Try
    End Sub

    Private Shared Function ResolverModoDeArbol(ByVal arbol As TreeView, ByVal modoFallback As Integer) As Integer
        If arbol IsNot Nothing AndAlso arbol.Nodes.Count > 0 Then
            Dim tagModo As ModoArbolTag = Nothing
            If _modoPorRaiz.TryGetValue(arbol.Nodes(0), tagModo) AndAlso tagModo IsNot Nothing Then
                Return tagModo.Modo
            End If
        End If
        If modoFallback = 3 Then Return 3
        If modoFallback = 2 Then Return 2
        Return 1
    End Function

    Public Shared Function MaterializarNodoPorId(ByVal arbol As TreeView, ByVal idNodo As String, Optional ByVal modoHint As Integer = 0) As TreeNode
        If arbol Is Nothing OrElse String.IsNullOrEmpty(idNodo) Then Return Nothing
        Utilitarios.ConfigurarTreeViewModerno(arbol)

        Dim encontrados() As TreeNode = arbol.Nodes.Find(idNodo, True)
        If encontrados IsNot Nothing AndAlso encontrados.Length > 0 Then
            Return encontrados(0)
        End If

        Dim modo As Integer = ResolverModoDeArbol(arbol, modoHint)
        Dim objetivoCache As TreeNode = ObtenerNodoCachePorId(idNodo, modo)
        If objetivoCache Is Nothing Then Return Nothing

        Dim ruta As New Stack(Of String)()
        Dim cursor As TreeNode = objetivoCache
        While cursor IsNot Nothing AndAlso cursor.Parent IsNot Nothing
            ruta.Push(cursor.Name)
            cursor = cursor.Parent
        End While

        If arbol.Nodes.Count = 0 Then Return Nothing
        Dim actual As TreeNode = arbol.Nodes(0)
        If ruta.Count > 0 AndAlso String.Equals(actual.Name, ruta.Peek(), StringComparison.OrdinalIgnoreCase) Then
            ruta.Pop()
        End If

        While ruta.Count > 0 AndAlso actual IsNot Nothing
            MaterializarHijosSiPendiente(arbol, actual)
            Dim buscadoId As String = ruta.Pop()
            Dim siguiente As TreeNode = Nothing
            For Each h As TreeNode In actual.Nodes
                If String.Equals(h.Name, buscadoId, StringComparison.OrdinalIgnoreCase) Then
                    siguiente = h
                    Exit For
                End If
            Next
            actual = siguiente
        End While

        Return actual
    End Function

    Public Shared Function EsDescendienteOIgualEnCache(ByVal idAncestro As String, ByVal idPosibleDestino As String, Optional ByVal modo As Integer = 2) As Boolean
        If String.IsNullOrWhiteSpace(idAncestro) OrElse String.IsNullOrWhiteSpace(idPosibleDestino) Then Return False
        If String.Equals(idAncestro.Trim(), idPosibleDestino.Trim(), StringComparison.OrdinalIgnoreCase) Then Return True
        Dim origen As TreeNode = ObtenerNodoCachePorId(idAncestro.Trim(), modo)
        If origen Is Nothing Then Return False
        Dim pila As New Stack(Of TreeNode)()
        pila.Push(origen)
        While pila.Count > 0
            Dim cur As TreeNode = pila.Pop()
            If String.Equals(cur.Name, idPosibleDestino.Trim(), StringComparison.OrdinalIgnoreCase) Then Return True
            For Each h As TreeNode In cur.Nodes
                pila.Push(h)
            Next
        End While
        Return False
    End Function

    ''' <summary>
    ''' Precalienta en segundo plano las cachés principales del árbol de nodos y personal para acelerar la apertura de formularios MDI.
    ''' </summary>
    Public Shared Sub PrecalentarCachesAsync()
        System.Threading.Tasks.Task.Run(Sub()
                                            Try
                                                Dim nd As New Nodo()
                                                Dim dummy As New TreeNode("Cambiaso Hnos. S.A.C.") With {.Name = "1"}
                                                nd.CargarArbolSilencioso(dummy, False)
                                                Dim dummyMant As New TreeNode("Cambiaso Hnos. S.A.C.") With {.Name = "1"}
                                                nd.CargarArbolSilencioso(dummyMant, True)
                                                OT.ObtenerColeccionAutocompletarPersonal()
                                            Catch ex As Exception
                                                RegistroErrores.RegistrarError(ex, "Precalentamiento de Caché de Nodos")
                                            End Try
                                        End Sub)
    End Sub

    Private Sub CargarArbolSilencioso(ByVal nodo As TreeNode, ByVal soloMantSi As Boolean)
        If nodo Is Nothing Then Exit Sub
        Dim conexion As New Conexion
        Using cnx As New SqlConnection
            conexion.Conectar(cnx)
            Dim visitados As New HashSet(Of Integer)()
            Dim modo As Integer = If(soloMantSi, 3, 1)
            If Not CargarArbolEnUnViaje(nodo, cnx, modo, visitados) Then
                CargarHijosConConexion(nodo, cnx, modo, visitados)
            End If
            If nodo.Name = "1" AndAlso nodo.Nodes.Count > 0 Then
                GuardarCacheArbol(modo, nodo)
            End If
        End Using
    End Sub

    Private Sub CargarArbolPorModo(ByVal nodo As TreeNode, ByVal modo As Integer, ByVal contextoError As String)
        If nodo Is Nothing Then Exit Sub

        Dim cacheRoot As TreeNode = If(nodo.Name = "1", ObtenerRaizCache(modo), Nothing)
        If cacheRoot IsNot Nothing Then
            CopiarHijosDiferido(cacheRoot, nodo, modo, PROFUNDIDAD_INICIAL_LAZY)
            Exit Sub
        End If

        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Dim visitados As New HashSet(Of Integer)()
                If nodo.Name = "1" Then
                    Dim raizCompleta As New TreeNode(nodo.Text) With {.Name = "1"}
                    If Not CargarArbolEnUnViaje(raizCompleta, cnx, modo, visitados) Then
                        CargarHijosConConexion(raizCompleta, cnx, modo, visitados)
                    End If
                    If raizCompleta.Nodes.Count > 0 Then
                        GuardarCacheArbol(modo, raizCompleta)
                        CopiarHijosDiferido(raizCompleta, nodo, modo, PROFUNDIDAD_INICIAL_LAZY)
                    End If
                Else
                    If Not CargarArbolEnUnViaje(nodo, cnx, modo, visitados) Then
                        CargarHijosConConexion(nodo, cnx, modo, visitados)
                    End If
                End If
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, contextoError)
        End Try
    End Sub

    Public Sub CRG_NODO_HIJO(ByRef nodo As TreeNode)
        CargarArbolPorModo(nodo, 1, "Cargar Hijos de Nodo")
    End Sub

    Private Function CargarArbolEnUnViaje(ByVal nodoRaiz As TreeNode, ByVal cnx As SqlConnection, ByVal modo As Integer, ByVal visitados As HashSet(Of Integer)) As Boolean
        If nodoRaiz Is Nothing OrElse cnx Is Nothing Then Return False
        Dim idRaiz As Integer = 0
        If Not Integer.TryParse(If(nodoRaiz.Name, String.Empty).Trim(), idRaiz) Then Return False

        Try
            Dim sql As String
            Select Case modo
                Case 2
                    sql = "SELECT idnodo, ISNULL(nodo_padre, 0) AS nodo_padre, desc_nodo FROM nodo ORDER BY desc_nodo"
                Case 3
                    sql = "SELECT idnodo, ISNULL(nodo_padre, 0) AS nodo_padre, desc_nodo FROM nodo WHERE estado_nodo = 1 AND aplica_mantencion = 1 ORDER BY desc_nodo"
                Case Else
                    sql = "SELECT idnodo, ISNULL(nodo_padre, 0) AS nodo_padre, desc_nodo FROM nodo WHERE estado_nodo = 1 ORDER BY desc_nodo"
            End Select

            Dim mapaHijos As New Dictionary(Of Integer, List(Of (Id As Integer, Desc As String)))()
            Using cmd As New SqlCommand(sql, cnx)
                Using dr As SqlDataReader = cmd.ExecuteReader()
                    While dr.Read()
                        Dim idHijo As Integer = If(IsDBNull(dr(0)), 0, Convert.ToInt32(dr(0)))
                        Dim idPadre As Integer = If(IsDBNull(dr(1)), 0, Convert.ToInt32(dr(1)))
                        Dim desc As String = If(IsDBNull(dr(2)), String.Empty, dr(2).ToString())
                        Dim lista As List(Of (Id As Integer, Desc As String)) = Nothing
                        If Not mapaHijos.TryGetValue(idPadre, lista) Then
                            lista = New List(Of (Id As Integer, Desc As String))()
                            mapaHijos(idPadre) = lista
                        End If
                        lista.Add((idHijo, desc))
                    End While
                End Using
            End Using

            PoblarSubArbolEnMemoria(nodoRaiz, idRaiz, mapaHijos, visitados)
            Return True
        Catch ex As Exception
            RegistroErrores.RegistrarError(ex, "Cargar Árbol de Nodos en Un Viaje (Modo " & modo.ToString() & ")")
            nodoRaiz.Nodes.Clear()
            If visitados IsNot Nothing Then visitados.Clear()
            Return False
        End Try
    End Function

    Private Sub PoblarSubArbolEnMemoria(ByVal nodoPadre As TreeNode, ByVal idPadre As Integer, ByVal mapaHijos As Dictionary(Of Integer, List(Of (Id As Integer, Desc As String))), ByVal visitados As HashSet(Of Integer))
        If visitados IsNot Nothing AndAlso Not visitados.Add(idPadre) Then Exit Sub
        Dim hijos As List(Of (Id As Integer, Desc As String)) = Nothing
        If Not mapaHijos.TryGetValue(idPadre, hijos) OrElse hijos.Count = 0 Then Exit Sub

        Dim listaNodos As New List(Of TreeNode)(hijos.Count)
        For Each h In hijos
            Dim tn As New TreeNode(h.Desc) With {.Name = h.Id.ToString()}
            PoblarSubArbolEnMemoria(tn, h.Id, mapaHijos, visitados)
            listaNodos.Add(tn)
        Next
        nodoPadre.Nodes.AddRange(listaNodos.ToArray())
    End Sub

    Private Sub CargarHijosConConexion(ByVal nodoPadre As TreeNode, ByVal cnx As SqlConnection, ByVal modo As Integer, ByVal visitados As HashSet(Of Integer))
        If nodoPadre Is Nothing Then Exit Sub
        Dim idPadre As Integer = 0
        If Not Integer.TryParse(If(nodoPadre.Name, String.Empty).Trim(), idPadre) Then Exit Sub
        If visitados IsNot Nothing AndAlso Not visitados.Add(idPadre) Then Exit Sub

        Dim spName As String = "CRG_NODOS_ACTIVOS"
        If modo = 2 Then
            spName = "CRG_NODOS_TODOS"
        ElseIf modo = 3 Then
            spName = "CRG_NODOS_MANT_SI"
        End If

        Dim hijos As New List(Of (Id As String, Desc As String))()
        Using cmd As New SqlCommand(spName, cnx)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@nodo_padre", idPadre)
            Using dr As SqlDataReader = cmd.ExecuteReader()
                While dr.Read()
                    hijos.Add((dr("idnodo").ToString().Trim(), dr("desc_nodo").ToString()))
                End While
            End Using
        End Using

        Dim listaNodosHijos As New List(Of TreeNode)(hijos.Count)
        For Each h In hijos
            Dim nodoHijo As New TreeNode()
            nodoHijo.Text = h.Desc
            nodoHijo.Name = h.Id
            listaNodosHijos.Add(nodoHijo)
            CargarHijosConConexion(nodoHijo, cnx, modo, visitados)
        Next
        nodoPadre.Nodes.AddRange(listaNodosHijos.ToArray())
    End Sub

    Public Sub CRG_TAREAS_MP(ByVal nodo_padre As String, ByVal tipo_mp As String, ByRef DS As DataSet)
        If DS Is Nothing Then DS = New DataSet()
        Dim idNodoPadre As Integer = 0
        If Not Integer.TryParse(If(nodo_padre, String.Empty).Trim(), idNodoPadre) Then Exit Sub
        Dim conexion As New Conexion

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_TAREAS_NODO_MP", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", idNodoPadre)
                    DA.SelectCommand.Parameters.AddWithValue("@tipo_mp", If(tipo_mp, String.Empty))
                    DA.Fill(DS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cr Tarea MP")
        End Try
    End Sub

    Public Function CRG_NODOS_DST() As DataSet
        Dim ds_result As New DataSet
        Dim conexion As New Conexion

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using da As New SqlDataAdapter("CRG_NODOS_DST", cnx)
                    da.SelectCommand.CommandType = CommandType.StoredProcedure
                    da.Fill(ds_result)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Dataset de Nodos")
        End Try

        Return ds_result
    End Function

    Public Function CRG_NODOS_TODOS(ByVal id_nodo As Integer) As DataSet
        Dim ds_result As New DataSet
        Dim conexion As New Conexion

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using da As New SqlDataAdapter("CRG_NODOS_TODOS", cnx)
                    da.SelectCommand.CommandType = CommandType.StoredProcedure
                    da.SelectCommand.Parameters.AddWithValue("@nodo_padre", id_nodo)
                    da.Fill(ds_result, "nodo")
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Todos los Nodos")
        End Try
        Return ds_result
    End Function

    Public Sub CRG_NODO_HIJO_TODOS(ByRef nodo As TreeNode)
        CargarArbolPorModo(nodo, 2, "Cargar Hijos Todos los Nodos")
    End Sub

    Public Sub CRG_NODO_MANT_SI(ByRef nodo As TreeNode)
        CargarArbolPorModo(nodo, 3, "Cargar Hijos con Mantención")
    End Sub

    Public Sub CRG_TAREAS_NODO(ByVal id_nodo_padre As String, ByVal tipo_mp As String, ByRef DS As DataSet)
        Dim conexion As New Conexion
        Dim idPadreInt As Integer = 0
        If Not Integer.TryParse(If(id_nodo_padre, String.Empty).Trim(), idPadreInt) Then Return

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_TAREAS_NODO", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", idPadreInt)
                    DA.SelectCommand.Parameters.AddWithValue("@tipo_mp", If(tipo_mp, String.Empty))

                    DA.Fill(DS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cr Tarea Nodo")
        End Try
    End Sub

    Public Function NUEVO_ID_NODO() As String
        Dim conexion As New Conexion
        Dim id_nodo As String = ""
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("NUEVO_ID_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() AndAlso Not IsDBNull(DR(0)) Then
                            id_nodo = DR(0).ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Nuev I Nodo")
        End Try

        Return id_nodo
    End Function

    Public Structure ImpactoNodoResumen
        Public Subnodos As Integer
        Public Ots As Integer
        Public Preventivas As Integer
        Public DatosTecnicos As Integer
        Public Tareas As Integer
        Public Componentes As Integer
        Public Pedidos As Integer
        Public ReadOnly Property TotalDependencias As Integer
            Get
                Return Subnodos + Ots + Preventivas + DatosTecnicos + Tareas + Componentes + Pedidos
            End Get
        End Property
    End Structure

    Public Function ObtenerResumenImpactoNodo(ByVal idNodoInt As Integer) As ImpactoNodoResumen
        Dim res As New ImpactoNodoResumen()
        If idNodoInt <= 0 Then Return res
        Try
            Using cnx As New SqlConnection
                Dim conexion As New Conexion
                conexion.Conectar(cnx)
                Dim tieneOtNodos As Boolean = False
                Using cmdObj As New SqlCommand("SELECT OBJECT_ID('dbo.ot_nodos','U')", cnx)
                    tieneOtNodos = Not IsDBNull(cmdObj.ExecuteScalar())
                End Using
                Dim sqlOtExtra As String = If(tieneOtNodos, " + (SELECT COUNT(*) FROM dbo.ot_nodos WHERE idnodo = @id AND es_principal = 0)", String.Empty)
                Dim sql As String =
                    "SELECT " &
                    "(SELECT COUNT(*) FROM dbo.nodo WHERE nodo_padre = @id) AS subnodos, " &
                    "(SELECT COUNT(*) FROM dbo.orden_trabajo WHERE idnodo = @id) + (SELECT COUNT(*) FROM dbo.orden_trabajo_historico WHERE idnodo = @id)" & sqlOtExtra & " AS ots, " &
                    "(SELECT COUNT(*) FROM dbo.mant_preventiva WHERE idnodo = @id) AS mps, " &
                    "(SELECT COUNT(*) FROM dbo.datos_tecnicos_nodo WHERE id_nodo = @id) AS dts, " &
                    "(SELECT COUNT(*) FROM dbo.tareas_nodo WHERE idnodo = @id) AS tareas, " &
                    "(SELECT COUNT(*) FROM dbo.componente WHERE id_nodo = @id) AS comps, " &
                    "(SELECT COUNT(*) FROM dbo.pedidos WHERE idnodo = @id) AS peds;"
                Using cmd As New SqlCommand(sql, cnx)
                    cmd.Parameters.AddWithValue("@id", idNodoInt)
                    Using dr = cmd.ExecuteReader()
                        If dr.Read() Then
                            res.Subnodos = Convert.ToInt32(dr(0))
                            res.Ots = Convert.ToInt32(dr(1))
                            res.Preventivas = Convert.ToInt32(dr(2))
                            res.DatosTecnicos = Convert.ToInt32(dr(3))
                            res.Tareas = Convert.ToInt32(dr(4))
                            res.Componentes = Convert.ToInt32(dr(5))
                            res.Pedidos = Convert.ToInt32(dr(6))
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.RegistrarAdvertencia("Nodos", "ObtenerResumenImpactoNodo", ex.Message)
        End Try
        Return res
    End Function

    Private Shared Function ValidarDuplicadoNodoEnConexion(ByVal cnx As SqlConnection,
                                                           ByVal tx As SqlTransaction,
                                                           ByVal esNuevo As Boolean,
                                                           ByVal idNodoInt As Integer,
                                                           ByVal nodoPadreInt As Integer,
                                                           ByVal descLimpia As String,
                                                           ByVal codRmesLimpio As String,
                                                           ByVal codSapLimpio As String,
                                                           ByRef errMsg As String) As Boolean
        errMsg = String.Empty
        Using cmdDesc As New SqlCommand("SELECT COUNT(1) FROM dbo.nodo WHERE nodo_padre = @padre AND UPPER(LTRIM(RTRIM(desc_nodo))) = UPPER(@desc) AND (@esNuevo = 1 OR idnodo <> @id)", cnx, tx)
            cmdDesc.Parameters.AddWithValue("@padre", nodoPadreInt)
            cmdDesc.Parameters.AddWithValue("@desc", descLimpia)
            cmdDesc.Parameters.AddWithValue("@esNuevo", If(esNuevo, 1, 0))
            cmdDesc.Parameters.AddWithValue("@id", idNodoInt)
            If Convert.ToInt32(cmdDesc.ExecuteScalar()) > 0 Then
                errMsg = String.Format("Ya existe otro ítem con la descripción '{0}' bajo el mismo nodo padre.", descLimpia)
                Return False
            End If
        End Using

        If Not String.IsNullOrWhiteSpace(codRmesLimpio) AndAlso codRmesLimpio <> "0" AndAlso codRmesLimpio <> "-" Then
            Using cmdRmes As New SqlCommand("SELECT TOP 1 desc_nodo FROM dbo.nodo WHERE UPPER(LTRIM(RTRIM(ISNULL(cod_rmes,'')))) = UPPER(@cod) AND (@esNuevo = 1 OR idnodo <> @id)", cnx, tx)
                cmdRmes.Parameters.AddWithValue("@cod", codRmesLimpio)
                cmdRmes.Parameters.AddWithValue("@esNuevo", If(esNuevo, 1, 0))
                cmdRmes.Parameters.AddWithValue("@id", idNodoInt)
                Dim dupR = cmdRmes.ExecuteScalar()
                If dupR IsNot Nothing AndAlso Not IsDBNull(dupR) Then
                    errMsg = String.Format("El código RMES '{0}' ya está asignado al nodo '{1}'.", codRmesLimpio, dupR.ToString().Trim())
                    Return False
                End If
            End Using
        End If

        If Not String.IsNullOrWhiteSpace(codSapLimpio) AndAlso codSapLimpio <> "0" AndAlso codSapLimpio <> "-" Then
            Using cmdSap As New SqlCommand("SELECT TOP 1 desc_nodo FROM dbo.nodo WHERE UPPER(LTRIM(RTRIM(ISNULL(codigo_sap,'')))) = UPPER(@sap) AND (@esNuevo = 1 OR idnodo <> @id)", cnx, tx)
                cmdSap.Parameters.AddWithValue("@sap", codSapLimpio)
                cmdSap.Parameters.AddWithValue("@esNuevo", If(esNuevo, 1, 0))
                cmdSap.Parameters.AddWithValue("@id", idNodoInt)
                Dim dupS = cmdSap.ExecuteScalar()
                If dupS IsNot Nothing AndAlso Not IsDBNull(dupS) Then
                    errMsg = String.Format("El código SAP '{0}' ya está asignado al nodo '{1}'.", codSapLimpio, dupS.ToString().Trim())
                    Return False
                End If
            End Using
        End If

        Return True
    End Function

    Public Sub DelNodo(ByVal id_nodo As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoNodos) Then
            resp = "No posee permisos para eliminar nodos."
            Exit Sub
        End If
        Dim idNodoInt As Integer = 0
        If Not Integer.TryParse(If(id_nodo, String.Empty).Trim(), idNodoInt) OrElse idNodoInt <= 0 Then
            resp = "Debe seleccionar un nodo válido."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                Dim conexion As New Conexion
                conexion.Conectar(cnx)
                Using cmdHijos As New SqlCommand("SELECT COUNT(1) FROM dbo.nodo WHERE nodo_padre = @id_nodo", cnx)
                    cmdHijos.Parameters.AddWithValue("@id_nodo", idNodoInt)
                    If Convert.ToInt32(cmdHijos.ExecuteScalar()) > 0 Then
                        cod_resp = 0
                        resp = "No se puede eliminar el nodo porque tiene sub-nodos o componentes dependientes."
                        Exit Sub
                    End If
                End Using
                Using com As New SqlCommand("DEL_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_nodo", idNodoInt)
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                    Try
                        com.Parameters.AddWithValue("@sesion", If(String.IsNullOrWhiteSpace(sesion), "SISTEMA", sesion.Trim()))
                        Using DR = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), 0, Convert.ToInt32(DR(0)))
                                resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                            End If
                        End Using
                    Catch exParam As SqlException When exParam.Number = 8144
                        com.Parameters.RemoveAt("@sesion")
                        Using DR = com.ExecuteReader()
                            If DR.Read() Then
                                cod_resp = If(IsDBNull(DR(0)), 0, Convert.ToInt32(DR(0)))
                                resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                            End If
                        End Using
                    End Try
                End Using
            End Using
            If cod_resp = 1 Then
                InvalidarCacheNodos()
                FrmResumenes.InvalidarCacheJerarquia()
            End If
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Nodo")
        End Try
    End Sub

    Public Sub IngNodo(ByVal id_nodo As String, ByVal nodo_padre As String, ByVal desc_nodo As String, ByVal nivel As String, ByVal estado_nodo As Boolean, ByVal cod_rmes As String, ByVal sesion As String, ByVal fecha_instalacion As DateTime, ByVal prioridad As String, ByVal cod_sap As String, ByVal aplica_mant As Boolean, ByVal grupo As String, ByRef cod_resp As Integer, ByRef resp As String)
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoNodos) Then
            resp = "No posee permisos para ingresar nodos."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Dim idNodoInt, nodoPadreInt, nivelInt, prioInt As Integer
        If Not Integer.TryParse(If(id_nodo, String.Empty).Trim(), idNodoInt) OrElse
           Not Integer.TryParse(If(nodo_padre, String.Empty).Trim(), nodoPadreInt) OrElse
           Not Integer.TryParse(If(nivel, String.Empty).Trim(), nivelInt) Then
            cod_resp = -1
            resp = "Identificadores de nodo o nivel no válidos."
            Return
        End If
        If Not Integer.TryParse(If(prioridad, String.Empty).Trim(), prioInt) Then
            prioInt = 0
        End If
        Dim descLimpia As String = If(desc_nodo, String.Empty).Trim()
        Dim codRmesLimpio As String = If(cod_rmes, String.Empty).Trim()
        Dim codSapLimpio As String = If(cod_sap, String.Empty).Trim()

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using tx As SqlTransaction = cnx.BeginTransaction()
                    Try
                        If Not ValidarDuplicadoNodoEnConexion(cnx, tx, True, idNodoInt, nodoPadreInt, descLimpia, codRmesLimpio, codSapLimpio, resp) Then
                            tx.Rollback()
                            cod_resp = 0
                            Exit Sub
                        End If
                        Using com As New SqlCommand("ING_NODO", cnx, tx)
                            com.CommandType = CommandType.StoredProcedure

                            com.Parameters.AddWithValue("@id_nodo", idNodoInt)
                            com.Parameters.AddWithValue("@nodo_padre", nodoPadreInt)
                            com.Parameters.AddWithValue("@desc_nodo", descLimpia)
                            com.Parameters.AddWithValue("@nivel", nivelInt)
                            com.Parameters.AddWithValue("@estado_nodo", estado_nodo)
                            com.Parameters.AddWithValue("@cod_rmes", codRmesLimpio)
                            com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                            com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                            Utilitarios.AgregarParametroFecha(com, "@fecha_instalacion", fecha_instalacion)
                            Utilitarios.AgregarParametroFecha(com, "@fecha_creacion", DateTime.Today)
                            com.Parameters.AddWithValue("@prioridad", prioInt)
                            com.Parameters.AddWithValue("@codigo_sap", codSapLimpio)
                            com.Parameters.AddWithValue("@aplica_mantencion", aplica_mant)
                            com.Parameters.AddWithValue("@grupo", If(grupo, String.Empty).Trim())

                            Using DR As SqlDataReader = com.ExecuteReader
                                If DR.Read() Then
                                    cod_resp = If(IsDBNull(DR(0)), 0, Convert.ToInt32(DR(0)))
                                    resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                                End If
                            End Using
                        End Using
                        If cod_resp = 1 Then
                            tx.Commit()
                        Else
                            tx.Rollback()
                        End If
                    Catch
                        Try
                            tx.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using
            If cod_resp = 1 Then
                InvalidarCacheNodos()
                FrmResumenes.InvalidarCacheJerarquia()
            End If
        Catch ex As Exception
            cod_resp = -1
            resp = ex.Message
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Nodo")
        End Try
    End Sub

    Public Sub LimpiarFormNodos()
        With FrmAdminNodos
            .txtIDNodoSel.ResetText()
            .txtDescNodoSel.ResetText()
            .txtIDNuevoNodo.ResetText()
            .txtDescNuevoNodo.ResetText()
            .nivel_nodo_padre = 0
            .txtCodRmes.ResetText()
            .txtCodRmesNodoNuevo.ResetText()
            .txtPrioridad.Text = "0"
            .txtPrioridad2.Text = "0"
            .txtCodSap.ResetText()
            .txtCodSap2.ResetText()
            .fecha_instalacion.Value = Now
            .fecha_instalacion2.Value = Now
            .GrpInfoNuevoNodo.Enabled = False
            .form_limpio = True
            If .GrpNodoPadre.Enabled = False Then
                .GrpNodoPadre.Enabled = True
            End If
            .chkModPadre.Checked = False
        End With
    End Sub

    Public Function BuscarNodo(ByVal id_nodo As String) As String
        Dim conexion As New Conexion
        Dim resp As String = ""
        Dim idNodoInt As Integer = 0
        If Not Integer.TryParse(If(id_nodo, String.Empty).Trim(), idNodoInt) Then Return String.Empty
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("BUSCAR_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_nodo", idNodoInt)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() AndAlso Not IsDBNull(DR(0)) Then
                            If Convert.ToInt32(DR(0)) = 1 AndAlso Not IsDBNull(DR(1)) Then
                                resp = DR(1).ToString()
                            End If
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar Nodo")
        End Try

        Return resp
    End Function

    Public Sub UpdNodo(ByVal id_nodo As String, ByVal nodo_padre As String, ByVal desc_nodo As String, ByVal nivel As String, ByVal estado_nodo As Boolean, ByVal cod_rmes As String, ByVal sesion As String, ByVal fecha_instalacion As DateTime, ByVal prioridad As String, ByVal cod_sap As String, ByVal aplica_mant As Boolean, ByVal grupo As String, ByRef cod_resp As Integer, ByRef resp As String)
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoNodos) Then
            resp = "No posee permisos para actualizar nodos."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Dim idNodoInt, nodoPadreInt, nivelInt, prioInt As Integer
        If Not Integer.TryParse(If(id_nodo, String.Empty).Trim(), idNodoInt) OrElse
           Not Integer.TryParse(If(nodo_padre, String.Empty).Trim(), nodoPadreInt) OrElse
           Not Integer.TryParse(If(nivel, String.Empty).Trim(), nivelInt) Then
            resp = "Datos numéricos del nodo o nodo padre inválidos."
            Exit Sub
        End If
        If idNodoInt = 1 Then
            resp = "El nodo raíz institucional no puede ser modificado."
            Exit Sub
        End If
        Integer.TryParse(If(prioridad, String.Empty).Trim(), prioInt)
        Dim descLimpia As String = If(desc_nodo, String.Empty).Trim()
        Dim codRmesLimpio As String = If(cod_rmes, String.Empty).Trim()
        Dim codSapLimpio As String = If(cod_sap, String.Empty).Trim()

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using tx As SqlTransaction = cnx.BeginTransaction()
                    Try
                        If Not ValidarDuplicadoNodoEnConexion(cnx, tx, False, idNodoInt, nodoPadreInt, descLimpia, codRmesLimpio, codSapLimpio, resp) Then
                            tx.Rollback()
                            cod_resp = 0
                            Exit Sub
                        End If

                        Using com As New SqlCommand("UPD_NODO", cnx, tx)
                            com.CommandType = CommandType.StoredProcedure

                            com.Parameters.AddWithValue("@id_nodo", idNodoInt)
                            com.Parameters.AddWithValue("@nodo_padre", nodoPadreInt)
                            com.Parameters.AddWithValue("@desc_nodo", descLimpia)
                            com.Parameters.AddWithValue("@nivel", nivelInt)
                            com.Parameters.AddWithValue("@estado_nodo", estado_nodo)
                            com.Parameters.AddWithValue("@cod_rmes", codRmesLimpio)
                            com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                            com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                            Utilitarios.AgregarParametroFecha(com, "@fecha_instalacion", fecha_instalacion)
                            com.Parameters.AddWithValue("@prioridad", prioInt)
                            com.Parameters.AddWithValue("@codigo_sap", codSapLimpio)
                            com.Parameters.AddWithValue("@aplica_mantencion", aplica_mant)
                            com.Parameters.AddWithValue("@grupo", If(grupo, String.Empty).Trim())

                            Using DR As SqlDataReader = com.ExecuteReader
                                If DR.Read() Then
                                    cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                                    resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                                End If
                            End Using
                        End Using

                        If cod_resp = 1 Then
                            ' Recalcular niveles de toda la descendencia tras un traslado de nodo padre
                            Dim sqlCascada As String =
                                ";WITH SUB AS (" &
                                "    SELECT idnodo, @nivelBase AS nv FROM dbo.nodo WHERE idnodo = @idRaiz " &
                                "    UNION ALL " &
                                "    SELECT n.idnodo, s.nv + 1 FROM dbo.nodo n INNER JOIN SUB s ON n.nodo_padre = s.idnodo " &
                                ") " &
                                "UPDATE n SET n.nivel = s.nv FROM dbo.nodo n INNER JOIN SUB s ON n.idnodo = s.idnodo WHERE n.nivel <> s.nv;"
                            Using cmdSub As New SqlCommand(sqlCascada, cnx, tx)
                                cmdSub.Parameters.AddWithValue("@idRaiz", idNodoInt)
                                cmdSub.Parameters.AddWithValue("@nivelBase", nivelInt)
                                cmdSub.ExecuteNonQuery()
                            End Using
                            tx.Commit()
                        Else
                            tx.Rollback()
                        End If
                    Catch
                        Try
                            tx.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using
            If cod_resp = 1 Then
                InvalidarCacheNodos()
                FrmResumenes.InvalidarCacheJerarquia()
            End If
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar Nodo")
        End Try
    End Sub

    Public Function ValidarIngresoNodo() As String
        Dim respuesta As String = ""

        With FrmAdminNodos
            If String.IsNullOrWhiteSpace(.txtIDNodoSel.Text) Then
                respuesta = "Debe seleccionar un nodo padre." & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.txtIDNuevoNodo.Text) Then
                respuesta &= "Debe crear un ID para el nuevo nodo." & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.txtDescNuevoNodo.Text) Then
                respuesta &= "Debe ingresar una descripción para el nuevo nodo." & Environment.NewLine
            End If
        End With

        Return respuesta
    End Function

    Public Function ValidarActualizacionNodo() As String
        Dim respuesta As String = ""

        With FrmAdminNodos
            If String.IsNullOrWhiteSpace(.txtIDNodoSel.Text) Then
                respuesta = "Debe seleccionar un nodo en el árbol." & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.txtDescNodoSel.Text) Then
                respuesta &= "Debe agregar una descripción del nodo." & Environment.NewLine
            End If

            If String.IsNullOrWhiteSpace(.id_nodo_padre) Then
                respuesta &= "Debe seleccionar el nodo a modificar en el árbol para obtener el ID del Padre." & Environment.NewLine
            End If
        End With

        Return respuesta
    End Function

    Public Function NuevoIdTareaNodo() As Integer
        Dim conexion As New Conexion
        Dim id_tarea As Integer = 0

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("NUEVO_ID_TAREA_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() AndAlso Not IsDBNull(DR(0)) Then
                            id_tarea = Convert.ToInt32(DR(0))
                        End If
                    End Using
                End Using
            End Using
            Return id_tarea
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Nuevo ID Tarea Nodo")
            Return id_tarea
        End Try
    End Function

    Public Sub IngTareaNodo(ByVal id_tarea As String, ByVal id_nodo As String, ByVal desc_tarea As String, ByVal tipo_mantencion As String, ByVal orden_despliegue As Integer, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoTareasMaquinas AndAlso Not Usuario.PermisoCambiarIdModTareas) Then
            resp = "No posee permisos para guardar tareas de máquinas o módulos."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Dim idTareaInt, idNodoInt As Integer
        If Not Integer.TryParse(If(id_tarea, String.Empty).Trim(), idTareaInt) OrElse
           Not Integer.TryParse(If(id_nodo, String.Empty).Trim(), idNodoInt) Then
            cod_resp = -1
            resp = "Identificadores de tarea o nodo no válidos."
            Return
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("ING_TAREA_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure

                    com.Parameters.AddWithValue("@id_tarea", idTareaInt)
                    com.Parameters.AddWithValue("@id_nodo", idNodoInt)
                    com.Parameters.AddWithValue("@desc_tarea", If(desc_tarea, String.Empty))
                    com.Parameters.AddWithValue("@tipo_mantencion", If(tipo_mantencion, String.Empty))
                    com.Parameters.AddWithValue("@orden_despliegue", orden_despliegue)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty))
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), 0, Convert.ToInt32(DR(0)))
                            resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            resp = ex.Message
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Tarea Nodo")
        End Try
    End Sub

    Public Sub DelTareaNodo(ByVal id_tarea As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoTareasMaquinas) Then
            resp = "No posee permisos para eliminar tareas de máquinas o módulos."
            Exit Sub
        End If
        Dim conexion As New Conexion
        Dim idTareaInt As Integer
        If Not Integer.TryParse(If(id_tarea, String.Empty).Trim(), idTareaInt) Then
            cod_resp = -1
            resp = "Identificador de tarea no válido."
            Return
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("DEL_TAREA_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure

                    com.Parameters.AddWithValue("@id_tarea", idTareaInt)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty))
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), 0, Convert.ToInt32(DR(0)))
                            resp = If(DR.FieldCount > 1 AndAlso Not IsDBNull(DR(1)), DR(1).ToString(), String.Empty)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            resp = ex.Message
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Tarea Nodo")
        End Try
    End Sub

    Public Shared Sub LimpiarResaltadoNodos(ByVal nodos As TreeNodeCollection)
        If nodos Is Nothing Then Exit Sub
        For Each n As TreeNode In nodos
            If n.Name = NODO_CARGA_PENDIENTE_KEY Then Continue For
            If n.BackColor <> Color.Empty Then
                n.BackColor = Color.Empty
            End If
            If n.ForeColor <> Color.Empty Then
                n.ForeColor = Color.Empty
            End If
            If n.Nodes.Count > 0 Then
                LimpiarResaltadoNodos(n.Nodes)
            End If
        Next
    End Sub

    Public Shared Sub SeleccionarNodoPorId(ByVal arbol As TreeView, ByVal idNodo As String, ByRef idNodoSelect As String)
        If arbol Is Nothing OrElse String.IsNullOrEmpty(idNodo) Then Exit Sub
        Dim objetivo As TreeNode = MaterializarNodoPorId(arbol, idNodo)
        If objetivo IsNot Nothing Then
            LimpiarResaltadoNodos(arbol.Nodes)
            objetivo.EnsureVisible()
            arbol.SelectedNode = objetivo
            objetivo.BackColor = Utilitarios.ColorPrimario
            objetivo.ForeColor = Color.White
            idNodoSelect = idNodo

            If arbol.IsHandleCreated Then
                Dim aplicar As MethodInvoker = Sub()
                                                   If Not arbol.IsDisposed AndAlso objetivo.TreeView Is arbol Then
                                                       LimpiarResaltadoNodos(arbol.Nodes)
                                                       objetivo.EnsureVisible()
                                                       arbol.SelectedNode = objetivo
                                                       objetivo.BackColor = Utilitarios.ColorPrimario
                                                       objetivo.ForeColor = Color.White
                                                       arbol.Invalidate()
                                                   End If
                                               End Sub
                arbol.BeginInvoke(aplicar)
            End If
        End If
    End Sub

    Private Shared Sub BuscarNodosCoincidentes(ByVal nodos As TreeNodeCollection, ByVal termino As String, ByVal prefijos As List(Of TreeNode), ByVal contenidos As List(Of TreeNode))
        If nodos Is Nothing Then Exit Sub
        Dim comp As Globalization.CompareInfo = Globalization.CultureInfo.CurrentCulture.CompareInfo
        Dim opts As Globalization.CompareOptions = Globalization.CompareOptions.IgnoreCase Or Globalization.CompareOptions.IgnoreNonSpace

        For Each n As TreeNode In nodos
            If n.Name = NODO_CARGA_PENDIENTE_KEY Then Continue For
            If n.Name <> "1" Then
                Dim idx As Integer = comp.IndexOf(n.Text, termino, opts)
                If idx = 0 Then
                    prefijos.Add(n)
                ElseIf idx > 0 OrElse String.Equals(n.Name, termino, StringComparison.OrdinalIgnoreCase) Then
                    contenidos.Add(n)
                End If
            End If
            If n.Nodes.Count > 0 Then
                BuscarNodosCoincidentes(n.Nodes, termino, prefijos, contenidos)
            End If
        Next
    End Sub

    ''' <summary>
    ''' Busca en tiempo real en el TreeView por prefijo o contenido (insensible a mayúsculas y tildes),
    ''' expande la rama encontrada, permite avanzar entre coincidencias con Enter/Flecha Abajo y limpia el resaltado al borrar.
    ''' </summary>
    Public Sub BuscarYSeleccionarNodoArbol(ByVal arbol As TreeView, ByVal txtBuscar As TextBox, ByVal e As KeyEventArgs, ByRef idNodoSelect As String, ByRef nodoAnterior As String, Optional ByVal opcionSql As Integer = 2)
        If arbol Is Nothing OrElse txtBuscar Is Nothing Then Exit Sub
        Utilitarios.ConfigurarTreeViewModerno(arbol)

        If e IsNot Nothing Then
            If e.KeyCode <> Keys.Enter AndAlso e.KeyCode <> Keys.Down AndAlso e.KeyCode <> Keys.Escape Then
                Exit Sub
            End If
            If e.KeyCode = Keys.Escape Then
                If txtBuscar.TextLength > 0 Then
                    txtBuscar.Clear()
                    Exit Sub
                End If
            End If
        End If

        Dim termino As String = txtBuscar.Text.Trim()
        If String.IsNullOrEmpty(termino) Then
            txtBuscar.BackColor = Color.White
            txtBuscar.ForeColor = Utilitarios.ColorTextoPrincipal
            LimpiarResaltadoNodos(arbol.Nodes)
            If arbol.SelectedNode IsNot Nothing Then
                arbol.SelectedNode.BackColor = Utilitarios.ColorSeleccion
            End If
            nodoAnterior = ""
            arbol.Invalidate()
            Exit Sub
        End If

        Dim prefijos As New List(Of TreeNode)()
        Dim contenidos As New List(Of TreeNode)()
        Dim modo As Integer = ResolverModoDeArbol(arbol, opcionSql)
        Dim cacheRoot As TreeNode = ObtenerRaizCache(modo)

        If cacheRoot IsNot Nothing Then
            BuscarNodosCoincidentes(cacheRoot.Nodes, termino, prefijos, contenidos)
        Else
            BuscarNodosCoincidentes(arbol.Nodes, termino, prefijos, contenidos)
        End If

        Dim coincidencias As New List(Of TreeNode)(prefijos.Count + contenidos.Count)
        coincidencias.AddRange(prefijos)
        coincidencias.AddRange(contenidos)

        ' Respaldo por base de datos si se busca por código RMES/SAP
        If coincidencias.Count = 0 Then
            Dim idSql As String = BuscarIdNodoLike(termino & "%", opcionSql)
            If Not String.IsNullOrEmpty(idSql) Then
                If cacheRoot IsNot Nothing Then
                    Dim nc As TreeNode = ObtenerNodoCachePorId(idSql, modo)
                    If nc IsNot Nothing Then coincidencias.Add(nc)
                End If
                If coincidencias.Count = 0 Then
                    Dim mat As TreeNode = MaterializarNodoPorId(arbol, idSql, modo)
                    If mat IsNot Nothing Then coincidencias.Add(mat)
                End If
            End If
        End If

        If coincidencias.Count > 0 Then
            txtBuscar.BackColor = Utilitarios.ColorFondoFoco
            txtBuscar.ForeColor = Utilitarios.ColorTextoPrincipal
            Dim elegidoRef As TreeNode = coincidencias(0)

            If e IsNot Nothing AndAlso (e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Down) AndAlso arbol.SelectedNode IsNot Nothing Then
                Dim selId As String = arbol.SelectedNode.Name
                Dim idxActual As Integer = coincidencias.FindIndex(Function(c) String.Equals(c.Name, selId, StringComparison.OrdinalIgnoreCase))
                If idxActual >= 0 Then
                    elegidoRef = coincidencias((idxActual + 1) Mod coincidencias.Count)
                End If
            End If

            arbol.BeginUpdate()
            Dim elegido As TreeNode = Nothing
            Try
                LimpiarResaltadoNodos(arbol.Nodes)
                Dim maxMaterializar As Integer = Math.Min(30, coincidencias.Count)
                For i As Integer = 0 To maxMaterializar - 1
                    Dim cNode As TreeNode = If(cacheRoot IsNot Nothing, MaterializarNodoPorId(arbol, coincidencias(i).Name, modo), coincidencias(i))
                    If cNode IsNot Nothing Then
                        cNode.BackColor = Utilitarios.ColorBotonHover
                        cNode.ForeColor = Utilitarios.ColorPrimario
                    End If
                Next

                elegido = If(cacheRoot IsNot Nothing, MaterializarNodoPorId(arbol, elegidoRef.Name, modo), elegidoRef)
                If elegido IsNot Nothing Then
                    elegido.EnsureVisible()
                    arbol.SelectedNode = elegido
                    elegido.BackColor = Utilitarios.ColorPrimario
                    elegido.ForeColor = Color.White
                    idNodoSelect = elegido.Name
                    nodoAnterior = elegido.Name
                End If
            Finally
                arbol.EndUpdate()
            End Try
            arbol.Invalidate()
        Else
            LimpiarResaltadoNodos(arbol.Nodes)
            txtBuscar.BackColor = Utilitarios.ColorErrorInput
            arbol.Invalidate()
            If e IsNot Nothing AndAlso e.KeyCode = Keys.Enter Then
                MsgBox("No se encontró el ítem '" & termino & "'", MsgBoxStyle.Exclamation, "Información")
                txtBuscar.SelectAll()
            End If
        End If
    End Sub

    Public Function BuscarIdNodoLike(ByVal desc_nodo As String, ByVal opcion As Integer) As String
        Dim conexion As New Conexion
        Dim cod_nodo As String = ""
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("BUSCAR_NODO_LIKE", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@nombre_nodo", If(desc_nodo, String.Empty))
                    com.Parameters.AddWithValue("@opcion", opcion)

                    Using DR As SqlDataReader = com.ExecuteReader
                        If DR.Read() AndAlso Not IsDBNull(DR(0)) Then
                            cod_nodo = DR(0).ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar ID Nodo Like")
        End Try

        Return cod_nodo
    End Function

End Class
