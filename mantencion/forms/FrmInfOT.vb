Imports System.IO
Imports System.Collections.Generic
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Public Class FrmInfOT

    Public id_nodo_select As String = ""
    Public estado_ot As String = ""
    Public detencion As String = ""
    Public tipo_trabajo As String = ""
    Public nodo_anterior As String = ""
    Public nodo_anterior2 As String = ""
    Public array_plantas(3) As Integer
    Private _actualizandoChecks As Boolean = False

    Private Sub arbol5_AfterCheck(ByVal sender As Object, ByVal e As TreeViewEventArgs) Handles arbol5.AfterCheck
        If _actualizandoChecks OrElse e.Node Is Nothing Then Exit Sub
        Try
            _actualizandoChecks = True
            MarcarHijos(e.Node, e.Node.Checked)
            If Not e.Node.Checked Then
                Dim p As TreeNode = e.Node.Parent
                While p IsNot Nothing
                    p.Checked = False
                    p = p.Parent
                End While
            End If
        Finally
            _actualizandoChecks = False
        End Try
    End Sub

    Private Sub MarcarHijos(ByVal nodoPadre As TreeNode, ByVal estado As Boolean)
        If nodoPadre Is Nothing Then Exit Sub
        For Each hijo As TreeNode In nodoPadre.Nodes
            hijo.Checked = estado
            MarcarHijos(hijo, estado)
        Next
    End Sub

    Public Function ObtenerNodosObjetivo() As List(Of TreeNode)
        Dim lista As New List(Of TreeNode)()
        RecolectarNodosRaizCheckeados(arbol5.Nodes, lista)
        ' Si no hay casillas de verificación marcadas, usar el nodo seleccionado por click
        If lista.Count = 0 AndAlso arbol5.SelectedNode IsNot Nothing AndAlso Not String.IsNullOrEmpty(arbol5.SelectedNode.Name) Then
            lista.Add(arbol5.SelectedNode)
        End If
        Return lista
    End Function

    Private Sub RecolectarNodosRaizCheckeados(ByVal nodos As TreeNodeCollection, ByVal lista As List(Of TreeNode))
        If nodos Is Nothing Then Exit Sub
        For Each n As TreeNode In nodos
            If n.Checked Then
                lista.Add(n)
            Else
                RecolectarNodosRaizCheckeados(n.Nodes, lista)
            End If
        Next
    End Sub

    Private Sub FusionarDataSetsOT(ByVal dstDestino As DataSet, ByVal dstOrigen As DataSet, ByVal otsExistentes As HashSet(Of String))
        If dstOrigen Is Nothing OrElse dstOrigen.Tables.Count = 0 OrElse dstOrigen.Tables(0).Rows.Count = 0 Then Exit Sub
        Dim dtOrigen As DataTable = dstOrigen.Tables(0)
        If dstDestino.Tables.Count = 0 Then
            dstDestino.Tables.Add(dtOrigen.Clone())
        End If
        Dim dtDestino As DataTable = dstDestino.Tables(0)
        dtDestino.BeginLoadData()
        For Each fila As DataRow In dtOrigen.Rows
            Dim numOt As String = fila(0).ToString().Trim()
            If otsExistentes.Add(numOt) Then
                dtDestino.ImportRow(fila)
            End If
        Next
        dtDestino.EndLoadData()
    End Sub

    Private Sub AsignarPersonalGrilla(ByVal DST_PER As DataSet)
        If DST_PER Is Nothing OrElse DST_PER.Tables.Count = 0 OrElse DST_PER.Tables(0).Rows.Count = 0 OrElse DST_PER.Tables(0).Columns.Count < 3 Then Return
        If grillaInfOt.Columns.Count < 15 Then Return

        Dim personalPorOt As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)
        For Each row As DataRow In DST_PER.Tables(0).Rows
            Dim numOt As String = If(IsDBNull(row.Item(0)), "", row.Item(0).ToString().Trim())
            Dim nomPer As String = If(IsDBNull(row.Item(2)), "", row.Item(2).ToString())
            If String.IsNullOrEmpty(numOt) OrElse String.IsNullOrEmpty(nomPer) Then Continue For
            Dim lista As List(Of String) = Nothing
            If Not personalPorOt.TryGetValue(numOt, lista) Then
                lista = New List(Of String)(3)
                personalPorOt(numOt) = lista
            End If
            If lista.Count < 3 AndAlso Not lista.Contains(nomPer) Then
                lista.Add(nomPer)
            End If
        Next

        For i As Integer = 0 To grillaInfOt.RowCount - 1
            If grillaInfOt.Rows(i).IsNewRow Then Continue For
            Dim valOt As Object = grillaInfOt.Rows(i).Cells(0).Value
            If valOt IsNot Nothing AndAlso Not IsDBNull(valOt) Then
                Dim keyOt As String = valOt.ToString().Trim()
                Dim lista As List(Of String) = Nothing
                If personalPorOt.TryGetValue(keyOt, lista) Then
                    For col As Integer = 0 To lista.Count - 1
                        If col + 12 < grillaInfOt.Columns.Count Then
                            grillaInfOt.Rows(i).Cells(col + 12).Value = lista(col)
                        End If
                    Next
                End If
            End If
        Next
    End Sub

    Private Sub txtBuscarNodo5_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBuscarNodo5.KeyUp
        If e.KeyCode = Keys.Enter Then e.SuppressKeyPress = True
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol5, txtBuscarNodo5, e, id_nodo_select, nodo_anterior, 2)
    End Sub

    Private Sub txtBuscarNodo5_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBuscarNodo5.TextChanged
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol5, txtBuscarNodo5, Nothing, id_nodo_select, nodo_anterior, 2)
    End Sub

    Private Sub FrmInfOT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoInformes, "Informe de Órdenes de Trabajo", Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Dim nd As New Nodo
        Dim nodoRaiz As New TreeNode
        Dim OT As New OT
        Dim cargo As New Cargo

        Try
            arbol5.BeginUpdate()
            nodoRaiz.Name = "1"
            nodoRaiz.Text = "Cambiaso Hnos. S.A.C."
            nd.CRG_NODO_HIJO(nodoRaiz)
            arbol5.Nodes.Clear()
            arbol5.Nodes.Add(nodoRaiz)
            OT.CrgCmbTipoDet(cmbTipoTrabajoInfOt)
            cargo.crgTipoInter(cmbTipoDetencion)

            Utilitarios.InicializarRangoPorDefecto(fecha_ini_inf_ot, fecha_fin_inf_ot)
            GrpFiltroFechas.Visible = True
            Label1.Visible = True
            fecha_ini_inf_ot.Visible = True
            lblfecha_fin.Visible = True
            fecha_fin_inf_ot.Visible = True
            Label5.Visible = False
            Label6.Visible = False
            cmbTipoTrabajoInfOt.Visible = False
            cmbTipoDetencion.Visible = False
            PanPlantas.Visible = False
            ActualizarEstadoFiltrosModo()
            OT.ConfigurarMenuContextualOt(grillaInfOt, Me, True)
            ToolTip1.SetToolTip(grillaInfOt, "Doble clic para visualizar la OT · Clic derecho para visualizar, editar o copiar el N° de OT")
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutInfOt()
        Finally
            arbol5.EndUpdate()
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmInfOT_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutInfOt()
    End Sub

    Private Sub FrmInfOT_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutInfOt()
        End If
    End Sub

    Private Sub AjustarLayoutInfOt()
        If txtBuscarNodo5 IsNot Nothing AndAlso arbol5 IsNot Nothing Then
            txtBuscarNodo5.Width = arbol5.Width
            UiLayoutHelper.SepararVertical(txtBuscarNodo5, arbol5, 6, True)
        End If

        Dim xDer As Integer = If(arbol5 IsNot Nothing, arbol5.Right + 14, 260)
        Dim wDer As Integer = Math.Max(660, Me.ClientSize.Width - xDer - 12)

        GrpFiltroInfOt2.Location = New Point(xDer, 24)
        GrpFiltroInfOt2.Width = wDer

        GrpFiltroFechas.Left = Math.Max(opcFechasOt.Right + 12, txtNumOtInfOt.Right + 18)
        GrpFiltroFechas.Top = 22
        GrpFiltroFechas.Width = Math.Max(GrpFiltroFechas.Width, chkNulas.Right + 12)
        UiLayoutHelper.AjustarTituloSobrePanel(Label4, GrpFiltroFechas, 2)

        UiLayoutHelper.ConfigurarBotonAccion(btnBuscarOt, "Buscar", My.Resources.Resources.icono_buscar1, UiLayoutHelper.AltoBotonEstandar, ToolTip1, "Buscar órdenes de trabajo")
        UiLayoutHelper.ConfigurarBotonAccion(btnExcExcel, "XLSX", My.Resources.Resources.icono_excel1, UiLayoutHelper.AltoBotonEstandar, ToolTip2, "Exportar a Excel (.xlsx)")
        UiLayoutHelper.ConfigurarBotonAccion(btnPdf, "PDF", My.Resources.Resources.icono_pdf, UiLayoutHelper.AltoBotonEstandar, ToolTip3, "Exportar a PDF")
        UiLayoutHelper.ConfigurarBotonAccion(btnSalirInfOt, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, ToolTip4, "Cerrar informe de OT")

        Dim botones() As Button = {btnBuscarOt, btnExcExcel, btnPdf, btnSalirInfOt}
        Dim totalW As Integer = 0
        For Each b As Button In botones
            totalW += b.Width
        Next
        totalW += UiLayoutHelper.GapBotonesEstandar * (botones.Length - 1)

        Dim yBtn As Integer = Math.Max(GrpFiltroFechas.Bottom, txtNumOtInfOt.Bottom) + 8
        Dim xBtn As Integer = Math.Max(GrpFiltroFechas.Left, GrpFiltroInfOt2.ClientSize.Width - totalW - 12)
        For Each b As Button In botones
            b.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            b.Location = New Point(xBtn, yBtn)
            xBtn += b.Width + UiLayoutHelper.GapBotonesEstandar
        Next

        GrpFiltroInfOt2.Height = yBtn + UiLayoutHelper.AltoBotonEstandar + 10
        UiLayoutHelper.AjustarTituloSobrePanel(Label3, GrpFiltroInfOt2, 2)

        grillaInfOt.Location = New Point(xDer, GrpFiltroInfOt2.Bottom + 8)
        grillaInfOt.Width = wDer
        If arbol5 IsNot Nothing Then
            grillaInfOt.Height = Math.Max(160, arbol5.Bottom - grillaInfOt.Top)
        End If
    End Sub

    Private Sub ActualizarEstadoFiltrosModo()
        Dim modoFechas As Boolean = opcFechasOt.Checked
        GrpFiltroFechas.Visible = True
        Label1.Visible = True
        fecha_ini_inf_ot.Visible = True
        fecha_ini_inf_ot.Enabled = True
        lblfecha_fin.Visible = True
        fecha_fin_inf_ot.Visible = True
        fecha_fin_inf_ot.Enabled = True

        Label2.Visible = Not modoFechas
        txtNumOtInfOt.Visible = Not modoFechas
        If modoFechas Then
            txtNumOtInfOt.ResetText()
            chkTodasFechas.Checked = True
        End If

        chkTodasFechas.Enabled = modoFechas
        chkFiltroPlanta.Enabled = modoFechas
        If Not modoFechas Then
            If chkFiltroPlanta.Checked Then chkFiltroPlanta.Checked = False
            arbol5.Enabled = True
            txtBuscarNodo5.Enabled = True
            DeshabilitarYLimpiarSubfiltrosOt()
            PanPlantas.Visible = False
        Else
            Dim subFiltros As Boolean = Not chkTodasFechas.Checked
            chkPendientes.Enabled = subFiltros
            chkConDetencion.Enabled = subFiltros
            chkTipoDetencion.Enabled = subFiltros
            chkTipoTrabajo.Enabled = subFiltros
            chkNulas.Enabled = subFiltros
            If Not subFiltros Then
                DeshabilitarYLimpiarSubfiltrosOt()
            End If
        End If
    End Sub

    Private Sub DeshabilitarYLimpiarSubfiltrosOt()
        chkPendientes.Checked = False
        chkConDetencion.Checked = False
        chkTipoDetencion.Checked = False
        chkTipoTrabajo.Checked = False
        chkNulas.Checked = False
        chkPendientes.Enabled = False
        chkConDetencion.Enabled = False
        chkTipoDetencion.Enabled = False
        chkTipoTrabajo.Enabled = False
        chkNulas.Enabled = False
    End Sub

    Private Sub OpcFechasOt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles opcFechasOt.CheckedChanged
        ActualizarEstadoFiltrosModo()
    End Sub

    Private Sub ConsultarOtConHistorico(ByVal OT As OT, ByVal idNodoStr As String, ByVal numOtTxt As String, ByVal opcion As Integer, ByVal DST_DESTINO As DataSet, ByVal otsExistentes As HashSet(Of String))
        Dim fecha_comp As New DateTime(2011, 12, 31)
        Dim fecha_comp_2 As New DateTime(2012, 1, 1)
        Dim DST_TEMP As New DataSet

        If fecha_ini_inf_ot.Value.Date > fecha_comp Then
            OT.infOt(idNodoStr, numOtTxt, fecha_ini_inf_ot.Value, fecha_fin_inf_ot.Value, estado_ot, detencion, opcion, cmbTipoTrabajoInfOt.Text, cmbTipoDetencion.Text, DST_TEMP)
        ElseIf fecha_ini_inf_ot.Value.Date < fecha_comp_2 AndAlso fecha_fin_inf_ot.Value.Date > fecha_comp Then
            Dim DST_HIST As New DataSet
            OT.infOt(idNodoStr, numOtTxt, fecha_ini_inf_ot.Value, fecha_fin_inf_ot.Value, estado_ot, detencion, opcion, cmbTipoTrabajoInfOt.Text, cmbTipoDetencion.Text, DST_TEMP)
            OT.infOtHistorico(idNodoStr, numOtTxt, fecha_ini_inf_ot.Value, fecha_fin_inf_ot.Value, estado_ot, detencion, opcion, cmbTipoTrabajoInfOt.Text, cmbTipoDetencion.Text, DST_HIST)
            If DST_HIST.Tables.Count > 0 AndAlso DST_HIST.Tables(0).Rows.Count > 0 Then
                DST_TEMP.Merge(DST_HIST)
            End If
            DST_HIST.Dispose()
        Else
            OT.infOtHistorico(idNodoStr, numOtTxt, fecha_ini_inf_ot.Value, fecha_fin_inf_ot.Value, estado_ot, detencion, opcion, cmbTipoTrabajoInfOt.Text, cmbTipoDetencion.Text, DST_TEMP)
        End If

        FusionarDataSetsOT(DST_DESTINO, DST_TEMP, otsExistentes)
        DST_TEMP.Dispose()
    End Sub

    Private Sub FiltrarDataTableOtPorFechas(ByVal dt As DataTable)
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Exit Sub
        Dim colFecha As DataColumn = Nothing
        For Each dc As DataColumn In dt.Columns
            If dc.DataType Is GetType(DateTime) AndAlso dc.ColumnName.IndexOf("Inicio", StringComparison.OrdinalIgnoreCase) >= 0 Then
                colFecha = dc
                Exit For
            End If
        Next
        If colFecha Is Nothing Then
            For Each dc As DataColumn In dt.Columns
                If dc.DataType Is GetType(DateTime) OrElse dc.ColumnName.IndexOf("Fecha", StringComparison.OrdinalIgnoreCase) >= 0 Then
                    colFecha = dc
                    Exit For
                End If
            Next
        End If
        If colFecha Is Nothing Then Exit Sub

        Dim fDesde As DateTime = fecha_ini_inf_ot.Value.Date
        Dim fHasta As DateTime = fecha_fin_inf_ot.Value.Date
        For i As Integer = dt.Rows.Count - 1 To 0 Step -1
            Dim val As Object = dt.Rows(i)(colFecha)
            Dim fechaFila As DateTime
            If val IsNot Nothing AndAlso Not IsDBNull(val) Then
                Dim okFecha As Boolean = False
                If TypeOf val Is DateTime Then
                    fechaFila = DirectCast(val, DateTime)
                    okFecha = True
                Else
                    okFecha = Utilitarios.TryParseFechaExactaSeguro(val.ToString(), fechaFila)
                End If
                If okFecha AndAlso (fechaFila.Date < fDesde OrElse fechaFila.Date > fHasta) Then
                    dt.Rows.RemoveAt(i)
                End If
            End If
        Next
    End Sub

    Private Sub btnBuscarOt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarOt.Click
        If Not Utilitarios.ValidarRangoFechas(fecha_ini_inf_ot, fecha_fin_inf_ot) Then Exit Sub

        Dim OT As New OT
        Dim DST_OT As New DataSet
        Dim DST_PER As New DataSet
        Dim opcion As Integer
        Dim formato_grid As New FormatoGrillas
        estado_ot = ""
        detencion = ""
        grillaInfOt.Columns.Clear()

        If opcFechasOt.Checked Then
            If chkPendientes.Checked Then
                estado_ot = "abierta"
            ElseIf chkNulas.Checked Then
                estado_ot = "nula"
            End If

            If chkConDetencion.Checked Then
                detencion = "SI"
            End If
        End If

        opcion = OT.opcion_inf_ot
        Cursor = Cursors.WaitCursor
        Try
            If opcFechasOt.Checked Then
                'Informe ordenes de trabajo por rango de fechas mas filtros de búsqueda (soporta múltiples ítems seleccionados)
                '======================================================================================================================================================
                Dim tienePlanta As Boolean = (array_plantas(0) > 0 OrElse array_plantas(1) > 0 OrElse array_plantas(2) > 0)
                Dim nodosObjetivo As List(Of TreeNode) = ObtenerNodosObjetivo()

                If nodosObjetivo.Count = 0 AndAlso Not tienePlanta Then
                    MsgBox("Debe seleccionar uno o más ítems del árbol antes de buscar", MsgBoxStyle.Exclamation, "Validación")
                    Exit Sub
                End If

                DST_OT.Tables.Clear()
                DST_PER.Tables.Clear()

                Dim otsExistentes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                If tienePlanta Then
                    For Each idPlanta As Integer In array_plantas
                        If idPlanta > 0 Then
                            ConsultarOtConHistorico(OT, idPlanta.ToString(), txtNumOtInfOt.Text, opcion, DST_OT, otsExistentes)
                        End If
                    Next
                Else
                    For Each nd As TreeNode In nodosObjetivo
                        ConsultarOtConHistorico(OT, nd.Name, txtNumOtInfOt.Text, opcion, DST_OT, otsExistentes)
                    Next
                End If

                OT.infPersonalOt(fecha_ini_inf_ot.Value, fecha_fin_inf_ot.Value, DST_PER)

                If DST_OT.Tables.Count > 0 AndAlso DST_OT.Tables(0).Rows.Count > 0 Then
                    Dim dtOt As DataTable = DST_OT.Tables(0)
                    DST_OT.Tables.Remove(dtOt)
                    Try
                        dtOt.DefaultView.Sort = "Fecha/Hora_Inicio ASC"
                    Catch
                    End Try
                    grillaInfOt.SuspendLayout()
                    Try
                        grillaInfOt.DataSource = dtOt
                        grillaInfOt.Columns.Add("Personal_1", "Personal 1")
                        grillaInfOt.Columns.Add("Personal_2", "Personal 2")
                        grillaInfOt.Columns.Add("Personal_3", "Personal 3")
                        formato_grid.grillasOT(grillaInfOt)
                        AsignarPersonalGrilla(DST_PER)
                        Utilitarios.AjustarColumnasGrilla(grillaInfOt)
                    Finally
                        grillaInfOt.ResumeLayout(False)
                    End Try
                Else
                    grillaInfOt.DataSource = Nothing
                    MsgBox("No se encontraron registros", MsgBoxStyle.Exclamation, "Validación")
                End If
                '======================================================================================================================================================
            Else
                'Informe ordenes de trabajo por numero de orden dentro del rango de fechas seleccionado
                '================================================================================================
                If txtNumOtInfOt.Text = "" Then
                    MsgBox("Debe ingresar el N° de OT antes de buscar", MsgBoxStyle.Exclamation, "Validación")
                    txtNumOtInfOt.Focus()
                Else
                    Dim nodosObjetivo As List(Of TreeNode) = ObtenerNodosObjetivo()
                    Dim otsExistentes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    DST_OT.Tables.Clear()
                    DST_PER.Tables.Clear()

                    If nodosObjetivo.Count > 0 Then
                        For Each nd As TreeNode In nodosObjetivo
                            ConsultarOtConHistorico(OT, nd.Name, txtNumOtInfOt.Text, opcion, DST_OT, otsExistentes)
                        Next
                    Else
                        Dim idNodoBase As String = If(String.IsNullOrWhiteSpace(id_nodo_select), "1", id_nodo_select)
                        ConsultarOtConHistorico(OT, idNodoBase, txtNumOtInfOt.Text, opcion, DST_OT, otsExistentes)
                    End If

                    If DST_OT.Tables.Count > 0 Then
                        FiltrarDataTableOtPorFechas(DST_OT.Tables(0))
                    End If

                    OT.infPersonalOt(fecha_ini_inf_ot.Value, fecha_fin_inf_ot.Value, DST_PER)

                    If DST_OT.Tables.Count > 0 AndAlso DST_OT.Tables(0).Rows.Count > 0 Then
                        Dim dtOt As DataTable = DST_OT.Tables(0)
                        DST_OT.Tables.Remove(dtOt)
                        grillaInfOt.SuspendLayout()
                        Try
                            grillaInfOt.DataSource = dtOt
                            grillaInfOt.Columns.Add("Personal_1", "Personal 1")
                            grillaInfOt.Columns.Add("Personal_2", "Personal 2")
                            grillaInfOt.Columns.Add("Personal_3", "Personal 3")
                            formato_grid.grillasOT(grillaInfOt)
                            AsignarPersonalGrilla(DST_PER)
                            Utilitarios.AjustarColumnasGrilla(grillaInfOt)
                        Finally
                            grillaInfOt.ResumeLayout(False)
                        End Try
                    Else
                        grillaInfOt.DataSource = Nothing
                        MsgBox("No se encontraron registros para la OT N° " & txtNumOtInfOt.Text & " en el rango de fechas seleccionado", MsgBoxStyle.Exclamation, "Validación")
                    End If
                End If
                '=================================================================================================
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Órdenes de Trabajo (Buscar OT)", True, Me)
        Finally
            DST_PER.Dispose()
            DST_OT.Dispose()
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub chkPendientes_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkPendientes.CheckedChanged
        If chkPendientes.Checked Then chkNulas.Checked = False
    End Sub

    Private Sub chkNulas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkNulas.CheckedChanged
        If chkNulas.Checked Then chkPendientes.Checked = False
    End Sub

    Private Sub chkTipoTrabajo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTipoTrabajo.CheckedChanged
        If chkTipoTrabajo.Checked Then
            Label5.Visible = True
            cmbTipoTrabajoInfOt.Visible = True
        Else
            Label5.Visible = False
            cmbTipoTrabajoInfOt.Visible = False
        End If
    End Sub

    Private Sub chkTipoDetencion_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTipoDetencion.CheckedChanged
        If chkTipoDetencion.Checked Then
            Label6.Visible = True
            cmbTipoDetencion.Visible = True
        Else
            Label6.Visible = False
            cmbTipoDetencion.Visible = False
        End If
    End Sub

    Private Sub chkTodasFechas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTodasFechas.CheckedChanged
        If chkTodasFechas.Checked Then
            DeshabilitarYLimpiarSubfiltrosOt()
        Else
            chkPendientes.Enabled = True
            chkConDetencion.Enabled = True
            chkTipoDetencion.Enabled = True
            chkTipoTrabajo.Enabled = True
            chkNulas.Enabled = True
        End If
    End Sub

    Private Sub arbol5_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles arbol5.AfterSelect
        If arbol5.SelectedNode Is Nothing Then Exit Sub
        id_nodo_select = arbol5.SelectedNode.Name
        nodo_anterior2 = id_nodo_select
        arbol5.SelectedNode.BackColor = Utilitarios.ColorSeleccion
    End Sub

    Private Sub btnSalirInfOt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalirInfOt.Click
        Me.Close()
    End Sub

    Private Function ResolverNombrePlantasExportacion() As String
        Dim plantasMarcadas As New List(Of String)()
        If pl_2.Checked Then plantasMarcadas.Add(pl_2.Text)
        If pl_3.Checked Then plantasMarcadas.Add(pl_3.Text)
        If pl_4.Checked Then plantasMarcadas.Add(pl_4.Text)
        If plantasMarcadas.Count > 0 Then
            Return String.Join(" - ", plantasMarcadas.ToArray())
        End If

        Dim nodos As List(Of TreeNode) = ObtenerNodosObjetivo()
        If nodos.Count > 0 Then
            Dim nombres As New List(Of String)()
            For Each nd As TreeNode In nodos
                nombres.Add(nd.Text.Trim())
            Next
            Return String.Join(" - ", nombres.ToArray())
        End If
        Return String.Empty
    End Function

    Private Sub btnExcExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcExcel.Click
        Dim OT As New OT
        Dim planta As String = ResolverNombrePlantasExportacion()

        Try
            OT.exportarInfOtExcel(grillaInfOt, fecha_ini_inf_ot.Value, fecha_fin_inf_ot.Value, planta)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Órdenes de Trabajo (Exportar Excel)", True, Me)
        End Try
    End Sub

    Private Sub btnPdf_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPdf.Click
        Dim OT As New OT
        Dim planta As String = ResolverNombrePlantasExportacion()

        Try
            OT.exportarInfOtPDF(grillaInfOt, fecha_ini_inf_ot.Value, fecha_fin_inf_ot.Value, planta)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Órdenes de Trabajo (PDF)", True, Me)
        End Try
    End Sub

    Private Sub txtNumOtInfOt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNumOtInfOt.KeyPress
        Dim utilitarios As New Utilitarios
        utilitarios.solonumeros(e)
    End Sub

    Private Sub arbol5_BeforeSelect(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewCancelEventArgs) Handles arbol5.BeforeSelect
        Nodo.LimpiarResaltadoNodos(arbol5.Nodes)
    End Sub

    Private Sub chkFiltroPlanta_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkFiltroPlanta.CheckedChanged
        If chkFiltroPlanta.Checked Then
            PanPlantas.Visible = True
            chkPendientes.Enabled = Not chkTodasFechas.Checked
            arbol5.Enabled = False
            txtBuscarNodo5.Enabled = False
        Else
            pl_2.Checked = False
            pl_3.Checked = False
            pl_4.Checked = False
            PanPlantas.Visible = False
            arbol5.Enabled = True
            txtBuscarNodo5.Enabled = True
        End If
    End Sub

    Private Sub pl_2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pl_2.CheckedChanged
        If pl_2.Checked Then
            array_plantas(0) = 2
        Else
            array_plantas(0) = 0
        End If
    End Sub

    Private Sub pl_4_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pl_4.CheckedChanged
        If pl_4.Checked Then
            array_plantas(1) = 4
        Else
            array_plantas(1) = 0
        End If
    End Sub

    Private Sub pl_3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pl_3.CheckedChanged
        If pl_3.Checked Then
            array_plantas(2) = 3
        Else
            array_plantas(2) = 0
        End If
    End Sub
End Class
