Option Strict Off
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports System.Text
Imports Microsoft.Data.SqlClient

''' <summary>
''' Servicio centralizado de métricas, KPIs ejecutivos, reglas de cálculo deduplicadas y consultas globales
''' para el Dashboard Estadístico y sus exportaciones XLSX/PDF.
'''
''' REGLAS DOCUMENTADAS DE CÁLCULO (Sección 11.6):
''' 1. Deduplicación de OT: toda OT se contabiliza una sola vez (DISTINCT num_ot), incluso si posee
'''    múltiples máquinas asociadas en dbo.ot_nodos o múltiples técnicos en dbo.personal_ot.
''' 2. Exclusión en cumplimiento: Cumplimiento OT (%) = Terminadas / MAX(1, Total - Anuladas) * 100.
''' 3. OT Atrasadas: órdenes abiertas activas (no cerradas ni anuladas) cuya fecha de inicio supera 7 días.
''' 4. Detenciones sin solapamiento: los intervalos [inicio, fin] de dbo.ot_detenciones (y el respaldo histórico
'''    de orden_trabajo.tiempo_detencion cuando no existen filas hijas en ot_detenciones) se fusionan mediante
'''    algoritmo sweep-line (FusionarIntervalosHoras) por máquina y globalmente antes de sumar horas.
''' 5. Identidades fusionadas: las estadísticas por técnico consolidan mediante DISTINCT num_ot para que una
'''    fusión de identidades nunca incremente artificialmente totales globales ni participaciones duplicadas.
''' </summary>
Public Class EstadisticasService

    Public Const DiasLimiteOtAtrasada As Integer = 7

    Public Class InfoNodo
        Public Property IdNodo As Integer
        Public Property PadreId As Integer
        Public Property Descripcion As String = String.Empty
        Public Property Nivel As Integer
        Public Property Activo As Boolean = True
    End Class

    Public Class DashboardFiltro
        Public Property FechaDesde As DateTime = DateTime.Today.AddDays(-30)
        Public Property FechaHasta As DateTime = DateTime.Today
        Public Property PlantaIdNodo As Integer = 0
        Public Property SeccionIdNodo As Integer = 0
        Public Property MaquinaIdNodo As Integer = 0
        Public Property NodosArbolIds As List(Of Integer) = New List(Of Integer)()
        Public Property TecnicoClave As String = String.Empty   ' Alias o RUT normalizado; vacío = Todos
        Public Property EstadoFiltro As String = "Todos"         ' Todos | Pendientes | En Ejecución | Terminadas | Atrasadas | Anuladas
        Public Property TipoMantenimiento As String = "Todos"    ' Todos | CO | PR | OP | OTR | tipo_trabajo
        Public Property CompararPeriodo As Boolean = False

        Public Function Clonar() As DashboardFiltro
            Dim f As New DashboardFiltro With {
                .FechaDesde = Me.FechaDesde,
                .FechaHasta = Me.FechaHasta,
                .PlantaIdNodo = Me.PlantaIdNodo,
                .SeccionIdNodo = Me.SeccionIdNodo,
                .MaquinaIdNodo = Me.MaquinaIdNodo,
                .TecnicoClave = Me.TecnicoClave,
                .EstadoFiltro = Me.EstadoFiltro,
                .TipoMantenimiento = Me.TipoMantenimiento,
                .CompararPeriodo = Me.CompararPeriodo
            }
            If Me.NodosArbolIds IsNot Nothing Then
                f.NodosArbolIds = New List(Of Integer)(Me.NodosArbolIds)
            End If
            Return f
        End Function
    End Class

    Public Class IntervaloTiempo
        Public Property Inicio As DateTime
        Public Property Fin As DateTime
        Public Property IdNodo As Integer
        Public Property NumOt As Integer
    End Class

    Public Class KpiResumenData
        ' KPI 1: Órdenes de trabajo
        Public Property TotalOts As Integer
        Public Property Pendientes As Integer
        Public Property EnEjecucion As Integer
        Public Property Terminadas As Integer
        Public Property Anuladas As Integer

        ' KPI 2: Cumplimiento OT
        Public Property PorcentajeCumplimientoOt As Double

        ' KPI 3: OT atrasadas
        Public Property OtsAtrasadas As Integer
        Public Property PorcentajeAtrasadas As Double
        Public Property AntiguedadPromedioDias As Double
        Public Property AntiguedadMaximaDias As Integer

        ' KPI 4: Mantención Preventiva
        Public Property MpProgramadas As Integer
        Public Property MpCumplidas As Integer
        Public Property MpPendientes As Integer
        Public Property MpVencidas As Integer
        Public Property PorcentajeCumplimientoMp As Double

        ' KPI 5: Detenciones (horas fusionadas sin solapamiento)
        Public Property HorasDetencionNetas As Double
        Public Property EventosDetencion As Integer
        Public Property PromedioDuracionDetencion As Double
        Public Property MaquinasCriticasDetencion As Integer

        ' KPI 6: Rendimiento de máquinas
        Public Property MaquinasIntervenidas As Integer
        Public Property OtCorrectivasConFalla As Integer
        Public Property TopMaquinaNombre As String = "-"
        Public Property TopMaquinaOts As Integer
        Public Property TopComponenteNombre As String = "-"
        Public Property TopComponenteOts As Integer

        ' KPI 7 y 8: Secciones y Carga de trabajo
        Public Property SeccionesConActividad As Integer
        Public Property TecnicosParticipantes As Integer
        Public Property HorasTrabajoRegistradas As Double
        Public Property TopTecnicoNombre As String = "-"
        Public Property TopTecnicoCantidad As Integer
    End Class

    Public Class DashboardResultado
        Public Property Kpis As New KpiResumenData()
        Public Property KpisAnterior As KpiResumenData
        Public Property PeriodoConsultadoTexto As String = String.Empty
        Public Property PeriodoComparadoTexto As String = String.Empty
        Public Property AmbitoTexto As String = "Toda la planta"

        ' Tablas consolidadas compartidas por UI, Gráficos GDI+, XLSX y PDF
        Public Property DtEstados As DataTable
        Public Property DtTopMaquinas As DataTable
        Public Property DtTopComponentes As DataTable
        Public Property DtSecciones As DataTable
        Public Property DtCargaTecnicos As DataTable
        Public Property DtRecibidasPor As DataTable
        Public Property DtCerradasPorTec As DataTable
        Public Property DtTipoFalla As DataTable
        Public Property DtCausasFalla As DataTable
        Public Property DtTurnos As DataTable
        Public Property DtPorDia As DataTable
        Public Property DtPorMes As DataTable
        Public Property DtDetencionesMaquina As DataTable
        Public Property DtPreventivaResumen As DataTable
        Public Property DtPreventivaDetalle As DataTable
        Public Property DtAtrasadasDetalle As DataTable
        Public Property DtOtsDeduplicadas As DataTable
    End Class

    Private Shared ReadOnly _cacheLock As New Object()
    Private Shared _cacheNodos As Dictionary(Of Integer, InfoNodo) = Nothing

    Public Shared Sub InvalidarCacheJerarquia()
        SyncLock _cacheLock
            _cacheNodos = Nothing
        End SyncLock
    End Sub

    Public Shared Function ObtenerMapaJerarquia() As Dictionary(Of Integer, InfoNodo)
        SyncLock _cacheLock
            If _cacheNodos IsNot Nothing Then Return _cacheNodos
            Dim dic As New Dictionary(Of Integer, InfoNodo)()
            Dim conexion As New Conexion()
            Using cnx As New SqlConnection()
                conexion.Conectar(cnx)
                Using cmd As New SqlCommand("SELECT idnodo, ISNULL(nodo_padre,0) AS nodo_padre, ISNULL(desc_nodo,'') AS desc_nodo, ISNULL(nivel,0) AS nivel, ISNULL(estado_nodo,1) AS estado_nodo FROM nodo", cnx)
                    cmd.CommandTimeout = 30
                    Using rdr = cmd.ExecuteReader()
                        While rdr.Read()
                            Dim idN As Integer = Convert.ToInt32(rdr("idnodo"))
                            dic(idN) = New InfoNodo With {
                                .IdNodo = idN,
                                .PadreId = Convert.ToInt32(rdr("nodo_padre")),
                                .Descripcion = Convert.ToString(rdr("desc_nodo")).Trim(),
                                .Nivel = Convert.ToInt32(rdr("nivel")),
                                .Activo = Convert.ToBoolean(rdr("estado_nodo"))
                            }
                        End While
                    End Using
                End Using
            End Using
            _cacheNodos = dic
            Return dic
        End SyncLock
    End Function

    Public Shared Function ListarPlantasActivas() As DataTable
        Dim dt As New DataTable("Plantas")
        dt.Columns.Add("idnodo", GetType(Integer))
        dt.Columns.Add("desc_nodo", GetType(String))
        dt.Rows.Add(0, "Todas las plantas")
        Dim mapa = ObtenerMapaJerarquia()
        Dim lista As New List(Of InfoNodo)()
        For Each kv In mapa.Values
            If kv.Nivel = 1 AndAlso kv.IdNodo > 1 AndAlso kv.Activo Then
                lista.Add(kv)
            End If
        Next
        lista.Sort(Function(a, b) String.Compare(a.Descripcion, b.Descripcion, StringComparison.OrdinalIgnoreCase))
        For Each item In lista
            dt.Rows.Add(item.IdNodo, item.Descripcion)
        Next
        Return dt
    End Function

    Public Shared Function ListarSeccionesPorPlanta(ByVal idPlantaNodo As Integer) As DataTable
        Dim dt As New DataTable("Secciones")
        dt.Columns.Add("idnodo", GetType(Integer))
        dt.Columns.Add("desc_nodo", GetType(String))
        dt.Rows.Add(0, "Todas las secciones")
        Dim mapa = ObtenerMapaJerarquia()
        Dim lista As New List(Of InfoNodo)()
        For Each kv In mapa.Values
            If kv.Nivel = 2 AndAlso kv.Activo Then
                If idPlantaNodo <= 0 OrElse kv.PadreId = idPlantaNodo Then
                    lista.Add(kv)
                End If
            End If
        Next
        lista.Sort(Function(a, b) String.Compare(a.Descripcion, b.Descripcion, StringComparison.OrdinalIgnoreCase))
        For Each item In lista
            dt.Rows.Add(item.IdNodo, item.Descripcion)
        Next
        Return dt
    End Function

    Public Shared Function ListarMaquinasPorSeccion(ByVal idPlantaNodo As Integer, ByVal idSeccionNodo As Integer) As DataTable
        Dim dt As New DataTable("Maquinas")
        dt.Columns.Add("idnodo", GetType(Integer))
        dt.Columns.Add("desc_nodo", GetType(String))
        dt.Rows.Add(0, "Todas las máquinas")
        Dim mapa = ObtenerMapaJerarquia()
        Dim lista As New List(Of InfoNodo)()
        For Each kv In mapa.Values
            If kv.Nivel = 3 AndAlso kv.Activo Then
                Dim incluir As Boolean = True
                If idSeccionNodo > 0 Then
                    incluir = (kv.PadreId = idSeccionNodo)
                ElseIf idPlantaNodo > 0 Then
                    Dim p As InfoNodo = Nothing
                    incluir = (mapa.TryGetValue(kv.PadreId, p) AndAlso p.PadreId = idPlantaNodo) OrElse (kv.PadreId = idPlantaNodo)
                End If
                If incluir Then lista.Add(kv)
            End If
        Next
        lista.Sort(Function(a, b) String.Compare(a.Descripcion, b.Descripcion, StringComparison.OrdinalIgnoreCase))
        For Each item In lista
            dt.Rows.Add(item.IdNodo, item.Descripcion)
        Next
        Return dt
    End Function

    Public Shared Function ListarTecnicosFiltro() As DataTable
        Dim dt As New DataTable("Tecnicos")
        dt.Columns.Add("clave", GetType(String))
        dt.Columns.Add("nombre", GetType(String))
        dt.Rows.Add(String.Empty, "Todos los técnicos")
        Dim conexion As New Conexion()
        Using cnx As New SqlConnection()
            conexion.Conectar(cnx)
            Dim hasFusionCol As Boolean = False
            Dim hasActivoCol As Boolean = False
            Using cmdCol As New SqlCommand("SELECT COL_LENGTH('dbo.personal','fusionado'), COL_LENGTH('dbo.personal','activo')", cnx)
                Using rCol = cmdCol.ExecuteReader()
                    If rCol.Read() Then
                        hasFusionCol = Not IsDBNull(rCol(0))
                        hasActivoCol = Not IsDBNull(rCol(1))
                    End If
                End Using
            End Using
            Dim whereParts As New List(Of String) From {"LTRIM(RTRIM(ISNULL(alias,''))) <> ''"}
            If hasFusionCol Then whereParts.Add("ISNULL(fusionado, 0) = 0")
            If hasActivoCol Then whereParts.Add("ISNULL(activo, 1) = 1")
            Dim sql As String =
                "SELECT LTRIM(RTRIM(ISNULL(alias,''))) AS alias_clean, " &
                "       LTRIM(RTRIM(ISNULL(nombres,'') + ' ' + ISNULL(ap_paterno,''))) AS nombre_completo " &
                "FROM personal " &
                "WHERE " & String.Join(" AND ", whereParts) & " " &
                "ORDER BY LTRIM(RTRIM(ISNULL(alias,'')))"
            Using cmd As New SqlCommand(sql, cnx)
                Using rdr = cmd.ExecuteReader()
                    Dim vistos As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    While rdr.Read()
                        Dim al As String = Convert.ToString(rdr("alias_clean")).Trim()
                        If String.IsNullOrEmpty(al) OrElse Not vistos.Add(al) Then Continue While
                        Dim nom As String = Convert.ToString(rdr("nombre_completo")).Trim()
                        dt.Rows.Add(al, If(String.IsNullOrEmpty(nom), al, String.Format("{0} ({1})", al, nom)))
                    End While
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Shared Function ResolverSubarbolNodos(ByVal filtro As DashboardFiltro, ByRef filtrarPorScope As Boolean, ByRef ambitoDesc As String) As HashSet(Of Integer)
        Dim mapa = ObtenerMapaJerarquia()
        Dim hijosPorPadre As New Dictionary(Of Integer, List(Of Integer))()
        For Each item In mapa.Values
            Dim l As List(Of Integer) = Nothing
            If Not hijosPorPadre.TryGetValue(item.PadreId, l) Then
                l = New List(Of Integer)()
                hijosPorPadre(item.PadreId) = l
            End If
            l.Add(item.IdNodo)
        Next

        Dim raicesFiltro As New List(Of Integer)()
        If filtro IsNot Nothing Then
            If filtro.MaquinaIdNodo > 0 Then
                raicesFiltro.Add(filtro.MaquinaIdNodo)
            ElseIf filtro.SeccionIdNodo > 0 Then
                raicesFiltro.Add(filtro.SeccionIdNodo)
            ElseIf filtro.PlantaIdNodo > 0 Then
                raicesFiltro.Add(filtro.PlantaIdNodo)
            ElseIf filtro.NodosArbolIds IsNot Nothing AndAlso filtro.NodosArbolIds.Count > 0 Then
                For Each nid In filtro.NodosArbolIds
                    If nid > 1 Then raicesFiltro.Add(nid)
                Next
                If filtro.NodosArbolIds.Contains(1) Then
                    filtrarPorScope = False
                    ambitoDesc = "Cambiaso Hnos. S.A.C. (Todas)"
                    Return New HashSet(Of Integer)()
                End If
            End If
        End If

        If raicesFiltro.Count = 0 Then
            filtrarPorScope = False
            ambitoDesc = "Toda la organización"
            Return New HashSet(Of Integer)()
        End If

        filtrarPorScope = True
        Dim nombresAmbito As New List(Of String)()
        Dim expandidos As New HashSet(Of Integer)()
        Dim cola As New Queue(Of Integer)()
        For Each rootId In raicesFiltro
            If expandidos.Add(rootId) Then
                cola.Enqueue(rootId)
                Dim inf As InfoNodo = Nothing
                If mapa.TryGetValue(rootId, inf) AndAlso Not String.IsNullOrWhiteSpace(inf.Descripcion) Then
                    nombresAmbito.Add(inf.Descripcion)
                End If
            End If
        Next
        While cola.Count > 0
            Dim cur As Integer = cola.Dequeue()
            Dim hijos As List(Of Integer) = Nothing
            If hijosPorPadre.TryGetValue(cur, hijos) Then
                For Each h In hijos
                    If expandidos.Add(h) Then cola.Enqueue(h)
                Next
            End If
        End While

        If nombresAmbito.Count = 0 Then
            ambitoDesc = "Nodos seleccionados (" & expandidos.Count.ToString() & ")"
        ElseIf nombresAmbito.Count <= 3 Then
            ambitoDesc = String.Join(", ", nombresAmbito)
        Else
            ambitoDesc = String.Format("{0}, {1} (+{2} más)", nombresAmbito(0), nombresAmbito(1), nombresAmbito.Count - 2)
        End If
        Return expandidos
    End Function

    ''' <summary>
    ''' Algoritmo Sweep-Line para fusionar intervalos de tiempo superpuestos y retornar horas netas exactas.
    ''' Evita sumar períodos de detención solapados cuando múltiples OTs o eventos ocurren simultáneamente.
    ''' </summary>
    Public Shared Function FusionarIntervalosHoras(ByVal intervalos As IEnumerable(Of IntervaloTiempo)) As Double
        If intervalos Is Nothing Then Return 0.0
        Dim limpios As New List(Of KeyValuePair(Of DateTime, DateTime))()
        For Each itv In intervalos
            If itv Is Nothing Then Continue For
            If itv.Fin > itv.Inicio Then
                limpios.Add(New KeyValuePair(Of DateTime, DateTime)(itv.Inicio, itv.Fin))
            End If
        Next
        If limpios.Count = 0 Then Return 0.0

        limpios.Sort(Function(a, b)
                         Dim cmp = a.Key.CompareTo(b.Key)
                         Return If(cmp <> 0, cmp, a.Value.CompareTo(b.Value))
                     End Function)

        Dim totalMin As Double = 0.0
        Dim curIni As DateTime = limpios(0).Key
        Dim curFin As DateTime = limpios(0).Value

        For i As Integer = 1 To limpios.Count - 1
            Dim item = limpios(i)
            If item.Key <= curFin Then
                If item.Value > curFin Then curFin = item.Value
            Else
                totalMin += (curFin - curIni).TotalMinutes
                curIni = item.Key
                curFin = item.Value
            End If
        Next
        totalMin += (curFin - curIni).TotalMinutes
        Return Math.Round(totalMin / 60.0, 2)
    End Function

    Public Shared Sub ResolverAncestrosNodo(ByVal mapa As Dictionary(Of Integer, InfoNodo),
                                            ByVal idNodo As Integer,
                                            ByRef plantaNombre As String,
                                            ByRef seccionNombre As String,
                                            ByRef maquinaNombre As String,
                                            ByRef componenteNombre As String)
        plantaNombre = "(Sin Planta)"
        seccionNombre = "(General / Sin Sección)"
        maquinaNombre = "(Sin Máquina)"
        componenteNombre = "(General)"

        Dim ruta As New List(Of InfoNodo)()
        Dim curId As Integer = idNodo
        Dim visitados As New HashSet(Of Integer)()
        Dim guard As Integer = 0
        While curId > 0 AndAlso guard < 25 AndAlso visitados.Add(curId)
            Dim info As InfoNodo = Nothing
            If Not mapa.TryGetValue(curId, info) Then Exit While
            ruta.Add(info)
            If info.IdNodo = 1 OrElse info.PadreId <= 0 Then Exit While
            curId = info.PadreId
            guard += 1
        End While
        ruta.Reverse()

        Dim descUltimo As String = If(ruta.Count > 0, ruta(ruta.Count - 1).Descripcion, "Nodo " & idNodo.ToString())
        For Each nd In ruta
            Select Case nd.Nivel
                Case 1
                    plantaNombre = nd.Descripcion
                Case 2
                    seccionNombre = nd.Descripcion
                Case 3
                    maquinaNombre = nd.Descripcion
            End Select
        Next

        If maquinaNombre = "(Sin Máquina)" Then
            If seccionNombre <> "(General / Sin Sección)" Then
                maquinaNombre = descUltimo
            Else
                maquinaNombre = descUltimo
            End If
        End If
        If ruta.Count > 0 AndAlso ruta(ruta.Count - 1).Nivel >= 4 Then
            componenteNombre = descUltimo
        ElseIf ruta.Count > 0 AndAlso ruta(ruta.Count - 1).Nivel = 3 Then
            componenteNombre = "(General / Máquina)"
        End If
    End Sub

    Private Shared Sub PoblarTablaTemporalNodos(ByVal cnx As SqlConnection, ByVal scopeIds As HashSet(Of Integer))
        Using cmdDrop As New SqlCommand("IF OBJECT_ID('tempdb..#ScopeNodos') IS NOT NULL DROP TABLE #ScopeNodos; CREATE TABLE #ScopeNodos (idnodo INT NOT NULL PRIMARY KEY);", cnx)
            cmdDrop.ExecuteNonQuery()
        End Using
        If scopeIds Is Nothing OrElse scopeIds.Count = 0 Then Exit Sub

        Dim listaIds As New List(Of Integer)(scopeIds)
        Const loteTam As Integer = 500
        Dim idx As Integer = 0
        While idx < listaIds.Count
            Dim fin As Integer = Math.Min(listaIds.Count - 1, idx + loteTam - 1)
            Dim sb As New StringBuilder("INSERT INTO #ScopeNodos (idnodo) VALUES ")
            Using cmdIns As New SqlCommand()
                cmdIns.Connection = cnx
                For j As Integer = idx To fin
                    Dim pName As String = "@n" & j.ToString()
                    If j > idx Then sb.Append(",")
                    sb.Append("(").Append(pName).Append(")")
                    cmdIns.Parameters.AddWithValue(pName, listaIds(j))
                Next
                cmdIns.CommandText = sb.ToString()
                cmdIns.ExecuteNonQuery()
            End Using
            idx = fin + 1
        End While
    End Sub

    Public Function ConsultarDashboard(ByVal filtro As DashboardFiltro) As DashboardResultado
        If filtro Is Nothing Then filtro = New DashboardFiltro()
        Dim resultado As New DashboardResultado()
        Dim fIni As DateTime = Utilitarios.SafeSqlDateStart(filtro.FechaDesde)
        Dim fFin As DateTime = Utilitarios.SafeSqlDateEnd(filtro.FechaHasta)
        If fFin < fIni Then fFin = Utilitarios.SafeSqlDateEnd(fIni)

        Dim filtrarScope As Boolean = False
        Dim ambitoTxt As String = String.Empty
        Dim scopeIds As HashSet(Of Integer) = ResolverSubarbolNodos(filtro, filtrarScope, ambitoTxt)
        resultado.AmbitoTexto = ambitoTxt
        resultado.PeriodoConsultadoTexto = String.Format("Período: {0} al {1}   |   Ámbito: {2}   |   Técnico: {3}   |   Estado: {4}   |   Tipo: {5}",
                                                         fIni.ToString("dd-MM-yyyy"),
                                                         fFin.ToString("dd-MM-yyyy"),
                                                         ambitoTxt,
                                                         If(String.IsNullOrWhiteSpace(filtro.TecnicoClave), "Todos", filtro.TecnicoClave),
                                                         If(String.IsNullOrWhiteSpace(filtro.EstadoFiltro), "Todos", filtro.EstadoFiltro),
                                                         If(String.IsNullOrWhiteSpace(filtro.TipoMantenimiento), "Todos", filtro.TipoMantenimiento))

        resultado.Kpis = EjecutarConsultaPeriodo(fIni, fFin, filtro, filtrarScope, scopeIds, resultado, True)

        If filtro.CompararPeriodo Then
            Dim diasSpan As Integer = Math.Max(1, CInt((fFin.Date - fIni.Date).TotalDays) + 1)
            Dim prevFin As DateTime = Utilitarios.SafeSqlDateEnd(fIni.Date.AddDays(-1))
            Dim prevIni As DateTime = Utilitarios.SafeSqlDateStart(prevFin.Date.AddDays(-(diasSpan - 1)))
            Dim dummy As New DashboardResultado()
            resultado.KpisAnterior = EjecutarConsultaPeriodo(prevIni, prevFin, filtro, filtrarScope, scopeIds, dummy, False)
            resultado.PeriodoComparadoTexto = String.Format("Comparado vs período anterior: {0} al {1}",
                                                            prevIni.ToString("dd-MM-yyyy"),
                                                            prevFin.ToString("dd-MM-yyyy"))
        End If

        Return resultado
    End Function

    Private Function EjecutarConsultaPeriodo(ByVal fIni As DateTime,
                                             ByVal fFin As DateTime,
                                             ByVal filtro As DashboardFiltro,
                                             ByVal filtrarScope As Boolean,
                                             ByVal scopeIds As HashSet(Of Integer),
                                             ByVal destino As DashboardResultado,
                                             ByVal construirTablasDetalle As Boolean) As KpiResumenData
        Dim kpi As New KpiResumenData()
        Dim mapa As Dictionary(Of Integer, InfoNodo) = ObtenerMapaJerarquia()
        Dim incluirHistorico As Boolean = (fIni < New DateTime(2012, 1, 1))
        Dim tecFilter As String = If(filtro.TecnicoClave, String.Empty).Trim()
        Dim estadoFilter As String = If(filtro.EstadoFiltro, "Todos").Trim()
        Dim tipoFilter As String = If(filtro.TipoMantenimiento, "Todos").Trim()

        Dim conexion As New Conexion()
        Using cnx As New SqlConnection()
            conexion.Conectar(cnx)
            Dim tieneOtNodos As Boolean = False
            Dim tieneOtDetenciones As Boolean = False
            Using cmdObj As New SqlCommand("SELECT OBJECT_ID('dbo.ot_nodos','U'), OBJECT_ID('dbo.ot_detenciones','U')", cnx)
                Using rObj = cmdObj.ExecuteReader()
                    If rObj.Read() Then
                        tieneOtNodos = Not IsDBNull(rObj(0))
                        tieneOtDetenciones = Not IsDBNull(rObj(1))
                    End If
                End Using
            End Using
            If filtrarScope Then
                PoblarTablaTemporalNodos(cnx, scopeIds)
            End If

            ' 1. Obtener universo deduplicado de OTs en el período y ámbito con sus técnicos reales
            Dim tablaOrigenUnion As String =
                "SELECT ot.num_ot, ot.idnodo, ISNULL(ot.idtipo,'') AS idtipo, ISNULL(ot.tipo_trabajo,'') AS tipo_trabajo, " &
                "       ISNULL(ot.id_modo_falla,'Q000') AS id_modo_falla, ot.fecha_inicio_ot, ot.hora_inicio_ot, " &
                "       ot.fecha_fin_ot, ot.hora_fin_ot, UPPER(LTRIM(RTRIM(ISNULL(ot.detencion,'')))) AS detencion, " &
                "       ISNULL(ot.tiempo_detencion, 0) AS tiempo_detencion, LOWER(LTRIM(RTRIM(ISNULL(ot.estado,'')))) AS estado, " &
                "       LTRIM(RTRIM(ISNULL(ot.per_recepcion,''))) AS per_recepcion, LTRIM(RTRIM(ISNULL(ot.per_cierre,''))) AS per_cierre, " &
                "       ISNULL(ot.desc_breve,'') AS desc_breve " &
                "FROM orden_trabajo ot WHERE ot.fecha_inicio_ot BETWEEN @fIni AND @fFin"
            If incluirHistorico Then
                tablaOrigenUnion &= " UNION ALL " &
                    "SELECT oth.num_ot, oth.idnodo, ISNULL(oth.idtipo,'') AS idtipo, ISNULL(oth.tipo_trabajo,'') AS tipo_trabajo, " &
                    "       ISNULL(oth.id_modo_falla,'Q000') AS id_modo_falla, oth.fecha_inicio_ot, oth.hora_inicio_ot, " &
                    "       oth.fecha_fin_ot, oth.hora_fin_ot, UPPER(LTRIM(RTRIM(ISNULL(oth.detencion,'')))) AS detencion, " &
                    "       ISNULL(oth.tiempo_detencion, 0) AS tiempo_detencion, LOWER(LTRIM(RTRIM(ISNULL(oth.estado,'')))) AS estado, " &
                    "       LTRIM(RTRIM(ISNULL(oth.per_recepcion,''))) AS per_recepcion, LTRIM(RTRIM(ISNULL(oth.per_cierre,''))) AS per_cierre, " &
                    "       ISNULL(oth.desc_breve,'') AS desc_breve " &
                    "FROM orden_trabajo_historico oth WHERE oth.fecha_inicio_ot BETWEEN @fIni AND @fFin"
            End If

            Dim filtroScopeSql As String = String.Empty
            If filtrarScope Then
                If tieneOtNodos Then
                    filtroScopeSql = " AND (EXISTS(SELECT 1 FROM #ScopeNodos sn WHERE sn.idnodo = o.idnodo) OR EXISTS(SELECT 1 FROM ot_nodos on2 INNER JOIN #ScopeNodos sn2 ON sn2.idnodo = on2.idnodo WHERE on2.num_ot = o.num_ot)) "
                Else
                    filtroScopeSql = " AND EXISTS(SELECT 1 FROM #ScopeNodos sn WHERE sn.idnodo = o.idnodo) "
                End If
            End If

            Dim sqlOts As String =
                ";WITH OtBase AS (" & tablaOrigenUnion & "), " &
                "PotUnico AS (" &
                "  SELECT pot.num_ot, p.rut, LTRIM(RTRIM(ISNULL(p.alias,''))) AS alias_tec, " &
                "         LTRIM(RTRIM(ISNULL(p.nombres,'') + ' ' + ISNULL(p.ap_paterno,''))) AS nombre_tec " &
                "  FROM personal_ot pot INNER JOIN personal p ON LTRIM(RTRIM(pot.rut)) = LTRIM(RTRIM(p.rut)) " &
                If(incluirHistorico,
                   "  UNION ALL " &
                   "  SELECT poth.num_ot, p2.rut, LTRIM(RTRIM(ISNULL(p2.alias,''))) AS alias_tec, " &
                   "         LTRIM(RTRIM(ISNULL(p2.nombres,'') + ' ' + ISNULL(p2.ap_paterno,''))) AS nombre_tec " &
                   "  FROM personal_ot_historico poth INNER JOIN personal p2 ON LTRIM(RTRIM(poth.rut)) = LTRIM(RTRIM(p2.rut)) ",
                   String.Empty) &
                ") " &
                "SELECT o.num_ot, o.idnodo, o.idtipo, ISNULL(ti.desc_intervencion, o.idtipo) AS desc_intervencion, " &
                "       o.tipo_trabajo, ISNULL(tf.desc_tipo_falla, o.tipo_trabajo) AS desc_tipo_trabajo, " &
                "       o.id_modo_falla, ISNULL(mf.desc_modo_falla, 'Sin Informacion') AS desc_modo_falla, " &
                "       o.fecha_inicio_ot, o.hora_inicio_ot, o.fecha_fin_ot, o.hora_fin_ot, " &
                "       o.detencion, o.tiempo_detencion, o.estado, o.per_recepcion, o.per_cierre, o.desc_breve, " &
                "       ISNULL(pu.alias_tec, '') AS tec_alias, ISNULL(pu.nombre_tec, '') AS tec_nombre " &
                "FROM OtBase o " &
                "LEFT JOIN tipo_falla tf ON tf.id_tipo_falla = o.tipo_trabajo " &
                "LEFT JOIN tipo_intervencion ti ON ti.idtipo = o.idtipo " &
                "LEFT JOIN modo_falla mf ON mf.id_modo_falla = o.id_modo_falla " &
                "LEFT JOIN PotUnico pu ON pu.num_ot = o.num_ot " &
                "WHERE 1 = 1 " & filtroScopeSql &
                "ORDER BY o.fecha_inicio_ot DESC, o.num_ot DESC"

            Dim dtRawOts As New DataTable()
            Using cmd As New SqlCommand(sqlOts, cnx)
                cmd.CommandTimeout = 90
                Utilitarios.AgregarParametroFecha(cmd, "@fIni", fIni)
                Utilitarios.AgregarParametroFecha(cmd, "@fFin", fFin)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dtRawOts)
                End Using
            End Using

            ' Agrupar OTs deduplicadas por num_ot y extraer técnicos participantes
            Dim otsMap As New Dictionary(Of Integer, DataRow)()
            Dim techPorOt As New Dictionary(Of Integer, HashSet(Of String))()
            For Each r As DataRow In dtRawOts.Rows
                Dim numOt As Integer = Convert.ToInt32(r("num_ot"))
                If Not otsMap.ContainsKey(numOt) Then
                    otsMap(numOt) = r
                    techPorOt(numOt) = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                End If
                Dim tAlias As String = Convert.ToString(r("tec_alias")).Trim()
                If Not String.IsNullOrEmpty(tAlias) Then
                    techPorOt(numOt).Add(tAlias)
                End If
            Next

            ' Aplicar filtros globales de Técnico, Estado y Tipo de Mantenimiento coherentemente
            Dim otsFiltradas As New List(Of DataRow)()
            Dim hoy As DateTime = DateTime.Today

            For Each kv In otsMap
                Dim numOt As Integer = kv.Key
                Dim r As DataRow = kv.Value
                Dim stRaw As String = Convert.ToString(r("estado")).Trim().ToLowerInvariant()
                Dim esCerrada As Boolean = (stRaw = "cerrada" OrElse stRaw = "cerrado")
                Dim esAnulada As Boolean = (stRaw = "nula" OrElse stRaw = "anulada" OrElse stRaw = "anulado")
                Dim esAbierta As Boolean = (Not esCerrada AndAlso Not esAnulada)
                Dim techs = techPorOt(numOt)
                Dim tieneTech As Boolean = (techs.Count > 0)
                Dim esEjecucion As Boolean = (esAbierta AndAlso tieneTech)
                Dim esPendiente As Boolean = (esAbierta AndAlso Not tieneTech)
                Dim fIniOt As DateTime = Utilitarios.ObtenerFechaSegura(r("fecha_inicio_ot"), hoy).Date
                Dim antigDias As Integer = Math.Max(0, CInt((hoy - fIniOt).TotalDays))
                Dim esAtrasada As Boolean = (esAbierta AndAlso antigDias > DiasLimiteOtAtrasada)

                If Not String.IsNullOrWhiteSpace(tecFilter) Then
                    Dim pCierre As String = Convert.ToString(r("per_cierre")).Trim()
                    Dim pRec As String = Convert.ToString(r("per_recepcion")).Trim()
                    If Not techs.Contains(tecFilter) AndAlso
                       Not String.Equals(pCierre, tecFilter, StringComparison.OrdinalIgnoreCase) AndAlso
                       Not String.Equals(pRec, tecFilter, StringComparison.OrdinalIgnoreCase) Then
                        Continue For
                    End If
                End If

                Select Case estadoFilter.ToUpperInvariant()
                    Case "PENDIENTES"
                        If Not esPendiente Then Continue For
                    Case "EN EJECUCIÓN", "EN EJECUCION"
                        If Not esEjecucion Then Continue For
                    Case "TERMINADAS", "CERRADAS"
                        If Not esCerrada Then Continue For
                    Case "ATRASADAS"
                        If Not esAtrasada Then Continue For
                    Case "ANULADAS", "NULAS"
                        If Not esAnulada Then Continue For
                End Select

                If Not String.IsNullOrWhiteSpace(tipoFilter) AndAlso Not String.Equals(tipoFilter, "Todos", StringComparison.OrdinalIgnoreCase) Then
                    Dim idTipo As String = Convert.ToString(r("idtipo")).Trim()
                    Dim descInt As String = Convert.ToString(r("desc_intervencion")).Trim()
                    Dim tipoTrab As String = Convert.ToString(r("tipo_trabajo")).Trim()
                    Dim descTrab As String = Convert.ToString(r("desc_tipo_trabajo")).Trim()
                    Dim codigoFiltro As String = tipoFilter.Split("-"c)(0).Trim()
                    If Not String.Equals(idTipo, codigoFiltro, StringComparison.OrdinalIgnoreCase) AndAlso
                       Not String.Equals(descInt, tipoFilter, StringComparison.OrdinalIgnoreCase) AndAlso
                       Not String.Equals(tipoTrab, codigoFiltro, StringComparison.OrdinalIgnoreCase) AndAlso
                       Not String.Equals(descTrab, tipoFilter, StringComparison.OrdinalIgnoreCase) Then
                        Continue For
                    End If
                End If

                otsFiltradas.Add(r)
            Next

            ' 2. Cargar intervalos explícitos de dbo.ot_detenciones (si existe la tabla) para las OTs filtradas / rango
            Dim detPorOt As New Dictionary(Of Integer, List(Of IntervaloTiempo))()
            If tieneOtDetenciones Then
                Dim sqlDet As String =
                    "SELECT d.num_ot, d.idnodo, d.fecha_inicio, d.fecha_fin, d.duracion_horas " &
                    "FROM ot_detenciones d " &
                    "INNER JOIN orden_trabajo ot ON ot.num_ot = d.num_ot " &
                    "WHERE ot.fecha_inicio_ot BETWEEN @fIni AND @fFin"
                Using cmdDet As New SqlCommand(sqlDet, cnx)
                    cmdDet.CommandTimeout = 60
                    Utilitarios.AgregarParametroFecha(cmdDet, "@fIni", fIni)
                    Utilitarios.AgregarParametroFecha(cmdDet, "@fFin", fFin)
                    Using rdr = cmdDet.ExecuteReader()
                        While rdr.Read()
                            Dim numOtDet As Integer = Convert.ToInt32(rdr("num_ot"))
                            Dim dIni As DateTime = Convert.ToDateTime(rdr("fecha_inicio"))
                            Dim dur As Double = Utilitarios.SafeDouble(rdr("duracion_horas"), 0.0)
                            Dim dFin As DateTime = If(IsDBNull(rdr("fecha_fin")), dIni.AddHours(Math.Max(0.05, dur)), Convert.ToDateTime(rdr("fecha_fin")))
                            If dFin <= dIni AndAlso dur > 0 Then dFin = dIni.AddHours(dur)
                            Dim l As List(Of IntervaloTiempo) = Nothing
                            If Not detPorOt.TryGetValue(numOtDet, l) Then
                                l = New List(Of IntervaloTiempo)()
                                detPorOt(numOtDet) = l
                            End If
                            l.Add(New IntervaloTiempo With {
                                .NumOt = numOtDet,
                                .IdNodo = Convert.ToInt32(rdr("idnodo")),
                                .Inicio = dIni,
                                .Fin = dFin
                            })
                        End While
                    End Using
                End Using
            End If

            ' 3. Agregar todas las métricas KPI deduplicadas y construir estructuras tabulares
            Dim intervalosGlobales As New List(Of IntervaloTiempo)()
            Dim intervalosPorMaquina As New Dictionary(Of String, List(Of IntervaloTiempo))(StringComparer.OrdinalIgnoreCase)
            Dim dicMaq As New Dictionary(Of String, Integer())(StringComparer.OrdinalIgnoreCase)     ' 0=Tot,1=Cer,2=Abi,3=Fallas
            Dim dicComp As New Dictionary(Of String, Object())(StringComparer.OrdinalIgnoreCase)     ' 0=PadreMaq,1=Tot,2=Cer,3=Abi
            Dim dicSec As New Dictionary(Of String, Integer())(StringComparer.OrdinalIgnoreCase)     ' 0=Tot,1=Pend,2=Term,3=Prev
            Dim secIntervalos As New Dictionary(Of String, List(Of IntervaloTiempo))(StringComparer.OrdinalIgnoreCase)
            Dim dicRec As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim dicCerTec As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim dicCargaTec As New Dictionary(Of String, Object())(StringComparer.OrdinalIgnoreCase) ' 0=OtsAsig,1=Cerradas,2=HrsDet
            Dim dicTipoTrab As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim dicCausas As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim dicTurno As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim dicDia As New Dictionary(Of DateTime, Integer)()
            Dim dicMes As New Dictionary(Of String, Integer)()

            Dim dtAtrasadas As New DataTable("OtsAtrasadas")
            dtAtrasadas.Columns.Add("N° OT", GetType(Integer))
            dtAtrasadas.Columns.Add("Máquina", GetType(String))
            dtAtrasadas.Columns.Add("Sección", GetType(String))
            dtAtrasadas.Columns.Add("Fecha Inicio", GetType(DateTime))
            dtAtrasadas.Columns.Add("Antigüedad (Días)", GetType(Integer))
            dtAtrasadas.Columns.Add("Estado", GetType(String))
            dtAtrasadas.Columns.Add("Descripción Breve", GetType(String))

            Dim dtOtsDedup As New DataTable("OTsConsolidadas")
            dtOtsDedup.Columns.Add("N° OT", GetType(Integer))
            dtOtsDedup.Columns.Add("Sección", GetType(String))
            dtOtsDedup.Columns.Add("Máquina", GetType(String))
            dtOtsDedup.Columns.Add("Tipo Trabajo", GetType(String))
            dtOtsDedup.Columns.Add("Estado", GetType(String))
            dtOtsDedup.Columns.Add("Fecha/Hora Inicio", GetType(DateTime))
            dtOtsDedup.Columns.Add("Detención (Hrs)", GetType(Double))
            dtOtsDedup.Columns.Add("Recibido Por", GetType(String))
            dtOtsDedup.Columns.Add("Cerrada Por", GetType(String))
            dtOtsDedup.Columns.Add("Descripción", GetType(String))

            Dim sumAntigAtrasadas As Long = 0
            Dim maxAntigAtrasada As Integer = 0
            Dim eventosDet As Integer = 0

            For Each r In otsFiltradas
                Dim numOt As Integer = Convert.ToInt32(r("num_ot"))
                Dim idNodo As Integer = Convert.ToInt32(r("idnodo"))
                Dim stRaw As String = Convert.ToString(r("estado")).Trim().ToLowerInvariant()
                Dim esCerrada As Boolean = (stRaw = "cerrada" OrElse stRaw = "cerrado")
                Dim esAnulada As Boolean = (stRaw = "nula" OrElse stRaw = "anulada" OrElse stRaw = "anulado")
                Dim esAbierta As Boolean = (Not esCerrada AndAlso Not esAnulada)
                Dim techs = techPorOt(numOt)
                Dim tieneTech As Boolean = (techs.Count > 0)
                Dim fIniOt As DateTime = CombinarFechaHoraSafe(r("fecha_inicio_ot"), r("hora_inicio_ot"))
                Dim fFinOt As DateTime = CombinarFechaHoraSafe(r("fecha_fin_ot"), r("hora_fin_ot"))
                Dim detFlag As String = Convert.ToString(r("detencion")).Trim().ToUpperInvariant()
                Dim hrsOt As Double = Utilitarios.SafeDouble(r("tiempo_detencion"), 0.0)
                Dim idTipo As String = Convert.ToString(r("idtipo")).Trim().ToUpperInvariant()
                Dim descTipoTrab As String = Convert.ToString(r("desc_tipo_trabajo")).Trim()
                Dim descModoFalla As String = Convert.ToString(r("desc_modo_falla")).Trim()
                Dim pRec As String = Convert.ToString(r("per_recepcion")).Trim()
                Dim pCer As String = Convert.ToString(r("per_cierre")).Trim()
                Dim descBreve As String = Convert.ToString(r("desc_breve")).Trim()

                kpi.TotalOts += 1
                If esCerrada Then
                    kpi.Terminadas += 1
                ElseIf esAnulada Then
                    kpi.Anuladas += 1
                ElseIf tieneTech Then
                    kpi.EnEjecucion += 1
                Else
                    kpi.Pendientes += 1
                End If

                If Not esAnulada AndAlso (idTipo = "CO" OrElse detFlag = "SI") Then
                    kpi.OtCorrectivasConFalla += 1
                End If

                Dim plNom As String = "", secNom As String = "", maqNom As String = "", compNom As String = ""
                ResolverAncestrosNodo(mapa, idNodo, plNom, secNom, maqNom, compNom)

                If esAbierta Then
                    Dim diasAntig As Integer = Math.Max(0, CInt((DateTime.Today - fIniOt.Date).TotalDays))
                    If diasAntig > DiasLimiteOtAtrasada Then
                        kpi.OtsAtrasadas += 1
                        sumAntigAtrasadas += diasAntig
                        If diasAntig > maxAntigAtrasada Then maxAntigAtrasada = diasAntig
                        If construirTablasDetalle Then
                            dtAtrasadas.Rows.Add(numOt, maqNom, secNom, fIniOt, diasAntig, If(tieneTech, "En Ejecución", "Pendiente"), descBreve)
                        End If
                    End If
                End If

                ' Máquina
                Dim arrM As Integer() = Nothing
                If Not dicMaq.TryGetValue(maqNom, arrM) Then
                    arrM = New Integer() {0, 0, 0, 0}
                    dicMaq(maqNom) = arrM
                End If
                arrM(0) += 1
                If esCerrada Then
                    arrM(1) += 1
                ElseIf esAbierta Then
                    arrM(2) += 1
                End If
                If Not esAnulada AndAlso (idTipo = "CO" OrElse detFlag = "SI") Then arrM(3) += 1

                ' Componente
                If Not String.IsNullOrEmpty(compNom) Then
                    Dim cKey As String = compNom & "||" & maqNom
                    Dim arrC As Object() = Nothing
                    If Not dicComp.TryGetValue(cKey, arrC) Then
                        arrC = New Object() {compNom, maqNom, 0, 0, 0}
                        dicComp(cKey) = arrC
                    End If
                    arrC(2) = CInt(arrC(2)) + 1
                    If esCerrada Then
                        arrC(3) = CInt(arrC(3)) + 1
                    ElseIf esAbierta Then
                        arrC(4) = CInt(arrC(4)) + 1
                    End If
                End If

                ' Sección
                Dim arrS As Integer() = Nothing
                If Not dicSec.TryGetValue(secNom, arrS) Then
                    arrS = New Integer() {0, 0, 0, 0}
                    dicSec(secNom) = arrS
                End If
                arrS(0) += 1
                If esCerrada Then
                    arrS(2) += 1
                ElseIf esAbierta Then
                    arrS(1) += 1
                End If

                ' Intervalos de detención por OT (sin doble suma)
                Dim otDetList As List(Of IntervaloTiempo) = Nothing
                If detPorOt.TryGetValue(numOt, otDetList) AndAlso otDetList.Count > 0 Then
                    For Each itv In otDetList
                        eventosDet += 1
                        intervalosGlobales.Add(itv)
                        Dim lMaq As List(Of IntervaloTiempo) = Nothing
                        If Not intervalosPorMaquina.TryGetValue(maqNom, lMaq) Then
                            lMaq = New List(Of IntervaloTiempo)()
                            intervalosPorMaquina(maqNom) = lMaq
                        End If
                        lMaq.Add(itv)
                        Dim lSec As List(Of IntervaloTiempo) = Nothing
                        If Not secIntervalos.TryGetValue(secNom, lSec) Then
                            lSec = New List(Of IntervaloTiempo)()
                            secIntervalos(secNom) = lSec
                        End If
                        lSec.Add(itv)
                    Next
                ElseIf Not esAnulada AndAlso detFlag = "SI" AndAlso hrsOt > 0 Then
                    eventosDet += 1
                    Dim itvFin As DateTime = If(fFinOt > fIniOt AndAlso (fFinOt - fIniOt).TotalHours <= 720, fFinOt, fIniOt.AddHours(Math.Min(720.0, hrsOt)))
                    Dim itvFallback As New IntervaloTiempo With {
                        .NumOt = numOt,
                        .IdNodo = idNodo,
                        .Inicio = fIniOt,
                        .Fin = itvFin
                    }
                    intervalosGlobales.Add(itvFallback)
                    Dim lMaq As List(Of IntervaloTiempo) = Nothing
                    If Not intervalosPorMaquina.TryGetValue(maqNom, lMaq) Then
                        lMaq = New List(Of IntervaloTiempo)()
                        intervalosPorMaquina(maqNom) = lMaq
                    End If
                    lMaq.Add(itvFallback)
                    Dim lSec As List(Of IntervaloTiempo) = Nothing
                    If Not secIntervalos.TryGetValue(secNom, lSec) Then
                        lSec = New List(Of IntervaloTiempo)()
                        secIntervalos(secNom) = lSec
                    End If
                    lSec.Add(itvFallback)
                End If

                ' Recibidas / Cerradas / Carga de trabajo
                If Not String.IsNullOrEmpty(pRec) Then
                    dicRec(pRec) = If(dicRec.ContainsKey(pRec), dicRec(pRec) + 1, 1)
                End If
                If esCerrada AndAlso Not String.IsNullOrEmpty(pCer) Then
                    dicCerTec(pCer) = If(dicCerTec.ContainsKey(pCer), dicCerTec(pCer) + 1, 1)
                End If
                For Each tAl In techs
                    Dim arrT As Object() = Nothing
                    If Not dicCargaTec.TryGetValue(tAl, arrT) Then
                        arrT = New Object() {0, 0, 0.0}
                        dicCargaTec(tAl) = arrT
                    End If
                    arrT(0) = CInt(arrT(0)) + 1
                    If esCerrada Then arrT(1) = CInt(arrT(1)) + 1
                    arrT(2) = CDbl(arrT(2)) + Math.Max(0.0, hrsOt)
                    kpi.HorasTrabajoRegistradas += Math.Max(0.0, hrsOt)
                Next
                If Not String.IsNullOrEmpty(pCer) AndAlso esCerrada AndAlso Not techs.Contains(pCer) Then
                    Dim arrT As Object() = Nothing
                    If Not dicCargaTec.TryGetValue(pCer, arrT) Then
                        arrT = New Object() {0, 0, 0.0}
                        dicCargaTec(pCer) = arrT
                    End If
                    arrT(1) = CInt(arrT(1)) + 1
                End If

                ' Tipo trabajo & Causa de Falla
                Dim ttShow As String = If(String.IsNullOrEmpty(descTipoTrab), "Sin Clasificar", descTipoTrab)
                dicTipoTrab(ttShow) = If(dicTipoTrab.ContainsKey(ttShow), dicTipoTrab(ttShow) + 1, 1)

                If Not String.IsNullOrEmpty(descModoFalla) AndAlso Not String.Equals(descModoFalla, "Sin Informacion", StringComparison.OrdinalIgnoreCase) Then
                    dicCausas(descModoFalla) = If(dicCausas.ContainsKey(descModoFalla), dicCausas(descModoFalla) + 1, 1)
                Else
                    Dim altCausa As String = "Trabajo: " & ttShow
                    dicCausas(altCausa) = If(dicCausas.ContainsKey(altCausa), dicCausas(altCausa) + 1, 1)
                End If

                ' Turno
                Dim td As TimeSpan = fIniOt.TimeOfDay
                Dim turnoNom As String = If(td < New TimeSpan(7, 30, 0), "Turno Noche", If(td < New TimeSpan(15, 0, 0), "Turno Mañana", "Turno Tarde"))
                dicTurno(turnoNom) = If(dicTurno.ContainsKey(turnoNom), dicTurno(turnoNom) + 1, 1)

                ' Día & Mes
                Dim dKey As DateTime = fIniOt.Date
                dicDia(dKey) = If(dicDia.ContainsKey(dKey), dicDia(dKey) + 1, 1)
                Dim mKey As String = fIniOt.ToString("yyyy-MM", CultureInfo.InvariantCulture)
                dicMes(mKey) = If(dicMes.ContainsKey(mKey), dicMes(mKey) + 1, 1)

                If construirTablasDetalle Then
                    Dim estEtiqueta As String = If(esCerrada, "Terminada", If(esAnulada, "Anulada", If(tieneTech, "En Ejecución", "Pendiente")))
                    dtOtsDedup.Rows.Add(numOt, secNom, maqNom, ttShow, estEtiqueta, fIniOt, Math.Round(hrsOt, 2), pRec, pCer, descBreve)
                End If
            Next

            ' Cálculos derivados OT & Detenciones
            Dim baseCumplimiento As Integer = Math.Max(0, kpi.TotalOts - kpi.Anuladas)
            kpi.PorcentajeCumplimientoOt = If(baseCumplimiento > 0, Math.Round((kpi.Terminadas / CDbl(baseCumplimiento)) * 100.0, 1), 0.0)
            kpi.PorcentajeAtrasadas = If(baseCumplimiento > 0, Math.Round((kpi.OtsAtrasadas / CDbl(baseCumplimiento)) * 100.0, 1), 0.0)
            kpi.AntiguedadPromedioDias = If(kpi.OtsAtrasadas > 0, Math.Round(sumAntigAtrasadas / CDbl(kpi.OtsAtrasadas), 1), 0.0)
            kpi.AntiguedadMaximaDias = maxAntigAtrasada

            ' Fusionar intervalos por máquina evitando solapamiento en el mismo equipo, y tiempo neto global
            kpi.EventosDetencion = eventosDet
            Dim sumHorasPorMaqSinSolape As Double = 0.0
            Dim criticasCount As Integer = 0
            Dim listaDetMaq As New List(Of Object())()
            For Each kvMaq In intervalosPorMaquina
                Dim hrsNetMaq As Double = FusionarIntervalosHoras(kvMaq.Value)
                sumHorasPorMaqSinSolape += hrsNetMaq
                If hrsNetMaq >= 2.0 OrElse kvMaq.Value.Count >= 2 Then criticasCount += 1
                listaDetMaq.Add(New Object() {kvMaq.Key, kvMaq.Value.Count, hrsNetMaq, If(kvMaq.Value.Count > 0, Math.Round(hrsNetMaq / kvMaq.Value.Count, 2), 0.0)})
            Next
            kpi.HorasDetencionNetas = Math.Round(FusionarIntervalosHoras(intervalosGlobales), 2)
            If kpi.HorasDetencionNetas <= 0.0 AndAlso sumHorasPorMaqSinSolape > 0.0 Then
                kpi.HorasDetencionNetas = Math.Round(sumHorasPorMaqSinSolape, 2)
            End If
            kpi.PromedioDuracionDetencion = If(kpi.EventosDetencion > 0, Math.Round(sumHorasPorMaqSinSolape / kpi.EventosDetencion, 2), 0.0)
            kpi.MaquinasCriticasDetencion = criticasCount
            kpi.MaquinasIntervenidas = dicMaq.Count
            kpi.SeccionesConActividad = dicSec.Count
            kpi.TecnicosParticipantes = dicCargaTec.Count

            ' 4. Mantención Preventiva en rango y ámbito
            Dim mpFiltroSql As String = If(filtrarScope,
                " INNER JOIN #ScopeNodos snm ON snm.idnodo = mp.idnodo ",
                String.Empty)
            Dim sqlMp As String =
                "SELECT mp.idmant, mp.idnodo, ISNULL(mp.tipo_mantencion,'') AS tipo_mantencion, " &
                "       c.idciclo, c.fecha_inicio, c.fecha_termino, ISNULL(c.duracion,0) AS duracion, " &
                "       LTRIM(RTRIM(ISNULL(c.estado_ciclo,''))) AS estado_ciclo, ISNULL(c.obs_ciclo,'') AS obs_ciclo " &
                "FROM ciclo_mp c " &
                "INNER JOIN mant_preventiva mp ON mp.idmant = c.idmant " &
                mpFiltroSql &
                "WHERE c.fecha_inicio BETWEEN @fIni AND @fFin " &
                "ORDER BY c.fecha_inicio DESC"

            Dim dtMpRaw As New DataTable()
            Using cmdMp As New SqlCommand(sqlMp, cnx)
                cmdMp.CommandTimeout = 60
                Utilitarios.AgregarParametroFecha(cmdMp, "@fIni", fIni)
                Utilitarios.AgregarParametroFecha(cmdMp, "@fFin", fFin)
                Using daMp As New SqlDataAdapter(cmdMp)
                    daMp.Fill(dtMpRaw)
                End Using
            End Using

            Dim dtPrevDet As New DataTable("PreventivaDetalle")
            dtPrevDet.Columns.Add("ID MP", GetType(Integer))
            dtPrevDet.Columns.Add("ID Ciclo", GetType(Integer))
            dtPrevDet.Columns.Add("Máquina", GetType(String))
            dtPrevDet.Columns.Add("Sección", GetType(String))
            dtPrevDet.Columns.Add("Tipo MP", GetType(String))
            dtPrevDet.Columns.Add("Fecha Inicio", GetType(DateTime))
            dtPrevDet.Columns.Add("Fecha Término", GetType(DateTime))
            dtPrevDet.Columns.Add("Duración (Hrs)", GetType(Double))
            dtPrevDet.Columns.Add("Estado", GetType(String))

            For Each rMp As DataRow In dtMpRaw.Rows
                Dim idN As Integer = Convert.ToInt32(rMp("idnodo"))
                Dim tipoMp As String = Convert.ToString(rMp("tipo_mantencion")).Trim()
                If Not String.IsNullOrWhiteSpace(tipoFilter) AndAlso Not String.Equals(tipoFilter, "Todos", StringComparison.OrdinalIgnoreCase) Then
                    Dim cCod As String = tipoFilter.Split("-"c)(0).Trim()
                    If cCod = "CO" OrElse cCod = "OP" OrElse cCod = "OTR" Then
                        Continue For
                    End If
                    If cCod <> "PR" AndAlso Not String.Equals(tipoMp, tipoFilter, StringComparison.OrdinalIgnoreCase) Then
                        Continue For
                    End If
                End If

                Dim fTerm As DateTime = Utilitarios.ObtenerFechaSegura(rMp("fecha_termino"), DateTime.Today)
                Dim stCiclo As String = Convert.ToString(rMp("estado_ciclo")).Trim()
                Dim esCumplida As Boolean = stCiclo.Equals("Terminado", StringComparison.OrdinalIgnoreCase) OrElse
                                            stCiclo.Equals("Cumplido", StringComparison.OrdinalIgnoreCase) OrElse
                                            stCiclo.Equals("Cerrada", StringComparison.OrdinalIgnoreCase)
                Dim esVencida As Boolean = (Not esCumplida AndAlso fTerm.Date < DateTime.Today)

                kpi.MpProgramadas += 1
                If esCumplida Then
                    kpi.MpCumplidas += 1
                ElseIf esVencida Then
                    kpi.MpVencidas += 1
                Else
                    kpi.MpPendientes += 1
                End If

                Dim plN As String = "", secN As String = "", maqN As String = "", compN As String = ""
                ResolverAncestrosNodo(mapa, idN, plN, secN, maqN, compN)

                Dim arrSecMp As Integer() = Nothing
                If Not dicSec.TryGetValue(secN, arrSecMp) Then
                    arrSecMp = New Integer() {0, 0, 0, 0}
                    dicSec(secN) = arrSecMp
                End If
                arrSecMp(3) += 1

                If construirTablasDetalle Then
                    Dim estadoShow As String = If(esCumplida, "Cumplida", If(esVencida, "Vencida", "Pendiente"))
                    dtPrevDet.Rows.Add(Convert.ToInt32(rMp("idmant")), Convert.ToInt32(rMp("idciclo")), maqN, secN, tipoMp,
                                       Utilitarios.ObtenerFechaSegura(rMp("fecha_inicio")), fTerm,
                                       Math.Round(Utilitarios.SafeDouble(rMp("duracion"), 0.0), 2), estadoShow)
                End If
            Next
            kpi.PorcentajeCumplimientoMp = If(kpi.MpProgramadas > 0, Math.Round((kpi.MpCumplidas / CDbl(kpi.MpProgramadas)) * 100.0, 1), 0.0)
            kpi.SeccionesConActividad = dicSec.Count

            ' Top resumen strings
            If dicMaq.Count > 0 Then
                Dim topM = dicMaq.OrderByDescending(Function(x) x.Value(0)).First()
                kpi.TopMaquinaNombre = topM.Key
                kpi.TopMaquinaOts = topM.Value(0)
            End If
            If dicComp.Count > 0 Then
                Dim topC = dicComp.OrderByDescending(Function(x) CInt(x.Value(2))).First()
                kpi.TopComponenteNombre = String.Format("{0} [{1}]", topC.Value(0), topC.Value(1))
                kpi.TopComponenteOts = CInt(topC.Value(2))
            End If
            If dicCerTec.Count > 0 Then
                Dim topT = dicCerTec.OrderByDescending(Function(x) x.Value).First()
                kpi.TopTecnicoNombre = topT.Key
                kpi.TopTecnicoCantidad = topT.Value
            ElseIf dicCargaTec.Count > 0 Then
                Dim topT2 = dicCargaTec.OrderByDescending(Function(x) CInt(x.Value(0))).First()
                kpi.TopTecnicoNombre = topT2.Key
                kpi.TopTecnicoCantidad = CInt(topT2.Value(0))
            End If

            If Not construirTablasDetalle Then Return kpi

            ' Construir DataTables limpias y ordenadas
            ' 1. Estados
            Dim dtEst As New DataTable("Estados")
            dtEst.Columns.Add("Estado", GetType(String))
            dtEst.Columns.Add("Cantidad OTs", GetType(Integer))
            dtEst.Columns.Add("% del Total", GetType(String))
            dtEst.Rows.Add("Pendiente", kpi.Pendientes, PctTxt(kpi.Pendientes, kpi.TotalOts))
            dtEst.Rows.Add("En Ejecución", kpi.EnEjecucion, PctTxt(kpi.EnEjecucion, kpi.TotalOts))
            dtEst.Rows.Add("Terminada", kpi.Terminadas, PctTxt(kpi.Terminadas, kpi.TotalOts))
            dtEst.Rows.Add("Anulada", kpi.Anuladas, PctTxt(kpi.Anuladas, kpi.TotalOts))
            dtEst.Rows.Add("Total General", kpi.TotalOts, "100.0 %")
            destino.DtEstados = dtEst

            ' 2. Top Máquinas
            Dim dtTopM As New DataTable("TopMaquinas")
            dtTopM.Columns.Add("Ranking", GetType(Integer))
            dtTopM.Columns.Add("Máquina / Equipo", GetType(String))
            dtTopM.Columns.Add("Total OTs", GetType(Integer))
            dtTopM.Columns.Add("% Participación", GetType(String))
            dtTopM.Columns.Add("OTs Cerradas", GetType(Integer))
            dtTopM.Columns.Add("OTs Abiertas", GetType(Integer))
            dtTopM.Columns.Add("Hrs Detención", GetType(Double))
            dtTopM.Columns.Add("% Resueltas", GetType(String))
            Dim rkM As Integer = 1
            For Each kv In dicMaq.OrderByDescending(Function(x) x.Value(0))
                Dim totMaqFila As Integer = kv.Value(0)
                Dim cerM As Integer = kv.Value(1)
                Dim abiM As Integer = kv.Value(2)
                Dim hDet As Double = If(intervalosPorMaquina.ContainsKey(kv.Key), FusionarIntervalosHoras(intervalosPorMaquina(kv.Key)), 0.0)
                dtTopM.Rows.Add(rkM, kv.Key, totMaqFila, PctTxt(totMaqFila, kpi.TotalOts), cerM, abiM, hDet, PctTxt(cerM, totMaqFila))
                rkM += 1
            Next
            destino.DtTopMaquinas = dtTopM

            ' 3. Top Componentes
            Dim dtTopC As New DataTable("TopComponentes")
            dtTopC.Columns.Add("Ranking", GetType(Integer))
            dtTopC.Columns.Add("Componente / Parte", GetType(String))
            dtTopC.Columns.Add("Máquina Asociada", GetType(String))
            dtTopC.Columns.Add("Total OTs", GetType(Integer))
            dtTopC.Columns.Add("% Participación", GetType(String))
            dtTopC.Columns.Add("OTs Cerradas", GetType(Integer))
            dtTopC.Columns.Add("OTs Abiertas", GetType(Integer))
            Dim rkC As Integer = 1
            For Each kv In dicComp.OrderByDescending(Function(x) CInt(x.Value(2)))
                Dim totC As Integer = CInt(kv.Value(2))
                dtTopC.Rows.Add(rkC, kv.Value(0), kv.Value(1), totC, PctTxt(totC, kpi.TotalOts), CInt(kv.Value(3)), CInt(kv.Value(4)))
                rkC += 1
            Next
            destino.DtTopComponentes = dtTopC

            ' 4. Distribución por Sección
            Dim dtSec As New DataTable("PorSeccion")
            dtSec.Columns.Add("Sección", GetType(String))
            dtSec.Columns.Add("Total OTs", GetType(Integer))
            dtSec.Columns.Add("Pendientes", GetType(Integer))
            dtSec.Columns.Add("Terminadas", GetType(Integer))
            dtSec.Columns.Add("Horas Detención", GetType(Double))
            dtSec.Columns.Add("Preventivas", GetType(Integer))
            For Each kv In dicSec.OrderByDescending(Function(x) x.Value(0))
                Dim hSec As Double = If(secIntervalos.ContainsKey(kv.Key), FusionarIntervalosHoras(secIntervalos(kv.Key)), 0.0)
                dtSec.Rows.Add(kv.Key, kv.Value(0), kv.Value(1), kv.Value(2), hSec, kv.Value(3))
            Next
            destino.DtSecciones = dtSec

            ' 5. Carga de Trabajo de Técnicos
            Dim dtCarga As New DataTable("CargaTecnicos")
            dtCarga.Columns.Add("Ranking", GetType(Integer))
            dtCarga.Columns.Add("Técnico", GetType(String))
            dtCarga.Columns.Add("OTs Asignadas", GetType(Integer))
            dtCarga.Columns.Add("OTs Cerradas", GetType(Integer))
            dtCarga.Columns.Add("Horas Registradas", GetType(Double))
            Dim rkCt As Integer = 1
            For Each kv In dicCargaTec.OrderByDescending(Function(x) CInt(x.Value(0))).ThenByDescending(Function(x) CInt(x.Value(1)))
                dtCarga.Rows.Add(rkCt, kv.Key, CInt(kv.Value(0)), CInt(kv.Value(1)), Math.Round(CDbl(kv.Value(2)), 2))
                rkCt += 1
            Next
            destino.DtCargaTecnicos = dtCarga

            ' 6. Recibidas Por / Cerradas Por Técnico (compatibilidad UI existente)
            Dim dtRec As New DataTable("RecibidasPor")
            dtRec.Columns.Add("Ranking", GetType(Integer))
            dtRec.Columns.Add("Recibido Por", GetType(String))
            dtRec.Columns.Add("Cantidad OTs", GetType(Integer))
            dtRec.Columns.Add("% del Total", GetType(String))
            Dim totRec As Integer = dicRec.Values.Sum()
            Dim rkR As Integer = 1
            For Each kv In dicRec.OrderByDescending(Function(x) x.Value)
                dtRec.Rows.Add(rkR, kv.Key, kv.Value, PctTxt(kv.Value, totRec))
                rkR += 1
            Next
            destino.DtRecibidasPor = dtRec

            Dim dtCerT As New DataTable("CerradasPorTec")
            dtCerT.Columns.Add("Ranking", GetType(Integer))
            dtCerT.Columns.Add("Técnico / Personal", GetType(String))
            dtCerT.Columns.Add("OTs Cerradas", GetType(Integer))
            dtCerT.Columns.Add("% del Total Cerradas", GetType(String))
            Dim totCerT As Integer = dicCerTec.Values.Sum()
            Dim rkT As Integer = 1
            For Each kv In dicCerTec.OrderByDescending(Function(x) x.Value)
                dtCerT.Rows.Add(rkT, kv.Key, kv.Value, PctTxt(kv.Value, totCerT))
                rkT += 1
            Next
            destino.DtCerradasPorTec = dtCerT

            ' 7. Tipo de Trabajo / Causas de Falla
            Dim dtTf As New DataTable("TipoFalla")
            dtTf.Columns.Add("Tipo de Trabajo / Falla", GetType(String))
            dtTf.Columns.Add("Cantidad OTs", GetType(Integer))
            dtTf.Columns.Add("% del Total", GetType(String))
            Dim totTf As Integer = dicTipoTrab.Values.Sum()
            For Each kv In dicTipoTrab.OrderByDescending(Function(x) x.Value)
                dtTf.Rows.Add(kv.Key, kv.Value, PctTxt(kv.Value, totTf))
            Next
            destino.DtTipoFalla = dtTf

            Dim dtCau As New DataTable("CausasFalla")
            dtCau.Columns.Add("Causa / Modo de Falla", GetType(String))
            dtCau.Columns.Add("Cantidad OTs", GetType(Integer))
            dtCau.Columns.Add("% del Total", GetType(String))
            Dim totCau As Integer = dicCausas.Values.Sum()
            For Each kv In dicCausas.OrderByDescending(Function(x) x.Value)
                dtCau.Rows.Add(kv.Key, kv.Value, PctTxt(kv.Value, totCau))
            Next
            destino.DtCausasFalla = dtCau

            ' 8. Turno, Día, Mes
            Dim dtTur As New DataTable("Turnos")
            dtTur.Columns.Add("Turno", GetType(String))
            dtTur.Columns.Add("Cantidad OTs", GetType(Integer))
            dtTur.Columns.Add("% del Total", GetType(String))
            Dim totTur As Integer = dicTurno.Values.Sum()
            For Each kv In dicTurno.OrderByDescending(Function(x) x.Value)
                dtTur.Rows.Add(kv.Key, kv.Value, PctTxt(kv.Value, totTur))
            Next
            destino.DtTurnos = dtTur

            Dim dtD As New DataTable("PorDia")
            dtD.Columns.Add("Fecha", GetType(String))
            dtD.Columns.Add("Cantidad OTs", GetType(Integer))
            dtD.Columns.Add("% Período", GetType(String))
            Dim totD As Integer = dicDia.Values.Sum()
            For Each kv In dicDia.OrderByDescending(Function(x) x.Key)
                dtD.Rows.Add(kv.Key.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture), kv.Value, PctTxt(kv.Value, totD))
            Next
            destino.DtPorDia = dtD

            Dim dtM As New DataTable("PorMes")
            dtM.Columns.Add("Mes", GetType(String))
            dtM.Columns.Add("Cantidad OTs", GetType(Integer))
            dtM.Columns.Add("% Período", GetType(String))
            Dim totM As Integer = dicMes.Values.Sum()
            For Each kv In dicMes.OrderBy(Function(x) x.Key)
                dtM.Rows.Add(kv.Key, kv.Value, PctTxt(kv.Value, totM))
            Next
            destino.DtPorMes = dtM

            ' 9. Detenciones por Máquina y Resumen Preventivo
            Dim dtDetMaq As New DataTable("DetencionesMaquina")
            dtDetMaq.Columns.Add("Máquina / Equipo", GetType(String))
            dtDetMaq.Columns.Add("Eventos", GetType(Integer))
            dtDetMaq.Columns.Add("Horas Netas", GetType(Double))
            dtDetMaq.Columns.Add("Promedio (Hrs/Ev)", GetType(Double))
            For Each rowArr In listaDetMaq.OrderByDescending(Function(x) CDbl(x(2)))
                dtDetMaq.Rows.Add(rowArr(0), rowArr(1), rowArr(2), rowArr(3))
            Next
            destino.DtDetencionesMaquina = dtDetMaq

            Dim dtPrevRes As New DataTable("ResumenPreventivo")
            dtPrevRes.Columns.Add("Estado Preventivo", GetType(String))
            dtPrevRes.Columns.Add("Cantidad Ciclos", GetType(Integer))
            dtPrevRes.Columns.Add("% sobre Programadas", GetType(String))
            dtPrevRes.Rows.Add("Cumplidas", kpi.MpCumplidas, PctTxt(kpi.MpCumplidas, kpi.MpProgramadas))
            dtPrevRes.Rows.Add("Pendientes (En Plazo)", kpi.MpPendientes, PctTxt(kpi.MpPendientes, kpi.MpProgramadas))
            dtPrevRes.Rows.Add("Vencidas", kpi.MpVencidas, PctTxt(kpi.MpVencidas, kpi.MpProgramadas))
            dtPrevRes.Rows.Add("Total Programadas", kpi.MpProgramadas, If(kpi.MpProgramadas > 0, "100.0 %", "0.0 %"))
            destino.DtPreventivaResumen = dtPrevRes

            destino.DtPreventivaDetalle = dtPrevDet
            destino.DtAtrasadasDetalle = dtAtrasadas
            destino.DtOtsDeduplicadas = dtOtsDedup
        End Using

        Return kpi
    End Function

    Private Shared Function PctTxt(ByVal valor As Integer, ByVal total As Integer) As String
        If total <= 0 Then Return "0.0 %"
        Return Math.Round((valor / CDbl(total)) * 100.0, 1).ToString("0.0", CultureInfo.InvariantCulture) & " %"
    End Function

    Private Shared Function CombinarFechaHoraSafe(ByVal fObj As Object, ByVal hObj As Object) As DateTime
        Dim f As DateTime = Utilitarios.ObtenerFechaSegura(fObj, DateTime.Today).Date
        Dim h As TimeSpan
        If Utilitarios.TryParseHoraSegura(hObj, h) Then
            Return f.Add(h)
        End If
        Return f
    End Function
End Class
