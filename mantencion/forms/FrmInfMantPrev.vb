Imports Microsoft.Data.SqlClient
Public Class FrmInfMantPrev
    Public id_nodo_select As String = ""
    Public nombre_nodo_select As String = ""
    Public nodo_anterior As String = ""
    Public nodo_anterior2 As String = ""
    Private _cargandoFiltros As Boolean = False
    Private _buscando As Boolean = False
    Private _ultimoIdMpCargado As String = ""
    Friend chkSoloCicloGantt As CheckBox
    Private _timerBuscarNodo As Timer
    Private _timerSelMp As Timer

    Private Sub FrmInfMantPrev_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoInformes, "Informe de Mantenciones Preventivas", Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        _cargandoFiltros = True
        Dim mantPrev As New MantPreventiva
        Dim nd As New Nodo
        Dim nodoRaiz As New TreeNode

        Try
            If _timerBuscarNodo Is Nothing Then
                _timerBuscarNodo = New Timer() With {.Interval = 250}
                AddHandler _timerBuscarNodo.Tick, AddressOf TimerBuscarNodo_Tick
            End If
            If _timerSelMp Is Nothing Then
                _timerSelMp = New Timer() With {.Interval = 250}
                AddHandler _timerSelMp.Tick, AddressOf TimerSelMp_Tick
            End If

            If chkSoloCicloGantt Is Nothing Then
                chkSoloCicloGantt = New CheckBox() With {
                    .Name = "chkSoloCicloGantt",
                    .Text = "Solo ciclo selecc.",
                    .AutoSize = True,
                    .Font = Utilitarios.ObtenerFuenteCache("Calibri", 9.25!, FontStyle.Bold),
                    .Location = New Point(Math.Max(480, GrpFiltroInf.ClientSize.Width - 265), 84),
                    .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                    .Cursor = Cursors.Hand
                }
                GrpFiltroInf.Controls.Add(chkSoloCicloGantt)
                ToolTip2.SetToolTip(chkSoloCicloGantt, "Si está marcado, la Carta Gantt se genera únicamente para el ciclo seleccionado")
            End If

            ToolTip2.SetToolTip(btnGantt, "Generar Carta Gantt")

            Arbol2.BeginUpdate()
            nodoRaiz.Name = "1"
            nodoRaiz.Text = "Cambiaso Hnos. S.A.C."
            nd.CRG_NODO_HIJO(nodoRaiz)
            Arbol2.Nodes.Add(nodoRaiz)
            CmbTipoMp.DropDownStyle = ComboBoxStyle.DropDownList
            mantPrev.CrgCmbTipoMp(CmbTipoMp)
            If CmbTipoMp.Items.Count > 0 Then
                CmbTipoMp.SelectedIndex = 0
            End If
            Utilitarios.InicializarRangoPorDefecto(f_ini_inf_mp, f_fin_inf_mp)
            opcFechas.Checked = True
            ActualizarVisibilidadFiltros()
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutInfMp()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Mantención Preventiva (Carga)", True, Me)
        Finally
            _cargandoFiltros = False
            Arbol2.EndUpdate()
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmInfMantPrev_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutInfMp()
    End Sub

    Private Sub FrmInfMantPrev_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutInfMp()
        End If
    End Sub

    Private Sub AjustarLayoutInfMp()
        If txtBuscarNodo IsNot Nothing AndAlso Arbol2 IsNot Nothing Then
            txtBuscarNodo.Width = Arbol2.Width
            UiLayoutHelper.SepararVertical(txtBuscarNodo, Arbol2, 6, True)
        End If

        Dim xDer As Integer = If(Arbol2 IsNot Nothing, Arbol2.Right + 14, 260)
        Dim wDer As Integer = Math.Max(660, Me.ClientSize.Width - xDer - 12)

        GrpFiltroInf.Left = xDer
        GrpFiltroInf.Width = wDer

        Dim xFiltroDinamico As Integer = GrpOpciones.Right + 12
        lbltipoMpInf.Location = New Point(xFiltroDinamico, lblFechaIniInfMp.Top)
        CmbTipoMp.Location = New Point(xFiltroDinamico, f_ini_inf_mp.Top)
        GrpFiltroTareas.Location = New Point(xFiltroDinamico, GrpOpciones.Top)

        UiLayoutHelper.ConfigurarBotonAccion(btnBuscarMp, "Buscar", My.Resources.Resources.icono_buscar1, UiLayoutHelper.AltoBotonEstandar, ToolTip1, "Buscar mantenciones")
        UiLayoutHelper.ConfigurarBotonAccion(btnExpExcel, "XLSX", My.Resources.Resources.icono_excel1, UiLayoutHelper.AltoBotonEstandar, ToolTip2, "Exportar a Excel (.xlsx)")
        UiLayoutHelper.ConfigurarBotonAccion(btnExpPdf, "PDF", My.Resources.Resources.icono_pdf, UiLayoutHelper.AltoBotonEstandar, ToolTip1, "Exportar a PDF")
        UiLayoutHelper.ConfigurarBotonAccion(btnGantt, "Carta Gantt", My.Resources.Resources.Ícono__Gantt, UiLayoutHelper.AltoBotonEstandar, ToolTip2, "Generar Carta Gantt")
        UiLayoutHelper.ConfigurarBotonAccion(btn_Limpiar, "Limpiar", My.Resources.Resources.clear, UiLayoutHelper.AltoBotonEstandar, ToolTip4, "Limpiar tablas")
        UiLayoutHelper.ConfigurarBotonAccion(btnSalirInfMp, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, ToolTip3, "Cerrar informe")

        Dim wRow1 As Integer = btnBuscarMp.Width + btnExpExcel.Width + btnExpPdf.Width + (UiLayoutHelper.GapBotonesEstandar * 2)
        Dim wRow2 As Integer = btnGantt.Width + btn_Limpiar.Width + btnSalirInfMp.Width + (UiLayoutHelper.GapBotonesEstandar * 2)
        Dim maxRowW As Integer = Math.Max(wRow1, wRow2)
        Dim minRightAreaX As Integer = Math.Max(f_fin_inf_mp.Right, GrpFiltroTareas.Right) + 12
        Dim xBarStart As Integer = Math.Max(minRightAreaX, GrpFiltroInf.ClientSize.Width - maxRowW - 12)

        btnBuscarMp.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnExpExcel.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnExpPdf.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnGantt.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btn_Limpiar.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnSalirInfMp.Anchor = AnchorStyles.Top Or AnchorStyles.Left

        Dim x1 As Integer = xBarStart + (maxRowW - wRow1)
        btnBuscarMp.Location = New Point(x1, 20)
        btnExpExcel.Location = New Point(btnBuscarMp.Right + UiLayoutHelper.GapBotonesEstandar, 20)
        btnExpPdf.Location = New Point(btnExpExcel.Right + UiLayoutHelper.GapBotonesEstandar, 20)

        Dim x2 As Integer = xBarStart + (maxRowW - wRow2)
        btnGantt.Location = New Point(x2, 56)
        btn_Limpiar.Location = New Point(btnGantt.Right + UiLayoutHelper.GapBotonesEstandar, 56)
        btnSalirInfMp.Location = New Point(btn_Limpiar.Right + UiLayoutHelper.GapBotonesEstandar, 56)

        If chkSoloCicloGantt IsNot Nothing Then
            chkSoloCicloGantt.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            chkSoloCicloGantt.Location = New Point(Math.Max(xFiltroDinamico, x2), btnGantt.Bottom + 6)
            GrpFiltroInf.Height = Math.Max(128, Math.Max(GrpOpciones.Bottom, chkSoloCicloGantt.Bottom) + 10)
        Else
            GrpFiltroInf.Height = Math.Max(128, Math.Max(GrpOpciones.Bottom, btnGantt.Bottom) + 10)
        End If

        lblGrillaMp.Left = xDer
        grillaInfMant.Left = xDer
        grillaInfMant.Width = wDer
        lblCiclosMp.Left = xDer
        grillaDetalleCicloMp.Left = xDer
        grillaDetalleCicloMp.Width = wDer
        TabDetalleCicloMp.Left = xDer
        TabDetalleCicloMp.Width = wDer

        UiLayoutHelper.SepararVertical(GrpFiltroInf, lblGrillaMp, 8, False)
        UiLayoutHelper.SepararVertical(lblGrillaMp, grillaInfMant, 4, False)
        UiLayoutHelper.SepararVertical(grillaInfMant, lblCiclosMp, 8, False)
        UiLayoutHelper.SepararVertical(lblCiclosMp, grillaDetalleCicloMp, 4, False)
        UiLayoutHelper.SepararVertical(grillaDetalleCicloMp, TabDetalleCicloMp, 10, True)
        If Arbol2 IsNot Nothing Then
            TabDetalleCicloMp.Height = Math.Max(140, Arbol2.Bottom - TabDetalleCicloMp.Top)
        End If
    End Sub

    Private Sub ActualizarVisibilidadFiltros()
        Dim mostrarFechas As Boolean = opcFechas.Checked
        lblFechaIniInfMp.Visible = mostrarFechas
        f_ini_inf_mp.Visible = mostrarFechas
        f_ini_inf_mp.Enabled = mostrarFechas
        lblFechaFinInfMp.Visible = mostrarFechas
        f_fin_inf_mp.Visible = mostrarFechas
        f_fin_inf_mp.Enabled = mostrarFechas

        Dim mostrarTipo As Boolean = opcTipoMp.Checked
        lbltipoMpInf.Visible = mostrarTipo
        CmbTipoMp.Visible = mostrarTipo
        CmbTipoMp.Enabled = mostrarTipo

        Dim mostrarTareas As Boolean = opcfiltroTareas.Checked
        GrpFiltroTareas.Visible = mostrarTareas
        If chkSoloCicloGantt IsNot Nothing Then
            chkSoloCicloGantt.Visible = Not mostrarTareas
        End If
        If mostrarTareas AndAlso Not OpcTareasOk.Checked AndAlso Not OpcTareasPend.Checked Then
            OpcTareasOk.Checked = True
        End If
    End Sub

    Private Sub Arbol2_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles Arbol2.AfterSelect
        If Arbol2.SelectedNode Is Nothing Then Exit Sub
        id_nodo_select = Arbol2.SelectedNode.Name
        nodo_anterior2 = id_nodo_select
        Arbol2.SelectedNode.BackColor = Utilitarios.ColorSeleccion
        nombre_nodo_select = Arbol2.SelectedNode.Text

        If Not _cargandoFiltros AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
            EjecutarBusqueda(False)
        End If
    End Sub

    Private Sub opcFechas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles opcFechas.CheckedChanged
        If opcFechas.Checked Then
            ActualizarVisibilidadFiltros()
            If Not _cargandoFiltros AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
                EjecutarBusqueda(False)
            End If
        End If
    End Sub

    Private Sub FechasFiltro_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles f_ini_inf_mp.ValueChanged, f_fin_inf_mp.ValueChanged
        If Not _cargandoFiltros AndAlso opcFechas.Checked AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
            If f_ini_inf_mp.Value.Date <= f_fin_inf_mp.Value.Date Then
                EjecutarBusqueda(False)
            End If
        End If
    End Sub

    Private Sub opcTodos_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles opcTodos.CheckedChanged
        If opcTodos.Checked Then
            ActualizarVisibilidadFiltros()
            If Not _cargandoFiltros AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
                EjecutarBusqueda(False)
            End If
        End If
    End Sub

    Private Sub opcTipoMp_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles opcTipoMp.CheckedChanged
        If opcTipoMp.Checked Then
            ActualizarVisibilidadFiltros()
            If Not _cargandoFiltros AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
                EjecutarBusqueda(False)
            End If
        End If
    End Sub

    Private Sub CmbTipoMp_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CmbTipoMp.SelectedIndexChanged
        If Not _cargandoFiltros AndAlso opcTipoMp.Checked AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
            EjecutarBusqueda(False)
        End If
    End Sub

    Private Sub OpcTareasOk_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpcTareasOk.CheckedChanged
        If Not _cargandoFiltros AndAlso opcfiltroTareas.Checked AndAlso OpcTareasOk.Checked AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
            EjecutarBusqueda(False)
        End If
    End Sub

    Private Sub OpcTareasPend_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OpcTareasPend.CheckedChanged
        If Not _cargandoFiltros AndAlso opcfiltroTareas.Checked AndAlso OpcTareasPend.Checked AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
            EjecutarBusqueda(False)
        End If
    End Sub

    Private Sub btnBuscarMp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarMp.Click
        EjecutarBusqueda(True)
    End Sub

    Private Sub LimpiarDetalleCiclo()
        grillaTareasInfMp.DataSource = Nothing
        grillaTareasPendInfMp.DataSource = Nothing
        grillaPersonalInfMp.DataSource = Nothing
        grillaInsumosInfMp.DataSource = Nothing
    End Sub

    Private Sub LimpiarGrillasResultados()
        _ultimoIdMpCargado = ""
        grillaInfMant.DataSource = Nothing
        grillaDetalleCicloMp.DataSource = Nothing
        Utilitarios.QuitarColumnaSeleccionGantt(grillaDetalleCicloMp)
        LimpiarDetalleCiclo()
        btnGantt.Enabled = False
    End Sub

    Private Shared Sub VincularPrimeraTablaYDesacoplar(ByVal dst As DataSet, ByVal grilla As DataGridView, ByVal formatear As Action(Of DataGridView))
        If dst Is Nothing OrElse dst.Tables.Count = 0 OrElse grilla Is Nothing Then Exit Sub
        Dim dt As DataTable = dst.Tables(0)
        dst.Tables.Remove(dt)
        grilla.DataSource = dt
        If formatear IsNot Nothing Then formatear(grilla)
        Utilitarios.AjustarColumnasGrilla(grilla)
    End Sub

    Private Sub CargarGrillaMantenciones(ByVal dst As DataSet, ByVal formatoGrid As FormatoGrillas)
        VincularPrimeraTablaYDesacoplar(dst, grillaInfMant, Sub(g) formatoGrid.grillasMp(g))

        If grillaInfMant.RowCount > 0 Then
            grillaInfMant.ClearSelection()
            grillaInfMant.Rows(0).Selected = True
            If grillaInfMant.Columns.Count > 0 AndAlso grillaInfMant.Columns(0).Visible Then
                grillaInfMant.CurrentCell = grillaInfMant.Rows(0).Cells(0)
            End If
            CargarCiclosDeMpFila(0)
        Else
            _ultimoIdMpCargado = ""
            btnGantt.Enabled = False
        End If
    End Sub

    Private Sub CargarCiclosDeMpFila(ByVal rowIndex As Integer)
        If rowIndex < 0 OrElse rowIndex >= grillaInfMant.Rows.Count OrElse grillaInfMant.Rows(rowIndex).IsNewRow Then Exit Sub
        Dim valIdMp As Object = grillaInfMant.Rows(rowIndex).Cells(0).Value
        If valIdMp Is Nothing OrElse IsDBNull(valIdMp) OrElse String.IsNullOrWhiteSpace(valIdMp.ToString()) Then Exit Sub

        Dim idMpStr As String = valIdMp.ToString().Trim()
        If idMpStr <> _ultimoIdMpCargado Then
            LimpiarDetalleCiclo()
        End If
        _ultimoIdMpCargado = idMpStr

        Dim mant_prev As New MantPreventiva
        Dim formato_grid As New FormatoGrillas
        grillaDetalleCicloMp.SuspendLayout()
        Try
            Using DST As New DataSet()
                If opcFechas.Checked Then
                    mant_prev.InfCicloMpPorRango(idMpStr, f_ini_inf_mp.Value, f_fin_inf_mp.Value, DST)
                Else
                    mant_prev.InfCicloMp(idMpStr, DST)
                End If
                Utilitarios.QuitarColumnaSeleccionGantt(grillaDetalleCicloMp)
                If DST.Tables.Count > 0 AndAlso DST.Tables(0).Rows.Count > 0 Then
                    Dim dtCiclo As DataTable = DST.Tables(0)
                    DST.Tables.Remove(dtCiclo)
                    grillaDetalleCicloMp.DataSource = dtCiclo
                    formato_grid.grillasMp(grillaDetalleCicloMp)
                    Utilitarios.AjustarColumnasGrilla(grillaDetalleCicloMp)
                    Utilitarios.AsegurarColumnaSeleccionGantt(grillaDetalleCicloMp)
                Else
                    grillaDetalleCicloMp.DataSource = Nothing
                    LimpiarDetalleCiclo()
                End If
            End Using
            btnGantt.Enabled = (grillaDetalleCicloMp.RowCount > 0)
        Finally
            grillaDetalleCicloMp.ResumeLayout(False)
        End Try
    End Sub

    Private Sub EjecutarBusqueda(ByVal mostrarValidaciones As Boolean)
        If _buscando Then Exit Sub

        If String.IsNullOrEmpty(id_nodo_select) Then
            If mostrarValidaciones Then
                MsgBox("Debe seleccionar un ítem del árbol antes de buscar.", MsgBoxStyle.Exclamation, "Validación")
            End If
            Exit Sub
        End If

        If opcFechas.Checked AndAlso Not Utilitarios.ValidarRangoFechas(f_ini_inf_mp, f_fin_inf_mp) Then
            Exit Sub
        End If

        Dim mant_prev As New MantPreventiva
        Dim formato_grid As New FormatoGrillas
        Dim utilitario As New Utilitarios

        _buscando = True
        Cursor = Cursors.WaitCursor
        grillaInfMant.SuspendLayout()
        grillaDetalleCicloMp.SuspendLayout()
        grillaTareasInfMp.SuspendLayout()
        grillaTareasPendInfMp.SuspendLayout()
        Using DST As New DataSet()
            Try
                LimpiarGrillasResultados()

                If opcFechas.Checked Then
                    mant_prev.InfMpFechas(id_nodo_select, f_ini_inf_mp.Value, f_fin_inf_mp.Value, CmbTipoMp.Text, 1, DST)
                    CargarGrillaMantenciones(DST, formato_grid)
                ElseIf opcTipoMp.Checked Then
                    mant_prev.InfMpTipoMp(id_nodo_select, f_ini_inf_mp.Value, f_fin_inf_mp.Value, CmbTipoMp.Text, 2, DST)
                    CargarGrillaMantenciones(DST, formato_grid)
                ElseIf opcTodos.Checked Then
                    mant_prev.InfMpTodos(id_nodo_select, f_ini_inf_mp.Value, f_fin_inf_mp.Value, CmbTipoMp.Text, 3, DST)
                    CargarGrillaMantenciones(DST, formato_grid)
                ElseIf OpcTareasOk.Checked Then
                    mant_prev.InfSoloTareasMp("1", id_nodo_select, DST)
                    VincularPrimeraTablaYDesacoplar(DST, grillaTareasInfMp, Sub(g) formato_grid.grillasMp(g))
                    TabDetalleCicloMp.SelectedTab = TabDetalleCicloMp.TabPages(0)
                ElseIf OpcTareasPend.Checked Then
                    mant_prev.InfSoloTareasMp("2", id_nodo_select, DST)
                    VincularPrimeraTablaYDesacoplar(DST, grillaTareasPendInfMp, Sub(g)
                                                                                   formato_grid.grillasMp(g)
                                                                                   utilitario.numero_fila_grilla(g)
                                                                               End Sub)
                    TabDetalleCicloMp.SelectedTab = TabDetalleCicloMp.TabPages(1)
                End If
            Catch ex As Exception
                RegistroErrores.MostrarYRegistrar(ex, "Informe Mantención Preventiva (Buscar MP)", True, Me)
            Finally
                grillaTareasPendInfMp.ResumeLayout(False)
                grillaTareasInfMp.ResumeLayout(False)
                grillaDetalleCicloMp.ResumeLayout(False)
                grillaInfMant.ResumeLayout(False)
                Cursor = Cursors.Default
                _buscando = False
            End Try
        End Using
    End Sub

    Private Sub grillaInfMant_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles grillaInfMant.SelectionChanged
        If _buscando OrElse _cargandoFiltros OrElse grillaInfMant.CurrentRow Is Nothing Then Exit Sub
        If _timerSelMp IsNot Nothing Then
            _timerSelMp.Stop()
            _timerSelMp.Start()
        End If
    End Sub

    Private Sub TimerSelMp_Tick(ByVal sender As Object, ByVal e As EventArgs)
        If _timerSelMp IsNot Nothing Then _timerSelMp.Stop()
        If _buscando OrElse _cargandoFiltros OrElse grillaInfMant.CurrentRow Is Nothing Then Exit Sub
        Dim valIdMp As Object = grillaInfMant.CurrentRow.Cells(0).Value
        If valIdMp Is Nothing OrElse IsDBNull(valIdMp) Then Exit Sub
        Dim idMpStr As String = valIdMp.ToString().Trim()
        If String.IsNullOrEmpty(idMpStr) OrElse idMpStr = _ultimoIdMpCargado Then Exit Sub
        Try
            CargarCiclosDeMpFila(grillaInfMant.CurrentRow.Index)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Mantención Preventiva (Selección MP)", True, Me)
        End Try
    End Sub

    Private Sub grillaInfMant_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaInfMant.CellDoubleClick
        Try
            CargarCiclosDeMpFila(e.RowIndex)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Mantención Preventiva (Grilla Informe Mantención)", True, Me)
        End Try
    End Sub

    Private Sub grillaDetalleCicloMp_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaDetalleCicloMp.CellDoubleClick
        Dim mant_prev As New MantPreventiva
        Dim formato_grid As New FormatoGrillas
        Using DST2 As New DataSet(), DST3 As New DataSet(), DST4 As New DataSet(), DST5 As New DataSet()
            Try
                If e.RowIndex < 0 OrElse grillaDetalleCicloMp.Rows(e.RowIndex).IsNewRow Then Exit Sub
                If e.ColumnIndex >= 0 AndAlso grillaDetalleCicloMp.Columns(e.ColumnIndex).Name = "colSelGantt" Then Exit Sub
                Dim filaMp As DataGridViewRow = If(grillaInfMant.CurrentRow, If(grillaInfMant.SelectedRows.Count > 0, grillaInfMant.SelectedRows(0), Nothing))
                If filaMp Is Nothing Then Exit Sub
                Dim idMpObj As Object = filaMp.Cells(0).Value
                Dim idCicloObj As Object = grillaDetalleCicloMp.Rows(e.RowIndex).Cells(0).Value
                If idMpObj Is Nothing OrElse IsDBNull(idMpObj) OrElse idCicloObj Is Nothing OrElse IsDBNull(idCicloObj) Then Exit Sub
                Dim idMpStr As String = idMpObj.ToString()
                Dim idCicloStr As String = idCicloObj.ToString()

                TabDetalleCicloMp.SuspendLayout()
                mant_prev.InfTareasCicloMp(idMpStr, idCicloStr, id_nodo_select, DST2)
                mant_prev.InfTareasPendCicloMp(idMpStr, idCicloStr, id_nodo_select, DST5)
                mant_prev.InfPersonalCicloMp(idMpStr, idCicloStr, DST3)
                mant_prev.InfInsumosCicloMp(idMpStr, idCicloStr, DST4)

                VincularPrimeraTablaYDesacoplar(DST2, grillaTareasInfMp, Sub(g) formato_grid.grillasMp(g))
                VincularPrimeraTablaYDesacoplar(DST3, grillaPersonalInfMp, Sub(g) formato_grid.grillasMp(g))
                VincularPrimeraTablaYDesacoplar(DST4, grillaInsumosInfMp, Sub(g) formato_grid.grillasMp(g))
                VincularPrimeraTablaYDesacoplar(DST5, grillaTareasPendInfMp, Sub(g) formato_grid.grillasMp(g))
            Catch ex As Exception
                RegistroErrores.MostrarYRegistrar(ex, "Informe Mantención Preventiva (Grilla Detalle Ciclo MP)", True, Me)
            Finally
                TabDetalleCicloMp.ResumeLayout(False)
            End Try
        End Using
    End Sub

    Private Sub btnSalirInfMp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalirInfMp.Click
        Me.Close()
    End Sub

    Private Sub opcfiltroTareas_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles opcfiltroTareas.CheckedChanged
        If opcfiltroTareas.Checked Then
            ActualizarVisibilidadFiltros()
            LimpiarGrillasResultados()
            If Not _cargandoFiltros AndAlso Not String.IsNullOrEmpty(id_nodo_select) Then
                EjecutarBusqueda(False)
            End If
        End If
    End Sub

    Private Sub btnExpExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpExcel.Click
        Dim MP As New MantPreventiva
        If opcFechas.Checked AndAlso Not Utilitarios.ValidarRangoFechas(f_ini_inf_mp, f_fin_inf_mp) Then Exit Sub
        If opcfiltroTareas.Checked Then
            If OpcTareasPend.Checked Then
                MP.expInfMpExcelSoloPend(grillaTareasPendInfMp, nombre_nodo_select)
            ElseIf OpcTareasOk.Checked Then
                MP.expInfMpExcelSoloRealizadas(grillaTareasInfMp, nombre_nodo_select)
            Else
                MsgBox("Seleccione si desea exportar tareas realizadas o pendientes.", MsgBoxStyle.Exclamation, "Validación")
            End If
        Else
            If nombre_nodo_select = "" Or grillaInfMant.RowCount = 0 Or grillaDetalleCicloMp.RowCount = 0 Then
                MsgBox("Debe seleccionar un nodo y buscar la MP antes de exportar a Excel.", MsgBoxStyle.Critical, "Validación")
            Else
                MP.exportarInfMpExcel(grillaInfMant, grillaDetalleCicloMp, grillaTareasInfMp, grillaPersonalInfMp, grillaTareasPendInfMp, grillaInsumosInfMp, nombre_nodo_select)
            End If
        End If
    End Sub

    Private Sub btnGantt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGantt.Click
        If grillaDetalleCicloMp.RowCount = 0 Then
            MsgBox("Debe desplegar una mantención y los ciclos para generar la Carta Gantt.", MsgBoxStyle.Exclamation, "Validación")
        Else
            FrmCartaGantt.form = Me.Name
            FrmCartaGantt.item_gantt = nombre_nodo_select
            If FrmCartaGantt.Visible Then
                FrmCartaGantt.RecargarDesdeOrigen()
                FrmCartaGantt.BringToFront()
            Else
                FrmCartaGantt.Show()
            End If
        End If
    End Sub

    Private Sub btnExpPdf_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpPdf.Click
        Dim MP As New MantPreventiva
        If opcFechas.Checked AndAlso Not Utilitarios.ValidarRangoFechas(f_ini_inf_mp, f_fin_inf_mp) Then Exit Sub
        If opcfiltroTareas.Checked Then
            If OpcTareasPend.Checked Then
                MP.expInfMpPDFSoloPend(grillaTareasPendInfMp, nombre_nodo_select)
            ElseIf OpcTareasOk.Checked Then
                MP.expInfMpPDFSoloRealizadas(grillaTareasInfMp, nombre_nodo_select)
            Else
                MsgBox("Seleccione si desea exportar tareas realizadas o pendientes.", MsgBoxStyle.Exclamation, "Validación")
            End If
        Else
            If nombre_nodo_select = "" Or grillaInfMant.RowCount = 0 Or grillaDetalleCicloMp.RowCount = 0 Then
                MsgBox("Debe seleccionar un nodo y buscar la MP antes de exportar a PDF", MsgBoxStyle.Critical, "Validación")
            Else
                MP.exportarInfMpPDF(grillaInfMant, grillaDetalleCicloMp, grillaTareasInfMp, grillaPersonalInfMp, grillaTareasPendInfMp, grillaInsumosInfMp, nombre_nodo_select)
            End If
        End If
    End Sub

    Private Sub Arbol2_BeforeSelect(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewCancelEventArgs) Handles Arbol2.BeforeSelect
        Nodo.LimpiarResaltadoNodos(Arbol2.Nodes)
    End Sub

    Private Sub txtBuscarNodo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBuscarNodo.KeyUp
        If e.KeyCode = Keys.Enter Then e.SuppressKeyPress = True
        If _timerBuscarNodo IsNot Nothing Then _timerBuscarNodo.Stop()
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(Arbol2, txtBuscarNodo, e, id_nodo_select, nodo_anterior, 2)
        If Arbol2.SelectedNode IsNot Nothing Then
            nombre_nodo_select = Arbol2.SelectedNode.Text
        End If
    End Sub

    Private Sub txtBuscarNodo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBuscarNodo.TextChanged
        If _cargandoFiltros Then Exit Sub
        If _timerBuscarNodo IsNot Nothing Then
            _timerBuscarNodo.Stop()
            _timerBuscarNodo.Start()
        End If
    End Sub

    Private Sub TimerBuscarNodo_Tick(ByVal sender As Object, ByVal e As EventArgs)
        If _timerBuscarNodo IsNot Nothing Then _timerBuscarNodo.Stop()
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(Arbol2, txtBuscarNodo, Nothing, id_nodo_select, nodo_anterior, 2)
        If Arbol2.SelectedNode IsNot Nothing Then
            nombre_nodo_select = Arbol2.SelectedNode.Text
        End If
    End Sub

    Private Sub btn_Limpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_Limpiar.Click
        _cargandoFiltros = True
        Try
            If _timerBuscarNodo IsNot Nothing Then _timerBuscarNodo.Stop()
            If _timerSelMp IsNot Nothing Then _timerSelMp.Stop()
            LimpiarGrillasResultados()
            id_nodo_select = String.Empty
            nombre_nodo_select = String.Empty
            Arbol2.SelectedNode = Nothing
            Nodo.LimpiarResaltadoNodos(Arbol2.Nodes)
            txtBuscarNodo.Clear()
            Utilitarios.InicializarRangoPorDefecto(f_ini_inf_mp, f_fin_inf_mp)
        Finally
            _cargandoFiltros = False
        End Try
    End Sub

    Private Sub FrmInfMantPrev_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _timerBuscarNodo IsNot Nothing Then
            _timerBuscarNodo.Stop()
            _timerBuscarNodo.Dispose()
            _timerBuscarNodo = Nothing
        End If
        If _timerSelMp IsNot Nothing Then
            _timerSelMp.Stop()
            _timerSelMp.Dispose()
            _timerSelMp = Nothing
        End If
    End Sub
End Class
