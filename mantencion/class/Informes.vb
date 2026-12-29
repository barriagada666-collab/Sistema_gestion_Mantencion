Imports Microsoft.Data.SqlClient
Public Class Informes
    Public Shared Function ConvertirTablaARegistrosGantt(ByVal dt As DataTable) As List(Of FrmCartaGantt.RegistroCicloGantt)
        Dim lista As New List(Of FrmCartaGantt.RegistroCicloGantt)()
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Return lista

        For Each r As DataRow In dt.Rows
            Dim reg As New FrmCartaGantt.RegistroCicloGantt()
            reg.IdMant = Utilitarios.SafeInt(r("id_mant"), 0)
            reg.IdCiclo = Utilitarios.SafeInt(r("id_ciclo"), 0)
            reg.IdNodo = Utilitarios.SafeInt(r("id_nodo"), 0)
            reg.Seccion = Convert.ToString(r("seccion")).Trim()
            reg.ItemMaquina = Convert.ToString(r("item_maquina")).Trim()
            reg.TipoMp = Convert.ToString(r("tipo_mp")).Trim()
            reg.Estado = Convert.ToString(r("estado_ciclo")).Trim()
            reg.Observacion = Convert.ToString(r("obs_ciclo")).Trim()
            reg.Duracion = Utilitarios.SafeDouble(r("duracion"), 0.0)

            Dim fIni As DateTime = Utilitarios.ObtenerFechaSegura(r("fecha_inicio")).Date
            Dim hIniSpan As TimeSpan
            If Utilitarios.TryParseHoraSegura(r("hora_inicio"), hIniSpan) Then
                fIni = fIni.Add(hIniSpan)
            End If
            Dim fFin As DateTime = Utilitarios.ObtenerFechaSegura(r("fecha_termino"), fIni).Date
            Dim hFinSpan As TimeSpan
            If Utilitarios.TryParseHoraSegura(r("hora_termino"), hFinSpan) Then
                fFin = fFin.Add(hFinSpan)
            End If
            reg.FechaInicio = fIni
            reg.FechaTermino = If(fFin < fIni.Date, fIni, fFin)
            lista.Add(reg)
        Next
        Return lista
    End Function

    Private Shared Function ObtenerCeldaDato(ByVal rowG As DataGridViewRow, ByVal indiceDato As Integer) As Object
        If rowG Is Nothing OrElse rowG.DataGridView Is Nothing OrElse indiceDato < 0 Then Return Nothing
        Dim posDato As Integer = 0
        For Each col As DataGridViewColumn In rowG.DataGridView.Columns
            If String.Equals(col.Name, "colSelGantt", StringComparison.OrdinalIgnoreCase) Then Continue For
            If posDato = indiceDato Then Return rowG.Cells(col.Index).Value
            posDato += 1
        Next
        Return Nothing
    End Function

    Public Sub CrgInfGanttCiclosMaq()
        With FrmInfMantPrev
            If .grillaDetalleCicloMp.RowCount = 0 Then Return

            Dim idMantSel As Integer = If(.grillaInfMant.CurrentRow IsNot Nothing, Utilitarios.SafeInt(.grillaInfMant.CurrentRow.Cells(0).Value, 0), 0)
            Dim tipoSel As String = If(.grillaInfMant.CurrentRow IsNot Nothing AndAlso .grillaInfMant.Columns.Count > 5, Convert.ToString(.grillaInfMant.CurrentRow.Cells(5).Value).Trim(), String.Empty)
            Dim idNodoSel As Integer = Math.Max(1, Utilitarios.SafeInt(.id_nodo_select, 1))
            Dim seccionSel As String = If(.Arbol2.SelectedNode IsNot Nothing AndAlso .Arbol2.SelectedNode.Parent IsNot Nothing, .Arbol2.SelectedNode.Parent.Text, String.Empty)

            Dim soloSel As Boolean = (.chkSoloCicloGantt IsNot Nothing AndAlso .chkSoloCicloGantt.Checked)
            Dim filasOrigen As List(Of DataGridViewRow) = Utilitarios.ObtenerFilasMarcadasOSeleccionadas(.grillaDetalleCicloMp, soloSel)

            Dim lista As New List(Of FrmCartaGantt.RegistroCicloGantt)(filasOrigen.Count)
            For Each rowG As DataGridViewRow In filasOrigen
                Dim reg As New FrmCartaGantt.RegistroCicloGantt()
                reg.IdMant = idMantSel
                reg.IdCiclo = Utilitarios.SafeInt(ObtenerCeldaDato(rowG, 0), 0)
                reg.IdNodo = idNodoSel
                reg.Seccion = seccionSel
                reg.ItemMaquina = .nombre_nodo_select
                reg.TipoMp = tipoSel
                reg.FechaInicio = Utilitarios.ObtenerFechaSegura(ObtenerCeldaDato(rowG, 1))
                reg.FechaTermino = Utilitarios.ObtenerFechaSegura(ObtenerCeldaDato(rowG, 2), reg.FechaInicio)
                reg.Duracion = Utilitarios.SafeDouble(ObtenerCeldaDato(rowG, 3), 0.0)
                reg.Observacion = Convert.ToString(ObtenerCeldaDato(rowG, 4)).Trim()
                reg.Estado = Convert.ToString(ObtenerCeldaDato(rowG, 5)).Trim()
                lista.Add(reg)
            Next
            FrmCartaGantt.EstablecerDatosGantt(lista, idNodoSel)
        End With
    End Sub

    Public Sub CrgInfGanttCiclosVariasMaq()
        With FrmInfMantPrevCiclosMaq
            Dim idPadre As Integer = Math.Max(1, Utilitarios.SafeInt(.id_nodo_mp_select, 1))
            Dim soloSel As Boolean = (.chkSoloCicloGantt IsNot Nothing AndAlso .chkSoloCicloGantt.Checked)

            Dim filasSel As List(Of DataGridViewRow) = Utilitarios.ObtenerFilasMarcadas(.grillaCiclosMaquinas)
            If filasSel.Count = 0 AndAlso soloSel AndAlso .grillaCiclosMaquinas.RowCount > 0 Then
                filasSel = Utilitarios.ObtenerFilasMarcadasOSeleccionadas(.grillaCiclosMaquinas, True)
            End If

            Dim filtrarSeleccion As Boolean = (filasSel.Count > 0)
            Dim filtrosSel As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each rowG As DataGridViewRow In filasSel
                Dim idCicSel As Integer = Utilitarios.SafeInt(ObtenerCeldaDato(rowG, 0), 0)
                Dim idMpSel As Integer = Utilitarios.SafeInt(ObtenerCeldaDato(rowG, 7), 0)
                Dim maqSel As String = Convert.ToString(ObtenerCeldaDato(rowG, 2)).Trim()
                filtrosSel.Add(String.Format("{0}|{1}|{2}", idMpSel, idCicSel, maqSel))
            Next

            Dim mpSvc As New MantPreventiva()
            Dim dt As DataTable = mpSvc.CrgDatosGanttDetallado(idPadre, .fecha_ini_inf_mp.Value, .fecha_fin_inf_mp.Value, .cmbTipoMpGantt.Text)

            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim listaDet As List(Of FrmCartaGantt.RegistroCicloGantt) = ConvertirTablaARegistrosGantt(dt)
                If filtrarSeleccion AndAlso filtrosSel.Count > 0 Then
                    Dim listaFiltrada As New List(Of FrmCartaGantt.RegistroCicloGantt)()
                    For Each reg In listaDet
                        Dim keyExact As String = String.Format("{0}|{1}|{2}", reg.IdMant, reg.IdCiclo, reg.ItemMaquina)
                        Dim keySinMp As String = String.Format("0|{0}|{1}", reg.IdCiclo, reg.ItemMaquina)
                        If filtrosSel.Contains(keyExact) OrElse filtrosSel.Contains(keySinMp) Then
                            listaFiltrada.Add(reg)
                        End If
                    Next
                    listaDet = listaFiltrada
                    If listaDet.Count = 0 Then
                        FrmCartaGantt.EstablecerDatosGantt(listaDet, idPadre)
                        Return
                    End If
                End If
                FrmCartaGantt.EstablecerDatosGantt(listaDet, idPadre)
                Return
            End If

            If .grillaCiclosMaquinas.RowCount = 0 Then Return
            Dim filasFallback As List(Of DataGridViewRow) = If(filtrarSeleccion, filasSel, Utilitarios.ObtenerFilasMarcadasOSeleccionadas(.grillaCiclosMaquinas, soloSel))
            Dim lista As New List(Of FrmCartaGantt.RegistroCicloGantt)(filasFallback.Count)
            For Each rowG As DataGridViewRow In filasFallback
                If rowG.IsNewRow Then Continue For
                Dim reg As New FrmCartaGantt.RegistroCicloGantt()
                reg.IdCiclo = Utilitarios.SafeInt(ObtenerCeldaDato(rowG, 0), 0)
                reg.Seccion = Convert.ToString(ObtenerCeldaDato(rowG, 1)).Trim()
                reg.ItemMaquina = Convert.ToString(ObtenerCeldaDato(rowG, 2)).Trim()
                reg.Observacion = Convert.ToString(ObtenerCeldaDato(rowG, 3)).Trim()
                reg.FechaInicio = Utilitarios.ObtenerFechaSegura(ObtenerCeldaDato(rowG, 4))
                reg.FechaTermino = Utilitarios.ObtenerFechaSegura(ObtenerCeldaDato(rowG, 5), reg.FechaInicio)
                reg.Duracion = Utilitarios.SafeDouble(ObtenerCeldaDato(rowG, 6), 0.0)
                reg.IdMant = Utilitarios.SafeInt(ObtenerCeldaDato(rowG, 7), 0)
                reg.Estado = Convert.ToString(ObtenerCeldaDato(rowG, 8)).Trim()
                Dim tipoFila As String = Convert.ToString(ObtenerCeldaDato(rowG, 9)).Trim()
                reg.TipoMp = If(Not String.IsNullOrEmpty(tipoFila), tipoFila, .cmbTipoMpGantt.Text)
                lista.Add(reg)
            Next
            FrmCartaGantt.EstablecerDatosGantt(lista, idPadre)
        End With
    End Sub

    Private Shared Sub ResolverCabeceraMpParaGantt(ByVal registros As List(Of FrmCartaGantt.RegistroCicloGantt),
                                                  ByVal grilla_info_mp As DataGridView,
                                                  ByVal itemTitulo As String,
                                                  ByRef idMantUnico As Integer,
                                                  ByRef esModoUnaMp As Boolean,
                                                  ByRef itemNombre As String,
                                                  ByRef idMpTexto As String,
                                                  ByRef frecuenciaTexto As String,
                                                  ByRef tiempoAvisoTexto As String,
                                                  ByRef fechaCreacionTexto As String,
                                                  ByRef tipoTexto As String,
                                                  ByRef estadoTexto As String)
        Dim mpsDistintos As New HashSet(Of Integer)()
        Dim maquinasDistintas As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each r In registros
            If r.IdMant > 0 Then mpsDistintos.Add(r.IdMant)
            If Not String.IsNullOrWhiteSpace(r.ItemMaquina) Then maquinasDistintas.Add(r.ItemMaquina.Trim())
        Next

        idMantUnico = If(mpsDistintos.Count = 1, mpsDistintos.First(), 0)
        esModoUnaMp = (idMantUnico > 0 AndAlso maquinasDistintas.Count <= 1)

        If esModoUnaMp Then
            Dim filaGrilla As DataGridViewRow = Nothing
            If grilla_info_mp IsNot Nothing AndAlso grilla_info_mp.CurrentRow IsNot Nothing Then
                Dim idGrilla As Integer = Utilitarios.SafeInt(grilla_info_mp.CurrentRow.Cells(0).Value, 0)
                If idGrilla = idMantUnico Then filaGrilla = grilla_info_mp.CurrentRow
            End If

            If filaGrilla IsNot Nothing Then
                itemNombre = If(String.IsNullOrWhiteSpace(itemTitulo), If(maquinasDistintas.Count > 0, maquinasDistintas.First(), "Máquina"), itemTitulo)
                idMpTexto = Convert.ToString(filaGrilla.Cells(0).Value).Trim()
                frecuenciaTexto = Convert.ToString(filaGrilla.Cells(1).Value).Trim() & " Hrs"
                tiempoAvisoTexto = Convert.ToString(filaGrilla.Cells(2).Value).Trim() & " Hrs"
                estadoTexto = Convert.ToString(filaGrilla.Cells(3).Value).Trim()
                fechaCreacionTexto = Utilitarios.ObtenerFechaSegura(filaGrilla.Cells(4).Value).ToString("dd-MM-yyyy")
                tipoTexto = Convert.ToString(filaGrilla.Cells(5).Value).Trim()
            Else
                Dim mpSvc As New MantPreventiva()
                Dim dr As DataRow = mpSvc.ObtenerCabeceraMp(idMantUnico)
                If dr IsNot Nothing Then
                    itemNombre = Convert.ToString(dr("desc_nodo")).Trim()
                    If String.IsNullOrWhiteSpace(itemNombre) Then itemNombre = itemTitulo
                    idMpTexto = Convert.ToString(dr("idmant")).Trim()
                    frecuenciaTexto = Convert.ToString(dr("frecuencia")).Trim() & " Hrs"
                    tiempoAvisoTexto = Convert.ToString(dr("tiempo_aviso")).Trim() & " Hrs"
                    estadoTexto = Convert.ToString(dr("estado")).Trim()
                    fechaCreacionTexto = Utilitarios.ObtenerFechaSegura(dr("fecha_creacion")).ToString("dd-MM-yyyy")
                    tipoTexto = Convert.ToString(dr("tipo_mantencion")).Trim()
                Else
                    itemNombre = If(String.IsNullOrWhiteSpace(itemTitulo), If(maquinasDistintas.Count > 0, maquinasDistintas.First(), "-"), itemTitulo)
                    idMpTexto = idMantUnico.ToString()
                    frecuenciaTexto = "-"
                    tiempoAvisoTexto = "-"
                    estadoTexto = "-"
                    fechaCreacionTexto = "-"
                    tipoTexto = If(String.IsNullOrWhiteSpace(registros(0).TipoMp), "-", registros(0).TipoMp)
                End If
            End If
        Else
            Dim hrsTot As Double = 0
            For Each r In registros
                hrsTot += r.Duracion
            Next
            itemNombre = If(String.IsNullOrWhiteSpace(itemTitulo), "Varios Equipos", itemTitulo)
            idMpTexto = If(mpsDistintos.Count > 0, String.Format("Varios ({0} MPs)", mpsDistintos.Count), "General")
            frecuenciaTexto = String.Format("{0} ciclos", registros.Count)
            tiempoAvisoTexto = String.Format("{0:N1} Hrs", hrsTot)
            estadoTexto = If(maquinasDistintas.Count = 1, "1 equipo", String.Format("{0} equipos", maquinasDistintas.Count))
            fechaCreacionTexto = DateTime.Today.ToString("dd-MM-yyyy")
            tipoTexto = "Consolidado"
        End If
    End Sub

    Private Shared Function ConstruirTablaGanttPlana(ByVal registros As List(Of FrmCartaGantt.RegistroCicloGantt)) As DataTable
        Dim dt As New DataTable("InformeGantt")
        dt.Columns.Add("N° MP", GetType(String))
        dt.Columns.Add("ID Ciclo", GetType(Integer))
        dt.Columns.Add("Sección", GetType(String))
        dt.Columns.Add("Item / Máquina", GetType(String))
        dt.Columns.Add("Estado", GetType(String))
        dt.Columns.Add("Observación Ciclo", GetType(String))
        dt.Columns.Add("Fecha Inicio", GetType(DateTime))
        dt.Columns.Add("Fecha Término", GetType(DateTime))
        dt.Columns.Add("Duración (Hrs)", GetType(Double))
        dt.Columns.Add("Tipo", GetType(String))

        For Each reg In registros
            dt.Rows.Add(
                If(reg.IdMant > 0, reg.IdMant.ToString(), "-"),
                reg.IdCiclo,
                reg.Seccion,
                reg.ItemMaquina,
                reg.Estado,
                reg.Observacion,
                reg.FechaInicio,
                reg.FechaTermino,
                Math.Round(reg.Duracion, 2),
                reg.TipoMp)
        Next
        Return dt
    End Function

    Public Sub ExportarCartaGanttExcel(ByVal registros As List(Of FrmCartaGantt.RegistroCicloGantt),
                                        ByVal grilla_info_mp As DataGridView,
                                        ByVal itemTitulo As String,
                                        ByVal fechaDesdeTexto As String,
                                        ByVal fechaHastaTexto As String,
                                        Optional ByVal forzarModoVariasMaq As Boolean = False,
                                        Optional ByVal silencioso As Boolean = False,
                                        Optional ByVal rutaSalidaSilenciosa As String = "")
        ExportarInfGanttInterno(registros, grilla_info_mp, itemTitulo, fechaDesdeTexto, fechaHastaTexto, False, rutaSalidaSilenciosa, forzarModoVariasMaq, silencioso)
    End Sub

    Public Sub ExportarCartaGanttPdf(ByVal registros As List(Of FrmCartaGantt.RegistroCicloGantt),
                                      ByVal grilla_info_mp As DataGridView,
                                      ByVal itemTitulo As String,
                                      ByVal fechaDesdeTexto As String,
                                      ByVal fechaHastaTexto As String,
                                      ByVal rutaPdf As String,
                                      Optional ByVal forzarModoVariasMaq As Boolean = False,
                                      Optional ByVal silencioso As Boolean = False)
        If String.IsNullOrWhiteSpace(rutaPdf) Then Exit Sub
        ExportarInfGanttInterno(registros, grilla_info_mp, itemTitulo, fechaDesdeTexto, fechaHastaTexto, True, rutaPdf, forzarModoVariasMaq, silencioso)
    End Sub

    Private Sub ExportarInfGanttInterno(ByVal registros As List(Of FrmCartaGantt.RegistroCicloGantt),
                                         ByVal grilla_info_mp As DataGridView,
                                         ByVal itemTitulo As String,
                                         ByVal fechaDesdeTexto As String,
                                         ByVal fechaHastaTexto As String,
                                         ByVal esPdf As Boolean,
                                         ByVal rutaSalida As String,
                                         ByVal forzarModoVariasMaq As Boolean,
                                         ByVal silencioso As Boolean)
        If registros Is Nothing OrElse registros.Count = 0 Then
            If Not silencioso Then
                MsgBox("No hay ciclos visibles en la Carta Gantt para exportar.", MsgBoxStyle.Exclamation, "Validación")
            End If
            Exit Sub
        End If

        Dim idMantUnico As Integer = 0
        Dim esModoUnaMp As Boolean = False
        Dim itemNombre As String = String.Empty
        Dim idMpTexto As String = String.Empty
        Dim freqTexto As String = String.Empty
        Dim avisoTexto As String = String.Empty
        Dim fechaCreaTexto As String = String.Empty
        Dim tipoTexto As String = String.Empty
        Dim estadoTexto As String = String.Empty

        ResolverCabeceraMpParaGantt(registros, grilla_info_mp, itemTitulo, idMantUnico, esModoUnaMp, itemNombre, idMpTexto, freqTexto, avisoTexto, fechaCreaTexto, tipoTexto, estadoTexto)
        If forzarModoVariasMaq Then esModoUnaMp = False

        Dim fechaMin As DateTime = DateTime.MaxValue
        Dim fechaMax As DateTime = DateTime.MinValue
        Dim totalHoras As Double = 0.0
        For Each reg In registros
            Dim dIni As DateTime = reg.FechaInicio.Date
            Dim dFin As DateTime = If(reg.FechaTermino.Date < dIni, dIni, reg.FechaTermino.Date)
            If dIni < fechaMin Then fechaMin = dIni
            If dFin > fechaMax Then fechaMax = dFin
            totalHoras += Math.Max(0.0, reg.Duracion)
        Next
        If fechaMin = DateTime.MaxValue OrElse fechaMax = DateTime.MinValue OrElse fechaMin > fechaMax Then
            fechaMin = DateTime.Today
            fechaMax = DateTime.Today
        End If

        Dim totalDias As Integer = CInt((fechaMax - fechaMin).TotalDays) + 1
        Const maxDiasCalendario As Integer = 1100
        If totalDias > maxDiasCalendario Then
            fechaMin = fechaMax.AddDays(-(maxDiasCalendario - 1))
            totalDias = maxDiasCalendario
        End If

        Dim fDesdeFinal As String = If(String.IsNullOrWhiteSpace(fechaDesdeTexto), fechaMin.ToString("dd-MM-yyyy"), fechaDesdeTexto)
        Dim fHastaFinal As String = If(String.IsNullOrWhiteSpace(fechaHastaTexto), fechaMax.ToString("dd-MM-yyyy"), fechaHastaTexto)

        Try
            Using dtPlana As DataTable = ConstruirTablaGanttPlana(registros)
                If esPdf Then
                    Using dtCab As New DataTable("ResumenGantt")
                        dtCab.Columns.Add("Concepto")
                        dtCab.Columns.Add("Valor")
                        dtCab.Rows.Add("Máquina / Ámbito", itemNombre)
                        dtCab.Rows.Add("ID Mantención", idMpTexto)
                        dtCab.Rows.Add("Frecuencia / Ciclos", freqTexto)
                        dtCab.Rows.Add("Tiempo Aviso / Horas", avisoTexto)
                        dtCab.Rows.Add("Fecha Creación", fechaCreaTexto)
                        dtCab.Rows.Add("Período", fDesdeFinal & " al " & fHastaFinal)
                        dtCab.Rows.Add("Tipo / Estado", tipoTexto & " · " & estadoTexto)

                        Dim kpis As New List(Of KeyValuePair(Of String, String)) From {
                            New KeyValuePair(Of String, String)("Ciclos Gantt", registros.Count.ToString("N0")),
                            New KeyValuePair(Of String, String)("Horas Totales", totalHoras.ToString("N1") & " hrs"),
                            New KeyValuePair(Of String, String)("Días Horizontes", totalDias.ToString("N0")),
                            New KeyValuePair(Of String, String)("Ítem / Ámbito", itemNombre)
                        }
                        Dim tablas As New List(Of KeyValuePair(Of String, DataTable)) From {
                            New KeyValuePair(Of String, DataTable)("Resumen de Mantención Preventiva", dtCab),
                            New KeyValuePair(Of String, DataTable)("Detalle Cronológico Carta Gantt", dtPlana)
                        }
                        If ExportadorPdfCorporativo.ExportarTablasAPdfCorporativo(tablas, rutaSalida, "INFORME CARTA GANTT — MANTENCIÓN PREVENTIVA", "Ítem: " & itemNombre & "   |   Período: " & fDesdeFinal & " al " & fHastaFinal, True, kpis) Then
                            If Not silencioso AndAlso MessageBox.Show("Archivo PDF generado exitosamente en:" & Environment.NewLine & rutaSalida & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                                Utilitarios.AbrirDocumento(rutaSalida)
                            End If
                        ElseIf Not silencioso Then
                            MessageBox.Show("No fue posible generar el documento PDF de Carta Gantt.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End Using
                Else
                    Utilitarios.UltimaExportacionCancelada = False
                    Dim rutaFinal As String = If(Not String.IsNullOrWhiteSpace(rutaSalida), rutaSalida, Utilitarios.SolicitarRutaGuardadoExcel("Carta_Gantt_" & itemNombre))
                    If String.IsNullOrWhiteSpace(rutaFinal) Then
                        Utilitarios.UltimaExportacionCancelada = True
                        Exit Sub
                    End If
                    ExportadorXlsxCorporativo.ExportarCartaGanttXlsx(registros, dtPlana, rutaFinal, itemNombre, idMpTexto, freqTexto, avisoTexto, fechaCreaTexto, tipoTexto, estadoTexto, fDesdeFinal, fHastaFinal, fechaMin, totalDias, esModoUnaMp, silencioso)
                End If
            End Using
        Catch ex As Exception
            If silencioso Then
                RegistroErrores.RegistrarError(ex, If(esPdf, "Exportar Carta Gantt a PDF", "Exportar Carta Gantt a Excel"))
            Else
                RegistroErrores.MostrarYRegistrar(ex, If(esPdf, "Exportar Carta Gantt a PDF", "Exportar Carta Gantt a Excel"))
            End If
        End Try
    End Sub

    Private Shared Function ConstruirTablaAuditoriaFiltrada(ByVal grilla_auditoria As DataGridView, ByVal filasPersonalizadas As IList(Of DataGridViewRow)) As DataTable
        Dim dt As New DataTable("Auditoría Operaciones")
        If grilla_auditoria Is Nothing OrElse grilla_auditoria.ColumnCount = 0 Then Return dt

        Dim cols As New List(Of DataGridViewColumn)()
        For Each col As DataGridViewColumn In grilla_auditoria.Columns
            If col IsNot Nothing AndAlso col.Visible Then cols.Add(col)
        Next
        cols.Sort(Function(a, b) a.DisplayIndex.CompareTo(b.DisplayIndex))
        If cols.Count = 0 Then Return dt

        For Each col In cols
            Dim dc As New DataColumn("Col_" & col.Index.ToString(), GetType(Object))
            dc.Caption = col.HeaderText
            dt.Columns.Add(dc)
        Next

        Dim filasSrc As New List(Of DataGridViewRow)()
        If filasPersonalizadas IsNot Nothing AndAlso filasPersonalizadas.Count > 0 Then
            filasSrc.AddRange(filasPersonalizadas)
        Else
            For i As Integer = 0 To grilla_auditoria.RowCount - 1
                If Not grilla_auditoria.Rows(i).IsNewRow Then filasSrc.Add(grilla_auditoria.Rows(i))
            Next
        End If

        For Each r In filasSrc
            Dim dr As DataRow = dt.NewRow()
            For ci As Integer = 0 To cols.Count - 1
                dr(ci) = If(r.Cells(cols(ci).Index).Value, String.Empty)
            Next
            dt.Rows.Add(dr)
        Next
        Return dt
    End Function

    Public Sub expInfAuditoria(ByVal grilla_auditoria As DataGridView,
                               ByVal fecha_inicio As DateTime,
                               ByVal fecha_fin As DateTime,
                               Optional ByVal filasPersonalizadas As IList(Of DataGridViewRow) = Nothing,
                               Optional ByVal incluirEstadisticas As Boolean = True,
                               Optional ByVal dsEstadisticas As DataSet = Nothing,
                               Optional ByVal rutaSalidaSilenciosa As String = "")
        Dim esSilencioso As Boolean = Not String.IsNullOrWhiteSpace(rutaSalidaSilenciosa)
        Utilitarios.UltimaExportacionCancelada = False
        Dim rutaFinal As String = If(esSilencioso, rutaSalidaSilenciosa, Utilitarios.SolicitarRutaGuardadoExcel("Auditoria_Operaciones"))
        If String.IsNullOrWhiteSpace(rutaFinal) Then
            Utilitarios.UltimaExportacionCancelada = True
            Exit Sub
        End If

        Try
            Using dtAud As DataTable = ConstruirTablaAuditoriaFiltrada(grilla_auditoria, filasPersonalizadas)
                Dim hojas As New List(Of KeyValuePair(Of String, DataTable))()
                If dtAud.Columns.Count > 0 AndAlso dtAud.Rows.Count > 0 Then
                    hojas.Add(New KeyValuePair(Of String, DataTable)("Auditoría Operaciones", dtAud))
                End If
                If incluirEstadisticas AndAlso dsEstadisticas IsNot Nothing Then
                    For Each dt As DataTable In dsEstadisticas.Tables
                        If dt IsNot Nothing AndAlso dt.Columns.Count > 0 AndAlso dt.Rows.Count > 0 Then
                            hojas.Add(New KeyValuePair(Of String, DataTable)(dt.TableName, dt))
                        End If
                    Next
                End If
                If hojas.Count = 0 Then
                    If Not esSilencioso Then
                        MsgBox("No hay registros visibles de auditoría para exportar.", MsgBoxStyle.Exclamation, "Auditoría")
                    End If
                    Exit Sub
                End If
                Dim subtitulo As String = String.Format("Período: {0} al {1}   |   Registros: {2:N0}",
                                                        fecha_inicio.ToString("dd-MM-yyyy"),
                                                        fecha_fin.ToString("dd-MM-yyyy"),
                                                        dtAud.Rows.Count)
                ExportadorXlsxCorporativo.ExportarTablasAXlsx(hojas, rutaFinal, "INFORME CONTROL DE EVENTOS Y AUDITORÍA", subtitulo, esSilencioso, True)
            End Using
        Catch ex As Exception
            If esSilencioso Then
                RegistroErrores.RegistrarError(ex, "Exportar Auditoría a Excel (.xlsx)")
            Else
                RegistroErrores.MostrarYRegistrar(ex, "Exportar Auditoría a Excel (.xlsx)")
            End If
        End Try
    End Sub

    Public Sub expInfAuditoriaPDF(ByVal grilla_auditoria As DataGridView,
                                  ByVal fecha_inicio As DateTime,
                                  ByVal fecha_fin As DateTime,
                                  ByVal rutaPdf As String,
                                  Optional ByVal filasPersonalizadas As IList(Of DataGridViewRow) = Nothing,
                                  Optional ByVal incluirEstadisticas As Boolean = True,
                                  Optional ByVal dsEstadisticas As DataSet = Nothing,
                                  Optional ByVal silencioso As Boolean = False)
        If String.IsNullOrWhiteSpace(rutaPdf) Then Exit Sub
        Try
            Using dtAud As DataTable = ConstruirTablaAuditoriaFiltrada(grilla_auditoria, filasPersonalizadas)
                Dim tablas As New List(Of KeyValuePair(Of String, DataTable))()
                If dtAud.Columns.Count > 0 AndAlso dtAud.Rows.Count > 0 Then
                    tablas.Add(New KeyValuePair(Of String, DataTable)("Detalle Cronológico de Eventos Auditados", dtAud))
                End If
                If incluirEstadisticas AndAlso dsEstadisticas IsNot Nothing Then
                    For Each dt As DataTable In dsEstadisticas.Tables
                        If dt IsNot Nothing AndAlso dt.Columns.Count > 0 AndAlso dt.Rows.Count > 0 Then
                            tablas.Add(New KeyValuePair(Of String, DataTable)(dt.TableName, dt))
                        End If
                    Next
                End If
                If tablas.Count = 0 Then Exit Sub

                Dim kpis As New List(Of KeyValuePair(Of String, String)) From {
                    New KeyValuePair(Of String, String)("Eventos Exportados", dtAud.Rows.Count.ToString("N0")),
                    New KeyValuePair(Of String, String)("Desde", fecha_inicio.ToString("dd-MM-yyyy")),
                    New KeyValuePair(Of String, String)("Hasta", fecha_fin.ToString("dd-MM-yyyy")),
                    New KeyValuePair(Of String, String)("Bloques Estadísticos", If(incluirEstadisticas AndAlso dsEstadisticas IsNot Nothing, dsEstadisticas.Tables.Count.ToString(), "0"))
                }
                Dim subtitulo As String = String.Format("Período: {0} al {1}   |   Registros: {2:N0}",
                                                        fecha_inicio.ToString("dd-MM-yyyy"),
                                                        fecha_fin.ToString("dd-MM-yyyy"),
                                                        dtAud.Rows.Count)
                If ExportadorPdfCorporativo.ExportarTablasAPdfCorporativo(tablas, rutaPdf, "INFORME CONTROL DE EVENTOS Y AUDITORÍA", subtitulo, True, kpis) Then
                    If Not silencioso AndAlso MessageBox.Show("Archivo PDF generado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Utilitarios.AbrirDocumento(rutaPdf)
                    End If
                ElseIf Not silencioso Then
                    MsgBox("No fue posible generar el archivo PDF de Auditoría.", MsgBoxStyle.Critical, "Exportar PDF")
                End If
            End Using
        Catch ex As Exception
            If silencioso Then
                RegistroErrores.RegistrarError(ex, "Exportar Auditoría a PDF")
            Else
                RegistroErrores.MostrarYRegistrar(ex, "Exportar Auditoría a PDF")
            End If
        End Try
    End Sub

    Public Sub expSoloEstadisticasAuditoria(ByVal dsEstadisticas As DataSet, ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, Optional ByVal totalOps As Integer = 0, Optional ByVal rutaSalidaSilenciosa As String = "")
        If dsEstadisticas Is Nothing OrElse dsEstadisticas.Tables.Count = 0 Then
            If String.IsNullOrWhiteSpace(rutaSalidaSilenciosa) Then
                MsgBox("No hay datos estadísticos para exportar.", MsgBoxStyle.Information, "Estadísticas")
            End If
            Exit Sub
        End If

        Dim esSilencioso As Boolean = Not String.IsNullOrWhiteSpace(rutaSalidaSilenciosa)
        Utilitarios.UltimaExportacionCancelada = False
        Dim rutaFinal As String = If(esSilencioso, rutaSalidaSilenciosa, Utilitarios.SolicitarRutaGuardadoExcel("Estadisticas_Auditoria"))
        If String.IsNullOrWhiteSpace(rutaFinal) Then
            Utilitarios.UltimaExportacionCancelada = True
            Exit Sub
        End If

        Dim bloques As New List(Of KeyValuePair(Of String, DataTable))()
        For Each dt As DataTable In dsEstadisticas.Tables
            If dt IsNot Nothing AndAlso dt.Columns.Count > 0 AndAlso dt.Rows.Count > 0 Then
                bloques.Add(New KeyValuePair(Of String, DataTable)(dt.TableName, dt))
            End If
        Next
        If bloques.Count = 0 Then Exit Sub

        Dim subtitulo As String = String.Format("Período: {0} al {1}   |   Operaciones Analizadas: {2:N0}",
                                                fecha_inicio.ToString("dd-MM-yyyy"),
                                                fecha_fin.ToString("dd-MM-yyyy"),
                                                totalOps)
        ExportadorXlsxCorporativo.ExportarBloquesEstadisticosAXlsx("Métricas y Distribución", bloques, Nothing, rutaFinal, "ESTADÍSTICAS DE AUDITORÍA DE OPERACIONES", subtitulo, esSilencioso)
    End Sub

    Private Shared Function ExtraerTablaDesdeGrillaResumen(ByVal g As DataGridView, ByVal nombreTabla As String, Optional ByVal headersDefecto As String() = Nothing) As DataTable
        Dim dt As New DataTable(nombreTabla)
        If g Is Nothing OrElse g.ColumnCount = 0 Then Return dt
        For c As Integer = 0 To g.ColumnCount - 1
            Dim cap As String = If(g.Columns(c).HeaderText, String.Empty).Trim()
            If String.IsNullOrWhiteSpace(cap) AndAlso headersDefecto IsNot Nothing AndAlso c < headersDefecto.Length Then
                cap = headersDefecto(c)
            End If
            If String.IsNullOrWhiteSpace(cap) Then cap = "Col" & (c + 1).ToString()
            Dim dc As New DataColumn("C_" & c.ToString(), GetType(Object))
            dc.Caption = cap
            dt.Columns.Add(dc)
        Next
        For r As Integer = 0 To g.RowCount - 1
            If g.Rows(r).IsNewRow Then Continue For
            Dim dr As DataRow = dt.NewRow()
            For c As Integer = 0 To g.ColumnCount - 1
                dr(c) = If(g.Rows(r).Cells(c).Value, String.Empty)
            Next
            dt.Rows.Add(dr)
        Next
        Return dt
    End Function

    Public Sub expInfEstadistica(ByVal fecha_inicio As DateTime, ByVal fecha_fin As DateTime, Optional ByVal rutaSalidaSilenciosa As String = "")
        Dim esSilencioso As Boolean = Not String.IsNullOrWhiteSpace(rutaSalidaSilenciosa)
        Utilitarios.UltimaExportacionCancelada = False
        Dim rutaFinal As String = If(esSilencioso, rutaSalidaSilenciosa, Utilitarios.SolicitarRutaGuardadoExcel("Informe_Estadistico_OT"))
        If String.IsNullOrWhiteSpace(rutaFinal) Then
            Utilitarios.UltimaExportacionCancelada = True
            Exit Sub
        End If

        Dim bloquesMain As New List(Of KeyValuePair(Of String, DataTable))()
        Dim hojasExtra As New List(Of ExportadorXlsxCorporativo.HojaXlsxSpec)()
        Dim tablasTmp As New List(Of DataTable)()

        Try
            With FrmResumenes
                If .grillaTotalesPeriodo.RowCount > 0 Then
                    Dim dtEst = ExtraerTablaDesdeGrillaResumen(.grillaTotalesPeriodo, "Totales Estado", New String() {"Estado", "Cantidad OTs"})
                    tablasTmp.Add(dtEst) : bloquesMain.Add(New KeyValuePair(Of String, DataTable)("Totales del Período por Estado", dtEst))
                End If
                If .grillaOtRecibidaPor.RowCount > 0 Then
                    Dim dtRec = ExtraerTablaDesdeGrillaResumen(.grillaOtRecibidaPor, "Recibidas Por", New String() {"Recibido Por", "Cantidad OTs"})
                    tablasTmp.Add(dtRec) : bloquesMain.Add(New KeyValuePair(Of String, DataTable)("OTs Recibidas por Personal", dtRec))
                End If
                If .grillaOtCerradaPorTec.RowCount > 0 Then
                    Dim dtCer = ExtraerTablaDesdeGrillaResumen(.grillaOtCerradaPorTec, "Cerradas Tecnico", New String() {"Técnico / Personal", "OTs Cerradas"})
                    tablasTmp.Add(dtCer) : bloquesMain.Add(New KeyValuePair(Of String, DataTable)("OTs Cerradas por Técnico", dtCer))
                End If
                If .grillaOtPorTipoFalla.RowCount > 0 Then
                    Dim dtFal = ExtraerTablaDesdeGrillaResumen(.grillaOtPorTipoFalla, "Por Tipo Falla", New String() {"Tipo de Trabajo / Falla", "Cantidad OTs"})
                    tablasTmp.Add(dtFal) : bloquesMain.Add(New KeyValuePair(Of String, DataTable)("OTs por Tipo de Trabajo / Falla", dtFal))
                End If
                If .grillaOtPorTurno.RowCount > 0 Then
                    Dim dtTur = ExtraerTablaDesdeGrillaResumen(.grillaOtPorTurno, "Por Turno", New String() {"Turno", "Cantidad OTs"})
                    tablasTmp.Add(dtTur) : bloquesMain.Add(New KeyValuePair(Of String, DataTable)("OTs por Turno", dtTur))
                End If
                If .grillaOtPorDia.RowCount > 0 Then
                    Dim dtDia = ExtraerTablaDesdeGrillaResumen(.grillaOtPorDia, "Por Dia", New String() {"Fecha", "Cantidad OTs"})
                    tablasTmp.Add(dtDia) : bloquesMain.Add(New KeyValuePair(Of String, DataTable)("OTs por Día", dtDia))
                End If
                If .grillaOtPorMes.RowCount > 0 Then
                    Dim dtMes = ExtraerTablaDesdeGrillaResumen(.grillaOtPorMes, "Por Mes", New String() {"Mes", "Cantidad OTs"})
                    tablasTmp.Add(dtMes) : bloquesMain.Add(New KeyValuePair(Of String, DataTable)("OTs por Mes", dtMes))
                End If

                If .grillaTopMaquinas.RowCount > 0 AndAlso .UltimoResultadoDashboard Is Nothing Then
                    Dim headersMaq As String() = If(.grillaTopMaquinas.ColumnCount >= 8,
                        New String() {"Ranking", "Máquina / Equipo", "Total OTs", "% Participación", "OTs Cerradas", "OTs Abiertas", "Hrs Detención", "% Resueltas"},
                        New String() {"Ranking", "Máquina / Equipo", "Total OTs", "% Participación", "OTs Cerradas", "OTs Abiertas", "% Resueltas"})
                    Dim dtMaq = ExtraerTablaDesdeGrillaResumen(.grillaTopMaquinas, "Top Maquinas", headersMaq)
                    tablasTmp.Add(dtMaq)
                    hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Top Máquinas", .Tabla = dtMaq, .IncluirFilaTotales = True})
                End If
                If .grillaTopComponentes.RowCount > 0 AndAlso .UltimoResultadoDashboard Is Nothing Then
                    Dim dtComp = ExtraerTablaDesdeGrillaResumen(.grillaTopComponentes, "Top Componentes", New String() {"Ranking", "Componente / Parte", "Máquina Asociada", "Total OTs", "% Participación", "OTs Cerradas", "OTs Abiertas"})
                    tablasTmp.Add(dtComp)
                    hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Top Componentes", .Tabla = dtComp, .IncluirFilaTotales = True})
                End If

                If .UltimoResultadoDashboard IsNot Nothing Then
                    For Each dtTmp In tablasTmp
                        dtTmp.Dispose()
                    Next
                    tablasTmp.Clear()
                    bloquesMain.Clear()
                    hojasExtra.Clear()
                    ExportarDashboardAXlsx(.UltimoResultadoDashboard, rutaFinal, esSilencioso)
                    Exit Sub
                End If
            End With

            If bloquesMain.Count = 0 AndAlso hojasExtra.Count = 0 Then
                If Not esSilencioso Then
                    MsgBox("Debe realizar una búsqueda estadística antes de exportar.", MsgBoxStyle.Exclamation, "Validación")
                End If
                Exit Sub
            End If

            Dim subtitulo As String = "Período: " & fecha_inicio.ToString("dd-MM-yyyy") & " al " & fecha_fin.ToString("dd-MM-yyyy")
            ExportadorXlsxCorporativo.ExportarBloquesEstadisticosAXlsx("Resumen Estadístico", bloquesMain, hojasExtra, rutaFinal, "INFORME ESTADÍSTICO DE ÓRDENES DE TRABAJO", subtitulo, esSilencioso)
        Catch ex As Exception
            If esSilencioso Then
                RegistroErrores.RegistrarError(ex, "Exportar Informe Estadístico (.xlsx)")
            Else
                RegistroErrores.MostrarYRegistrar(ex, "Exportar Informe Estadístico (.xlsx)")
            End If
        Finally
            For Each dt In tablasTmp
                dt.Dispose()
            Next
        End Try
    End Sub

    Public Function ConstruirListaKpisResumen(ByVal res As EstadisticasService.DashboardResultado) As List(Of KeyValuePair(Of String, String))
        Dim lista As New List(Of KeyValuePair(Of String, String))()
        If res Is Nothing OrElse res.Kpis Is Nothing Then Return lista
        Dim k = res.Kpis
        lista.Add(New KeyValuePair(Of String, String)("Total OTs", k.TotalOts.ToString("N0")))
        lista.Add(New KeyValuePair(Of String, String)("Cumplimiento OT", k.PorcentajeCumplimientoOt.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) & " %"))
        lista.Add(New KeyValuePair(Of String, String)("OT Atrasadas (>7d)", String.Format("{0:N0} ({1:0.0}%)", k.OtsAtrasadas, k.PorcentajeAtrasadas)))
        lista.Add(New KeyValuePair(Of String, String)("Mant. Preventiva", String.Format("{0:0.0}% ({1}/{2})", k.PorcentajeCumplimientoMp, k.MpCumplidas, k.MpProgramadas)))
        lista.Add(New KeyValuePair(Of String, String)("Detenciones Netas", String.Format("{0:0.0} hrs ({1} ev.)", k.HorasDetencionNetas, k.EventosDetencion)))
        lista.Add(New KeyValuePair(Of String, String)("Máquinas Interv.", k.MaquinasIntervenidas.ToString("N0")))
        lista.Add(New KeyValuePair(Of String, String)("Secciones Activas", k.SeccionesConActividad.ToString("N0")))
        lista.Add(New KeyValuePair(Of String, String)("Técnicos / Hrs", String.Format("{0} ({1:0.0}h)", k.TecnicosParticipantes, k.HorasTrabajoRegistradas)))
        Return lista
    End Function

    Private Function ConstruirTablaKpisDashboard(ByVal res As EstadisticasService.DashboardResultado) As DataTable
        Dim dt As New DataTable("KPIsEjecutivos")
        dt.Columns.Add("KPI", GetType(String))
        dt.Columns.Add("Indicador", GetType(String))
        dt.Columns.Add("Valor", GetType(String))
        dt.Columns.Add("Detalle", GetType(String))
        dt.Columns.Add("Período Anterior / Variación", GetType(String))

        Dim k = res.Kpis
        Dim ka = res.KpisAnterior

        dt.Rows.Add("KPI 1", "Órdenes de Trabajo", k.TotalOts.ToString("N0"),
                    String.Format("Pend: {0} | En Ejecución: {1} | Terminadas: {2} | Anuladas: {3}", k.Pendientes, k.EnEjecucion, k.Terminadas, k.Anuladas),
                    If(ka IsNot Nothing, String.Format("Ant: {0} (Var: {1:+#;-#;0})", ka.TotalOts, k.TotalOts - ka.TotalOts), "Sin comparación"))
        dt.Rows.Add("KPI 2", "Cumplimiento de OT", k.PorcentajeCumplimientoOt.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) & " %",
                    String.Format("Terminadas: {0} sobre base activa: {1}", k.Terminadas, Math.Max(0, k.TotalOts - k.Anuladas)),
                    If(ka IsNot Nothing, String.Format("Ant: {0:0.0}% ({1:+0.0;-0.0;0.0} pp)", ka.PorcentajeCumplimientoOt, k.PorcentajeCumplimientoOt - ka.PorcentajeCumplimientoOt), "Sin comparación"))
        dt.Rows.Add("KPI 3", "OT Atrasadas (>7 días)", String.Format("{0} ({1:0.0}%)", k.OtsAtrasadas, k.PorcentajeAtrasadas),
                    String.Format("Antigüedad promedio: {0:0.0} d | Máxima: {1} d", k.AntiguedadPromedioDias, k.AntiguedadMaximaDias),
                    If(ka IsNot Nothing, String.Format("Ant: {0} (Var: {1:+#;-#;0})", ka.OtsAtrasadas, k.OtsAtrasadas - ka.OtsAtrasadas), "Sin comparación"))
        dt.Rows.Add("KPI 4", "Mantención Preventiva", k.PorcentajeCumplimientoMp.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) & " %",
                    String.Format("Prog: {0} | Cumpl: {1} | Pend: {2} | Venc: {3}", k.MpProgramadas, k.MpCumplidas, k.MpPendientes, k.MpVencidas),
                    If(ka IsNot Nothing, String.Format("Ant: {0:0.0}% ({1:+0.0;-0.0;0.0} pp)", ka.PorcentajeCumplimientoMp, k.PorcentajeCumplimientoMp - ka.PorcentajeCumplimientoMp), "Sin comparación"))
        dt.Rows.Add("KPI 5", "Detenciones Netas (Sin Solape)", k.HorasDetencionNetas.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) & " hrs",
                    String.Format("Eventos: {0} | Promedio: {1:0.0} hrs | Máquinas críticas: {2}", k.EventosDetencion, k.PromedioDuracionDetencion, k.MaquinasCriticasDetencion),
                    If(ka IsNot Nothing, String.Format("Ant: {0:0.0} hrs", ka.HorasDetencionNetas), "Sin comparación"))
        dt.Rows.Add("KPI 6", "Rendimiento de Máquinas", k.MaquinasIntervenidas.ToString("N0") & " máquinas",
                    String.Format("Top: {0} ({1} OTs) | Correctivas con falla: {2}", k.TopMaquinaNombre, k.TopMaquinaOts, k.OtCorrectivasConFalla),
                    If(ka IsNot Nothing, String.Format("Ant: {0} máq.", ka.MaquinasIntervenidas), "Sin comparación"))
        dt.Rows.Add("KPI 7", "Distribución por Sección", k.SeccionesConActividad.ToString("N0") & " secciones",
                    String.Format("Top componente: {0} ({1} OTs)", k.TopComponenteNombre, k.TopComponenteOts),
                    "-")
        dt.Rows.Add("KPI 8", "Carga de Trabajo Técnicos", k.TecnicosParticipantes.ToString("N0") & " técnicos",
                    String.Format("Top técnico: {0} ({1} OTs) | Horas reg: {2:0.0}", k.TopTecnicoNombre, k.TopTecnicoCantidad, k.HorasTrabajoRegistradas),
                    "-")
        Return dt
    End Function

    Public Function ExportarDashboardAXlsx(ByVal res As EstadisticasService.DashboardResultado,
                                           ByVal rutaFinal As String,
                                           Optional ByVal silencioso As Boolean = False) As Boolean
        If res Is Nothing OrElse String.IsNullOrWhiteSpace(rutaFinal) Then Return False
        Using dtKpis As DataTable = ConstruirTablaKpisDashboard(res)
            Dim bloquesMain As New List(Of KeyValuePair(Of String, DataTable))()
            bloquesMain.Add(New KeyValuePair(Of String, DataTable)("KPIs Ejecutivos del Departamento de Mantención", dtKpis))
            If res.DtEstados IsNot Nothing Then bloquesMain.Add(New KeyValuePair(Of String, DataTable)("OTs por Estado", res.DtEstados))
            If res.DtPreventivaResumen IsNot Nothing Then bloquesMain.Add(New KeyValuePair(Of String, DataTable)("Resumen Mantención Preventiva", res.DtPreventivaResumen))
            If res.DtSecciones IsNot Nothing Then bloquesMain.Add(New KeyValuePair(Of String, DataTable)("Distribución por Sección", res.DtSecciones))

            Dim hojasExtra As New List(Of ExportadorXlsxCorporativo.HojaXlsxSpec)()
            If res.DtCargaTecnicos IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Carga Técnicos", .Tabla = res.DtCargaTecnicos, .IncluirFilaTotales = True})
            If res.DtDetencionesMaquina IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Detenciones Máquina", .Tabla = res.DtDetencionesMaquina, .IncluirFilaTotales = True})
            If res.DtAtrasadasDetalle IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "OT Atrasadas", .Tabla = res.DtAtrasadasDetalle, .IncluirFilaTotales = False})
            If res.DtTopMaquinas IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Top Máquinas", .Tabla = res.DtTopMaquinas, .IncluirFilaTotales = True})
            If res.DtTopComponentes IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Top Componentes", .Tabla = res.DtTopComponentes, .IncluirFilaTotales = True})
            If res.DtTipoFalla IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Tipo de Trabajo", .Tabla = res.DtTipoFalla, .IncluirFilaTotales = True})
            If res.DtCausasFalla IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Causas de Falla", .Tabla = res.DtCausasFalla, .IncluirFilaTotales = True})
            If res.DtTurnos IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Por Turno", .Tabla = res.DtTurnos, .IncluirFilaTotales = True})
            If res.DtPorMes IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Evolución Mensual", .Tabla = res.DtPorMes, .IncluirFilaTotales = True})
            If res.DtPorDia IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Por Día", .Tabla = res.DtPorDia, .IncluirFilaTotales = True})
            If res.DtPreventivaDetalle IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "Preventiva Detalle", .Tabla = res.DtPreventivaDetalle, .IncluirFilaTotales = False})
            If res.DtOtsDeduplicadas IsNot Nothing Then hojasExtra.Add(New ExportadorXlsxCorporativo.HojaXlsxSpec With {.NombreHoja = "OTs Consolidadas", .Tabla = res.DtOtsDeduplicadas, .IncluirFilaTotales = False})

            Dim subtitulo As String = res.PeriodoConsultadoTexto
            If Not String.IsNullOrWhiteSpace(res.PeriodoComparadoTexto) Then
                subtitulo &= "  |  " & res.PeriodoComparadoTexto
            End If
            Return ExportadorXlsxCorporativo.ExportarBloquesEstadisticosAXlsx("Resumen Ejecutivo", bloquesMain, hojasExtra, rutaFinal, "INFORME EJECUTIVO DE MANTENCIÓN", subtitulo, silencioso)
        End Using
    End Function

    Public Function ExportarDashboardAPdf(ByVal res As EstadisticasService.DashboardResultado,
                                          ByVal rutaPdf As String,
                                          Optional ByVal silencioso As Boolean = False) As Boolean
        If res Is Nothing OrElse String.IsNullOrWhiteSpace(rutaPdf) Then Return False
        Using dtKpis As DataTable = ConstruirTablaKpisDashboard(res)
            Dim secciones As New List(Of KeyValuePair(Of String, DataTable))()
            secciones.Add(New KeyValuePair(Of String, DataTable)("KPIs Ejecutivos del Período", dtKpis))
            If res.DtEstados IsNot Nothing Then secciones.Add(New KeyValuePair(Of String, DataTable)("OT por Estado", res.DtEstados))
            If res.DtPreventivaResumen IsNot Nothing Then secciones.Add(New KeyValuePair(Of String, DataTable)("Cumplimiento de Mantención Preventiva", res.DtPreventivaResumen))
            If res.DtSecciones IsNot Nothing AndAlso res.DtSecciones.Rows.Count > 0 Then secciones.Add(New KeyValuePair(Of String, DataTable)("Distribución por Sección", res.DtSecciones))
            If res.DtDetencionesMaquina IsNot Nothing AndAlso res.DtDetencionesMaquina.Rows.Count > 0 Then secciones.Add(New KeyValuePair(Of String, DataTable)("Detenciones por Máquina (Horas Netas)", res.DtDetencionesMaquina))
            If res.DtCargaTecnicos IsNot Nothing AndAlso res.DtCargaTecnicos.Rows.Count > 0 Then secciones.Add(New KeyValuePair(Of String, DataTable)("Carga de Trabajo por Técnico", res.DtCargaTecnicos))
            If res.DtTopMaquinas IsNot Nothing AndAlso res.DtTopMaquinas.Rows.Count > 0 Then secciones.Add(New KeyValuePair(Of String, DataTable)("Rendimiento por Máquina", res.DtTopMaquinas))
            If res.DtCausasFalla IsNot Nothing AndAlso res.DtCausasFalla.Rows.Count > 0 Then secciones.Add(New KeyValuePair(Of String, DataTable)("Principales Causas / Modos de Falla", res.DtCausasFalla))
            If res.DtPorMes IsNot Nothing AndAlso res.DtPorMes.Rows.Count > 0 Then secciones.Add(New KeyValuePair(Of String, DataTable)("Evolución Mensual", res.DtPorMes))
            If res.DtAtrasadasDetalle IsNot Nothing AndAlso res.DtAtrasadasDetalle.Rows.Count > 0 Then secciones.Add(New KeyValuePair(Of String, DataTable)("OT Atrasadas (>7 días sin cierre)", res.DtAtrasadasDetalle))

            Dim subtitulo As String = res.PeriodoConsultadoTexto
            If Not String.IsNullOrWhiteSpace(res.PeriodoComparadoTexto) Then
                subtitulo &= "  |  " & res.PeriodoComparadoTexto
            End If
            Return ExportadorPdfCorporativo.ExportarTablasAPdfCorporativo(secciones, rutaPdf, "INFORME EJECUTIVO DE MANTENCIÓN", subtitulo, True, ConstruirListaKpisResumen(res), res.AmbitoTexto)
        End Using
    End Function

    Public Function grilla_num_filas_mayor() As Integer
        Dim opcion As Integer = 1
        With FrmResumenes
            Dim filasTurno As Integer = .grillaOtPorTurno.RowCount
            Dim filasDia As Integer = .grillaOtPorDia.RowCount
            Dim filasEstadoOMes As Integer = If(.grillaTotalesPeriodo.RowCount > 0, .grillaTotalesPeriodo.RowCount, .grillaOtPorMes.RowCount)

            If filasTurno >= filasDia AndAlso filasTurno >= filasEstadoOMes Then
                opcion = 1
            ElseIf filasDia >= filasTurno AndAlso filasDia >= filasEstadoOMes Then
                opcion = 2
            Else
                opcion = 3
            End If
        End With

        Return opcion
    End Function

    Public Function grilla_num_filas_mayor_2() As Integer
        Dim opcion As Integer = 0
        With FrmResumenes
            If .grillaOtRecibidaPor.RowCount >= .grillaOtCerradaPorTec.RowCount And .grillaOtRecibidaPor.RowCount >= .grillaOtPorTipoFalla.RowCount Then
                opcion = 1

            ElseIf .grillaOtCerradaPorTec.RowCount >= .grillaOtRecibidaPor.RowCount And .grillaOtCerradaPorTec.RowCount >= .grillaOtPorTipoFalla.RowCount Then
                opcion = 2

            ElseIf .grillaOtPorTipoFalla.RowCount >= .grillaOtRecibidaPor.RowCount And .grillaOtPorTipoFalla.RowCount >= .grillaOtCerradaPorTec.RowCount Then
                opcion = 3
            End If
        End With

        Return opcion
    End Function

    Private Shared Function ConstruirTablaDatosTecnicosFiltrada(ByVal grilla_datos_tecnicos As DataGridView, ByVal nivelActual As Integer) As DataTable
        Dim dt As New DataTable("Datos Técnicos")
        If grilla_datos_tecnicos Is Nothing OrElse grilla_datos_tecnicos.RowCount = 0 Then Return dt

        Dim idxIni As Integer = If(grilla_datos_tecnicos.ColumnCount >= 5 AndAlso nivelActual > 0, 2, 0)
        Dim colsExport As New List(Of DataGridViewColumn)()
        For c As Integer = idxIni To grilla_datos_tecnicos.ColumnCount - 1
            Dim col = grilla_datos_tecnicos.Columns(c)
            If col IsNot Nothing AndAlso col.Visible Then colsExport.Add(col)
        Next
        If colsExport.Count = 0 Then
            For Each col As DataGridViewColumn In grilla_datos_tecnicos.Columns
                If col IsNot Nothing AndAlso col.Visible Then colsExport.Add(col)
            Next
        End If
        If colsExport.Count = 0 Then Return dt

        For Each col In colsExport
            Dim dc As New DataColumn("DT_" & col.Index.ToString(), GetType(Object))
            dc.Caption = col.HeaderText
            dt.Columns.Add(dc)
        Next
        For i As Integer = 0 To grilla_datos_tecnicos.RowCount - 1
            If grilla_datos_tecnicos.Rows(i).IsNewRow Then Continue For
            Dim dr As DataRow = dt.NewRow()
            For ci As Integer = 0 To colsExport.Count - 1
                dr(ci) = If(grilla_datos_tecnicos.Rows(i).Cells(colsExport(ci).Index).Value, String.Empty)
            Next
            dt.Rows.Add(dr)
        Next
        Return dt
    End Function

    Public Sub expInfDatosTecnicos(ByVal grilla_datos_tecnicos As DataGridView, Optional ByVal rutaSalidaSilenciosa As String = "", Optional ByVal equipoTitulo As String = "")
        Dim esSilencioso As Boolean = Not String.IsNullOrWhiteSpace(rutaSalidaSilenciosa)
        Dim nivelActual As Integer = FrmDatosTecnicosNodo.nivel
        If grilla_datos_tecnicos Is Nothing OrElse grilla_datos_tecnicos.RowCount = 0 Then
            If Not esSilencioso Then
                MsgBox("No hay datos técnicos válidos para exportar.", MsgBoxStyle.Exclamation, "Exportar Datos Técnicos")
            End If
            Return
        End If

        Utilitarios.UltimaExportacionCancelada = False
        Dim rutaFinal As String = If(esSilencioso, rutaSalidaSilenciosa, Utilitarios.SolicitarRutaGuardadoExcel("Datos_Tecnicos"))
        If String.IsNullOrWhiteSpace(rutaFinal) Then
            Utilitarios.UltimaExportacionCancelada = True
            Exit Sub
        End If

        Using dt As DataTable = ConstruirTablaDatosTecnicosFiltrada(grilla_datos_tecnicos, nivelActual)
            If dt.Columns.Count = 0 OrElse dt.Rows.Count = 0 Then Exit Sub
            Dim hojas As New List(Of KeyValuePair(Of String, DataTable)) From {
                New KeyValuePair(Of String, DataTable)("Datos Técnicos", dt)
            }
            Dim subtitulo As String = If(String.IsNullOrWhiteSpace(equipoTitulo), String.Format("Registros: {0:N0}", dt.Rows.Count), "Equipo / Ítem: " & equipoTitulo & String.Format("   |   Registros: {0:N0}", dt.Rows.Count))
            ExportadorXlsxCorporativo.ExportarTablasAXlsx(hojas, rutaFinal, "FICHA DE DATOS TÉCNICOS DE ACTIVOS", subtitulo, esSilencioso, True)
        End Using
    End Sub

    Public Sub expInfDatosTecnicosPDF(ByVal grilla_datos_tecnicos As DataGridView, ByVal rutaPdf As String, Optional ByVal equipoTitulo As String = "", Optional ByVal silencioso As Boolean = False)
        If grilla_datos_tecnicos Is Nothing OrElse grilla_datos_tecnicos.RowCount = 0 OrElse String.IsNullOrWhiteSpace(rutaPdf) Then Exit Sub
        Dim nivelActual As Integer = FrmDatosTecnicosNodo.nivel
        Using dt As DataTable = ConstruirTablaDatosTecnicosFiltrada(grilla_datos_tecnicos, nivelActual)
            If dt.Columns.Count = 0 OrElse dt.Rows.Count = 0 Then Exit Sub
            Dim tablas As New List(Of KeyValuePair(Of String, DataTable)) From {
                New KeyValuePair(Of String, DataTable)("Especificaciones Técnicas Registradas", dt)
            }
            Dim subtitulo As String = If(String.IsNullOrWhiteSpace(equipoTitulo), String.Format("Registros: {0:N0}", dt.Rows.Count), "Equipo / Ítem: " & equipoTitulo & String.Format("   |   Registros: {0:N0}", dt.Rows.Count))
            If ExportadorPdfCorporativo.ExportarTablasAPdfCorporativo(tablas, rutaPdf, "FICHA DE DATOS TÉCNICOS DE ACTIVOS", subtitulo, True) Then
                If Not silencioso AndAlso MessageBox.Show("Archivo PDF generado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    Utilitarios.AbrirDocumento(rutaPdf)
                End If
            ElseIf Not silencioso Then
                MsgBox("No fue posible generar el archivo PDF de Datos Técnicos.", MsgBoxStyle.Critical, "Exportar PDF")
            End If
        End Using
    End Sub

    Private Shared Function ConstruirTablaListadoCicloCompleta(ByVal grilla_ciclos_mp As DataGridView) As DataTable
        Dim dt As New DataTable("Listado Ciclos MP")
        If grilla_ciclos_mp Is Nothing OrElse grilla_ciclos_mp.ColumnCount = 0 Then Return dt
        Dim colsVis As New List(Of DataGridViewColumn)()
        For Each col As DataGridViewColumn In grilla_ciclos_mp.Columns
            If col Is Nothing OrElse Not col.Visible Then Continue For
            If TypeOf col Is DataGridViewCheckBoxColumn AndAlso
               (String.Equals(col.Name, "colSelGantt", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(col.HeaderText, "Sel", StringComparison.OrdinalIgnoreCase)) Then
                Continue For
            End If
            colsVis.Add(col)
        Next
        colsVis.Sort(Function(a, b) a.DisplayIndex.CompareTo(b.DisplayIndex))
        For Each col In colsVis
            Dim dc As New DataColumn("Col_" & col.Index.ToString(), GetType(Object))
            dc.Caption = col.HeaderText
            dt.Columns.Add(dc)
        Next
        For i As Integer = 0 To grilla_ciclos_mp.RowCount - 1
            If grilla_ciclos_mp.Rows(i).IsNewRow Then Continue For
            Dim dr As DataRow = dt.NewRow()
            For ci As Integer = 0 To colsVis.Count - 1
                dr(ci) = If(grilla_ciclos_mp.Rows(i).Cells(colsVis(ci).Index).Value, String.Empty)
            Next
            dt.Rows.Add(dr)
        Next
        Return dt
    End Function

    Public Sub expInfListadoCiclo(ByVal grilla_ciclos_mp As DataGridView, ByVal fecha_desde As DateTime, ByVal fecha_hasta As DateTime, Optional ByVal rutaSalidaSilenciosa As String = "")
        Dim esSilencioso As Boolean = Not String.IsNullOrWhiteSpace(rutaSalidaSilenciosa)
        If grilla_ciclos_mp Is Nothing OrElse grilla_ciclos_mp.RowCount = 0 Then
            If Not esSilencioso Then
                MsgBox("No hay ciclos válidos para exportar a Excel.", MsgBoxStyle.Exclamation, "Exportar Excel")
            End If
            Return
        End If

        Utilitarios.UltimaExportacionCancelada = False
        Dim rutaFinal As String = If(esSilencioso, rutaSalidaSilenciosa, Utilitarios.SolicitarRutaGuardadoExcel("Listado_Ciclos_MP"))
        If String.IsNullOrWhiteSpace(rutaFinal) Then
            Utilitarios.UltimaExportacionCancelada = True
            Exit Sub
        End If

        Using dt As DataTable = ConstruirTablaListadoCicloCompleta(grilla_ciclos_mp)
            If dt.Columns.Count = 0 OrElse dt.Rows.Count = 0 Then Exit Sub
            Dim hojas As New List(Of KeyValuePair(Of String, DataTable)) From {
                New KeyValuePair(Of String, DataTable)("Listado Ciclos MP", dt)
            }
            Dim subtitulo As String = String.Format("Período: {0} al {1}   |   Ciclos: {2:N0}",
                                                    fecha_desde.ToString("dd-MM-yyyy"),
                                                    fecha_hasta.ToString("dd-MM-yyyy"),
                                                    dt.Rows.Count)
            ExportadorXlsxCorporativo.ExportarTablasAXlsx(hojas, rutaFinal, "LISTADO DE CICLOS DE MANTENCIÓN PREVENTIVA", subtitulo, esSilencioso, True)
        End Using
    End Sub

    Public Sub expInfListadoCicloPDF(ByVal grilla_ciclos_mp As DataGridView, ByVal fecha_desde As DateTime, ByVal fecha_hasta As DateTime, ByVal itemNombre As String, ByVal tipoMp As String, ByVal rutaPdf As String, Optional ByVal silencioso As Boolean = False)
        If grilla_ciclos_mp Is Nothing OrElse grilla_ciclos_mp.RowCount = 0 OrElse String.IsNullOrWhiteSpace(rutaPdf) Then Exit Sub
        Using dt As DataTable = ConstruirTablaListadoCicloCompleta(grilla_ciclos_mp)
            If dt.Columns.Count = 0 OrElse dt.Rows.Count = 0 Then Exit Sub
            Dim tablas As New List(Of KeyValuePair(Of String, DataTable)) From {
                New KeyValuePair(Of String, DataTable)("Listado Consolidado de Ciclos MP", dt)
            }
            Dim subtitulo As String = String.Format("Ítem: {0}   |   Período: {1} al {2}   |   Tipo: {3}",
                                                    itemNombre,
                                                    fecha_desde.ToString("dd-MM-yyyy"),
                                                    fecha_hasta.ToString("dd-MM-yyyy"),
                                                    tipoMp)
            If ExportadorPdfCorporativo.ExportarTablasAPdfCorporativo(tablas, rutaPdf, "INFORME CICLOS DE MANTENCIÓN PREVENTIVA", subtitulo, True) Then
                If Not silencioso AndAlso MessageBox.Show("Archivo PDF generado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    Utilitarios.AbrirDocumento(rutaPdf)
                End If
            ElseIf Not silencioso Then
                MsgBox("No fue posible generar el archivo PDF de Ciclos MP.", MsgBoxStyle.Critical, "Exportar PDF")
            End If
        End Using
    End Sub
End Class
