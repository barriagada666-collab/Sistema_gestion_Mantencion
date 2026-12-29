Imports Microsoft.Data.SqlClient

Public Class DatosTecnicos
    Private Shared Function ParsearIdSeguro(ByVal valor As String, ByRef id As Integer) As Boolean
        Return Integer.TryParse(If(valor, String.Empty).Trim(), id)
    End Function

    Public Sub IngDatoTecnico(ByVal id_dato_tecnico As String, ByVal desc_dato_tecnico As String, ByVal estado_dato_tecnico As Boolean, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para ingresar datos técnicos."
            Exit Sub
        End If
        Dim idDato As Integer = 0
        If Not ParsearIdSeguro(id_dato_tecnico, idDato) Then
            resp = "El ID del dato técnico debe ser numérico."
            Exit Sub
        End If
        Dim descLimpia As String = If(desc_dato_tecnico, String.Empty).Trim()
        If String.IsNullOrEmpty(descLimpia) Then
            resp = "Debe ingresar la descripción del dato técnico."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("ING_DATO_TECNICO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_dato_tecnico", idDato)
                    com.Parameters.AddWithValue("@desc_dato_tecnico", descLimpia)
                    com.Parameters.AddWithValue("@estado_dato_tecnico", estado_dato_tecnico)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Dato Técnico")
        End Try
    End Sub

    Public Function NUEVO_ID_DATO_TECNICO() As Integer
        Dim conexion As New Conexion
        Dim idNuevo As Integer = 0

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("NUEVO_ID_DATO_TECNICO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() AndAlso Not IsDBNull(DR(0)) Then
                            Integer.TryParse(DR(0).ToString().Trim(), idNuevo)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Nuevo ID Dato Técnico")
        End Try

        Return idNuevo
    End Function

    Public Function BuscarIdDatoTecnico(ByVal id_dato_tecnico As String) As Integer
        Dim conexion As New Conexion
        Dim respuesta As Integer = 0
        Dim idDato As Integer = 0
        If Not ParsearIdSeguro(id_dato_tecnico, idDato) Then Return 0

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("BUSCAR_ID_DATO_TECNICO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_dato_tecnico", idDato)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() AndAlso Not IsDBNull(DR(0)) Then
                            Integer.TryParse(DR(0).ToString().Trim(), respuesta)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar ID Dato Técnico")
        End Try

        Return respuesta
    End Function

    Public Function BuscarIdDatoTecnicoNodo(ByVal id_dato_tecnico As String, ByVal id_nodo As String) As Integer
        Dim conexion As New Conexion
        Dim respuesta As Integer = 0
        Dim idDato As Integer = 0
        Dim idNodo As Integer = 0
        If Not ParsearIdSeguro(id_dato_tecnico, idDato) OrElse Not ParsearIdSeguro(id_nodo, idNodo) Then Return 0

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("BUSCAR_DATO_TECNICO_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_dato_tecnico", idDato)
                    com.Parameters.AddWithValue("@id_nodo", idNodo)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() AndAlso Not IsDBNull(DR(0)) Then
                            Integer.TryParse(DR(0).ToString().Trim(), respuesta)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar ID Dato Técnico Nodo")
        End Try

        Return respuesta
    End Function

    Public Sub UpdDatoTecnico(ByVal id_dato_tecnico As String, ByVal desc_dato_tecnico As String, ByVal estado_dato_tecnico As Boolean, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para actualizar datos técnicos."
            Exit Sub
        End If
        Dim idDato As Integer = 0
        If Not ParsearIdSeguro(id_dato_tecnico, idDato) Then
            resp = "El ID del dato técnico debe ser numérico."
            Exit Sub
        End If
        Dim descLimpia As String = If(desc_dato_tecnico, String.Empty).Trim()
        If String.IsNullOrEmpty(descLimpia) Then
            resp = "Debe ingresar la descripción del dato técnico."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("UPD_DATO_TECNICO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_dato_tecnico", idDato)
                    com.Parameters.AddWithValue("@desc_dato_tecnico", descLimpia)
                    com.Parameters.AddWithValue("@estado_dato_tecnico", estado_dato_tecnico)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar Dato Técnico")
        End Try
    End Sub

    Public Sub CrgDatosTecnicos(ByRef DST_DATOS_TECNICOS As DataSet)
        If DST_DATOS_TECNICOS Is Nothing Then DST_DATOS_TECNICOS = New DataSet()
        Dim conexion As New Conexion
        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_DATOS_TECNICOS", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    DA.Fill(DST_DATOS_TECNICOS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Datos Técnicos")
        End Try
    End Sub

    Public Sub CrgDatosTecnicosNodo(ByVal nodo_padre As String, ByVal nivel As Integer, ByRef DST_DATOS_TECNICOS As DataSet)
        If DST_DATOS_TECNICOS Is Nothing Then DST_DATOS_TECNICOS = New DataSet()
        Dim idNodoPadre As Integer = 0
        If Not ParsearIdSeguro(nodo_padre, idNodoPadre) Then Exit Sub
        Dim conexion As New Conexion

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using DA As New SqlDataAdapter("CRG_DATOS_TECNICOS_NODO", cnx)
                    DA.SelectCommand.CommandType = CommandType.StoredProcedure
                    DA.SelectCommand.Parameters.AddWithValue("@nodo_padre", idNodoPadre)
                    DA.SelectCommand.Parameters.AddWithValue("@nivel", nivel)
                    DA.Fill(DST_DATOS_TECNICOS)
                End Using
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Datos Técnicos Nodo")
        End Try
    End Sub

    Public Sub IngDatoTecnicoNodo(ByVal id_dato_tecnico As String, ByVal id_nodo As String, ByVal valor As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para asociar datos técnicos."
            Exit Sub
        End If
        Dim idDato As Integer = 0
        Dim idNodo As Integer = 0
        If Not ParsearIdSeguro(id_dato_tecnico, idDato) OrElse Not ParsearIdSeguro(id_nodo, idNodo) Then
            resp = "ID de dato técnico o nodo inválido."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("ING_DATO_TECNICO_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_dato_tecnico", idDato)
                    com.Parameters.AddWithValue("@id_nodo", idNodo)
                    com.Parameters.AddWithValue("@valor_dato_tecnico", If(valor, String.Empty).Trim())
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Dato Técnico Nodo")
        End Try
    End Sub

    Public Sub UpdDatoTecnicoNodo(ByVal id_dato_tecnico As String, ByVal id_nodo As String, ByVal valor As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para actualizar datos técnicos."
            Exit Sub
        End If
        Dim idDato As Integer = 0
        Dim idNodo As Integer = 0
        If Not ParsearIdSeguro(id_dato_tecnico, idDato) OrElse Not ParsearIdSeguro(id_nodo, idNodo) Then
            resp = "ID de dato técnico o nodo inválido."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("UPD_DATO_TECNICO_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_dato_tecnico", idDato)
                    com.Parameters.AddWithValue("@id_nodo", idNodo)
                    com.Parameters.AddWithValue("@valor_dato_tecnico", If(valor, String.Empty).Trim())
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar Dato Técnico Nodo")
        End Try
    End Sub

    Public Sub ValidarIngDatosTecnicosNodo(ByRef msje As String, Optional ByVal frm As FrmDatosTecnicosNodo = Nothing)
        msje = String.Empty
        Dim f = If(frm, FrmDatosTecnicosNodo)
        With f
            Dim colValor As Integer = If(.nivel >= 3, 4, If(.nivel = 2, 5, 6))
            If .DST_DATOS_TECNICOS_NODO IsNot Nothing AndAlso .DST_DATOS_TECNICOS_NODO.Tables.Count > 0 Then
                Dim dt As DataTable = .DST_DATOS_TECNICOS_NODO.Tables(0)
                If dt.Columns.Count <= colValor Then Exit Sub
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim dr As DataRow = dt.Rows(i)
                    If dr.RowState = DataRowState.Deleted Then Continue For
                    Dim vObj As Object = dr(colValor)
                    Dim valStr As String = If(vObj Is Nothing OrElse IsDBNull(vObj), String.Empty, vObj.ToString().Trim())
                    If String.IsNullOrEmpty(valStr) Then
                        msje &= "Debe ingresar un valor para el dato técnico, Fila: " & (i + 1) & Environment.NewLine
                    End If
                Next
            Else
                If .grillaDatosTecnicosNodo.Columns.Count <= colValor Then Exit Sub
                For i As Integer = 0 To .grillaDatosTecnicosNodo.RowCount - 1
                    Dim row = .grillaDatosTecnicosNodo.Rows(i)
                    If row.IsNewRow Then Continue For
                    Dim vObj As Object = row.Cells(colValor).Value
                    Dim valStr As String = If(vObj Is Nothing OrElse IsDBNull(vObj), String.Empty, vObj.ToString().Trim())
                    If String.IsNullOrEmpty(valStr) Then
                        msje &= "Debe ingresar un valor para el dato técnico, Fila: " & (i + 1) & Environment.NewLine
                    End If
                Next
            End If
        End With
    End Sub

    Public Sub BuscarDatoTecnicoNodoGrilla(ByRef msje As String, ByVal id_dato_tecnico_frm As String, ByVal id_modulo_frm As String)
        Dim dtTarget As String = If(id_dato_tecnico_frm, String.Empty).Trim()
        Dim modTarget As String = If(id_modulo_frm, String.Empty).Trim()

        With FrmDatosTecnicosNodo.grillaDatosTecnicosNodo
            If .Columns.Count < 2 Then Exit Sub
            For i As Integer = 0 To .RowCount - 1
                Dim row = .Rows(i)
                If row.IsNewRow Then Continue For
                Dim id_dato_tecnico As String = If(row.Cells(0).Value Is Nothing OrElse IsDBNull(row.Cells(0).Value), String.Empty, row.Cells(0).Value.ToString().Trim())
                Dim id_modulo As String = If(row.Cells(1).Value Is Nothing OrElse IsDBNull(row.Cells(1).Value), String.Empty, row.Cells(1).Value.ToString().Trim())

                If id_dato_tecnico = dtTarget AndAlso id_modulo = modTarget Then
                    msje = "El Dato Técnico ya está asociado al ítem, no se puede agregar."
                    Exit Sub
                End If
            Next
        End With
    End Sub

    Public Sub LimpiarFrmDatosTecnicosNodo(Optional ByVal frm As FrmDatosTecnicosNodo = Nothing)
        Dim f = If(frm, FrmDatosTecnicosNodo)
        With f
            Try
                Dim formato_grid As New FormatoGrillas
                .nivel = 3
                If .DST_DATOS_TECNICOS_NODO.Tables.Count > 0 Then
                    .DST_DATOS_TECNICOS_NODO.Tables.Clear()
                    .filtro_datos_tecnicos = New DataView()
                    .grillaDatosTecnicosNodo.DataSource = Nothing
                    .grillaDatosTecnicosNodo.Columns.Clear()
                    .grillaDatosTecnicosNodo.Columns.Add("id_dato_tecnico", "ID Dato Técnico")
                    .grillaDatosTecnicosNodo.Columns.Add("id_modulo", "ID Módulo")
                    .grillaDatosTecnicosNodo.Columns.Add("desc_modulo", "Módulo/Máquina")
                    .grillaDatosTecnicosNodo.Columns.Add("desc_dato_tecnico", "Descripción Dato Técnico")
                    .grillaDatosTecnicosNodo.Columns.Add("valor_dato_tecnico", "Valor")
                    .grillaDatosTecnicosNodo.Columns.Add("grupo_dato_tecnico", "Grupo")
                    formato_grid.grillaDatosTecnicos(.grillaDatosTecnicosNodo, .nivel)
                Else
                    .grillaDatosTecnicosNodo.Rows.Clear()
                End If

                Nodo.LimpiarResaltadoNodos(.arbol9.Nodes)
                .arbol9.SelectedNode = Nothing
                .id_nodo_select = String.Empty
                .nodo_anterior = String.Empty
                .nodo_anterior2 = String.Empty
                .form_limpio = True
                .LimpiarColaEliminaciones()
                .lblGrillaDatosTecnicos.Text = "Datos Técnicos Asociados"
                .grpFiltroDatosTecnicos.Enabled = False
                .txtFiltroDescDatoTecnico.Clear()
            Catch ex As Exception
                RegistroErrores.MostrarYRegistrar(ex, "Limpiar Formulario Datos Técnicos Nodo")
            End Try
        End With
    End Sub

    Public Structure LoteDatoTecnicoNodoItem
        Public IdDatoTecnico As Integer
        Public IdNodo As Integer
        Public Valor As String
    End Structure

    ''' <summary>
    ''' Persiste altas, modificaciones y eliminaciones de datos técnicos de un nodo dentro de una única transacción SQL atómica.
    ''' </summary>
    Public Sub GuardarLoteDatosTecnicosNodo(ByVal itemsGuardar As IEnumerable(Of LoteDatoTecnicoNodoItem),
                                            ByVal itemsEliminar As IEnumerable(Of Tuple(Of Integer, Integer)),
                                            ByVal sesion As String,
                                            ByRef contIng As Integer,
                                            ByRef contUpd As Integer,
                                            ByRef contDel As Integer,
                                            ByRef cod_resp As Integer,
                                            ByRef resp As String)
        contIng = 0
        contUpd = 0
        contDel = 0
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para modificar datos técnicos."
            Exit Sub
        End If

        Dim sesionLimpia As String = If(String.IsNullOrWhiteSpace(sesion), "SISTEMA", sesion.Trim())
        If sesionLimpia.Length > 15 Then sesionLimpia = sesionLimpia.Substring(0, 15)

        Try
            Using cnx As New SqlConnection
                Dim conexion As New Conexion
                conexion.Conectar(cnx)
                Using tx As SqlTransaction = cnx.BeginTransaction()
                    Try
                        If itemsGuardar IsNot Nothing Then
                            For Each item In itemsGuardar
                                If item.IdDatoTecnico <= 0 OrElse item.IdNodo <= 0 Then Continue For
                                Dim existe As Integer = 0
                                Using cmdChk As New SqlCommand("BUSCAR_ID_DATO_TECNICO_NODO", cnx, tx)
                                    cmdChk.CommandType = CommandType.StoredProcedure
                                    cmdChk.Parameters.AddWithValue("@id_dato_tecnico", item.IdDatoTecnico)
                                    cmdChk.Parameters.AddWithValue("@id_nodo", item.IdNodo)
                                    Using drChk = cmdChk.ExecuteReader()
                                        If drChk.Read() AndAlso Not IsDBNull(drChk(0)) Then
                                            Integer.TryParse(drChk(0).ToString().Trim(), existe)
                                        End If
                                    End Using
                                End Using

                                Dim proc As String = If(existe = 0, "ING_DATO_TECNICO_NODO", "UPD_DATO_TECNICO_NODO")
                                Using cmdOp As New SqlCommand(proc, cnx, tx)
                                    cmdOp.CommandType = CommandType.StoredProcedure
                                    cmdOp.Parameters.AddWithValue("@id_dato_tecnico", item.IdDatoTecnico)
                                    cmdOp.Parameters.AddWithValue("@id_nodo", item.IdNodo)
                                    cmdOp.Parameters.AddWithValue("@valor_dato_tecnico", If(item.Valor, String.Empty).Trim())
                                    cmdOp.Parameters.AddWithValue("@sesion", sesionLimpia)
                                    cmdOp.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                                    Using drOp = cmdOp.ExecuteReader()
                                        If drOp.Read() Then
                                            Dim c As Integer = If(IsDBNull(drOp(0)), -1, Convert.ToInt32(drOp(0)))
                                            Dim m As String = If(drOp.FieldCount > 1 AndAlso Not IsDBNull(drOp(1)), drOp(1).ToString(), String.Empty)
                                            If c <> 1 Then
                                                tx.Rollback()
                                                cod_resp = 0
                                                resp = If(String.IsNullOrWhiteSpace(m), "Error al guardar dato técnico en transacción.", m)
                                                Exit Sub
                                            End If
                                        End If
                                    End Using
                                End Using
                                If existe = 0 Then contIng += 1 Else contUpd += 1
                            Next
                        End If

                        If itemsEliminar IsNot Nothing Then
                            For Each itemDel In itemsEliminar
                                If itemDel.Item1 <= 0 OrElse itemDel.Item2 <= 0 Then Continue For
                                Using cmdDel As New SqlCommand("DEL_DATO_TECNICO_NODO", cnx, tx)
                                    cmdDel.CommandType = CommandType.StoredProcedure
                                    cmdDel.Parameters.AddWithValue("@id_dato_tecnico", itemDel.Item1)
                                    cmdDel.Parameters.AddWithValue("@id_nodo", itemDel.Item2)
                                    cmdDel.Parameters.AddWithValue("@sesion", sesionLimpia)
                                    cmdDel.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)
                                    Using drDel = cmdDel.ExecuteReader()
                                        If drDel.Read() Then
                                            Dim c As Integer = If(IsDBNull(drDel(0)), -1, Convert.ToInt32(drDel(0)))
                                            Dim m As String = If(drDel.FieldCount > 1 AndAlso Not IsDBNull(drDel(1)), drDel(1).ToString(), String.Empty)
                                            If c <> 1 Then
                                                tx.Rollback()
                                                cod_resp = 0
                                                resp = If(String.IsNullOrWhiteSpace(m), "Error al eliminar dato técnico en transacción.", m)
                                                Exit Sub
                                            End If
                                        End If
                                    End Using
                                End Using
                                contDel += 1
                            Next
                        End If

                        tx.Commit()
                        cod_resp = 1
                    Catch
                        Try
                            tx.Rollback()
                        Catch
                        End Try
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            resp = ex.Message
            RegistroErrores.MostrarYRegistrar(ex, "Guardar Lote Datos Técnicos Nodo")
        End Try
    End Sub

    Public Sub DelDatoTecnicoNodo(ByVal id_dato_tecnico As String, ByVal id_nodo As String, ByVal sesion As String, ByRef cod_resp As Integer, ByRef resp As String)
        Dim conexion As New Conexion
        cod_resp = 0
        resp = String.Empty
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoItems) Then
            resp = "No posee permisos para eliminar datos técnicos."
            Exit Sub
        End If
        Dim idDato As Integer = 0
        Dim idNodo As Integer = 0
        If Not ParsearIdSeguro(id_dato_tecnico, idDato) OrElse Not ParsearIdSeguro(id_nodo, idNodo) Then
            resp = "ID de dato técnico o nodo inválido."
            Exit Sub
        End If

        Try
            Using cnx As New SqlConnection
                conexion.Conectar(cnx)
                Using com As New SqlCommand("DEL_DATO_TECNICO_NODO", cnx)
                    com.CommandType = CommandType.StoredProcedure
                    com.Parameters.AddWithValue("@id_dato_tecnico", idDato)
                    com.Parameters.AddWithValue("@id_nodo", idNodo)
                    com.Parameters.AddWithValue("@sesion", If(sesion, String.Empty).Trim())
                    com.Parameters.AddWithValue("@nombre_pc", My.Computer.Name)

                    Using DR As SqlDataReader = com.ExecuteReader()
                        If DR.Read() Then
                            cod_resp = If(IsDBNull(DR(0)), -1, Convert.ToInt32(DR(0)))
                            resp = If(IsDBNull(DR(1)), String.Empty, DR(1).ToString())
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            cod_resp = -1
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Dato Técnico Nodo")
        End Try
    End Sub
End Class
