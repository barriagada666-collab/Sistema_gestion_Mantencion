Public Class FrmInfMantPrevCiclosMaq
    Public id_nodo_mp_select As String = ""
    Public nodo_anterior As String = ""
    Public nodo_anterior2 As String = ""
    Private _cargando As Boolean = False
    Private _buscando As Boolean = False
    Private _timerBuscarNodo As Timer
    Private _timerFiltros As Timer

    Private Sub FrmInfMantPrevCiclosMaq_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoInformes, "Informe de Ciclos MP por Máquinas", Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        _cargando = True
        Dim nd As New Nodo
        Dim nodoRaiz As New TreeNode
        Dim mant_preventiva As New MantPreventiva
        Try
            If _timerBuscarNodo Is Nothing Then
                _timerBuscarNodo = New Timer() With {.Interval = 250}
                AddHandler _timerBuscarNodo.Tick, AddressOf TimerBuscarNodo_Tick
            End If
            If _timerFiltros Is Nothing Then
                _timerFiltros = New Timer() With {.Interval = 250}
                AddHandler _timerFiltros.Tick, AddressOf TimerFiltros_Tick
            End If

            Arbol7.BeginUpdate()
            nodoRaiz.Name = "1"
            nodoRaiz.Text = "Cambiaso Hnos. S.A.C."
            nd.CRG_NODO_HIJO(nodoRaiz)
            Arbol7.Nodes.Add(nodoRaiz)
            cmbTipoMpGantt.DropDownStyle = ComboBoxStyle.DropDownList
            mant_preventiva.CrgCmbTipoMpGantt(cmbTipoMpGantt)
            Utilitarios.InicializarRangoPorDefecto(fecha_ini_inf_mp, fecha_fin_inf_mp)
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutCiclosMaq()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Ciclos MP Varias Máquinas (Carga)", True, Me)
        Finally
            _cargando = False
            Arbol7.EndUpdate()
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmInfMantPrevCiclosMaq_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutCiclosMaq()
    End Sub

    Private Sub FrmInfMantPrevCiclosMaq_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutCiclosMaq()
        End If
    End Sub

    Private Sub AjustarLayoutCiclosMaq()
        If txtBuscarNodo7 IsNot Nothing AndAlso Arbol7 IsNot Nothing Then
            txtBuscarNodo7.Width = Arbol7.Width
            UiLayoutHelper.SepararVertical(txtBuscarNodo7, Arbol7, 6, True)
        End If

        Dim xDer As Integer = If(Arbol7 IsNot Nothing, Arbol7.Right + 14, 260)
        Dim wDer As Integer = Math.Max(660, Me.ClientSize.Width - xDer - 12)

        Panel2.Location = New Point(xDer, 24)
        Panel2.Size = New Size(Math.Max(Panel2.Width, cmbTipoMpGantt.Right + 14), Math.Max(Panel2.Height, Math.Max(fecha_fin_inf_mp.Bottom, cmbTipoMpGantt.Bottom) + 12))
        UiLayoutHelper.AjustarTituloSobrePanel(Label4, Panel2, 2)

        chkSoloCicloGantt.Location = New Point(Panel2.Right + 14, Panel2.Top + Math.Max(8, (Panel2.Height - chkSoloCicloGantt.Height) \ 2))

        UiLayoutHelper.ConfigurarBotonAccion(btnBuscarCiclos, "Buscar", My.Resources.Resources.icono_buscar1, UiLayoutHelper.AltoBotonEstandar, ToolTip1, "Buscar ciclos")
        UiLayoutHelper.ConfigurarBotonAccion(btnExpListado, "XLSX", My.Resources.Resources.icono_excel1, UiLayoutHelper.AltoBotonEstandar, ToolTip4, "Exportar listado de ciclos a XLSX")
        UiLayoutHelper.ConfigurarBotonAccion(btnExpPdfListado, "PDF", My.Resources.Resources.icono_pdf, UiLayoutHelper.AltoBotonEstandar, ToolTip4, "Exportar listado de ciclos a PDF")
        UiLayoutHelper.ConfigurarBotonAccion(btnExpGantt, "Carta Gantt", My.Resources.Resources.Ícono__Gantt, UiLayoutHelper.AltoBotonEstandar, ToolTip2, "Reporte y Gráfico Gantt")
        UiLayoutHelper.ConfigurarBotonAccion(btnSalirInfMp, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, ToolTip3, "Cerrar informe")

        Panel1.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        Panel1.Location = New Point(xDer, Panel2.Bottom + 24)
        UiLayoutHelper.DistribuirFilaBotones(Panel1, New Button() {btnBuscarCiclos, btnExpListado, btnExpPdfListado, btnExpGantt, btnSalirInfMp}, 8, 8, 8, UiLayoutHelper.AltoBotonEstandar, 10, 8, True)
        Panel1.Width = Math.Max(Panel1.Width, wDer)
        Label3.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        UiLayoutHelper.AjustarTituloSobrePanel(Label3, Panel1, 2)

        grillaCiclosMaquinas.Location = New Point(xDer, Panel1.Bottom + 10)
        grillaCiclosMaquinas.Width = wDer
        If Arbol7 IsNot Nothing Then
            grillaCiclosMaquinas.Height = Math.Max(140, Arbol7.Bottom - grillaCiclosMaquinas.Top)
        End If
    End Sub

    Private Sub FrmInfMantPrevCiclosMaq_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _timerBuscarNodo IsNot Nothing Then
            _timerBuscarNodo.Stop()
            _timerBuscarNodo.Dispose()
            _timerBuscarNodo = Nothing
        End If
        If _timerFiltros IsNot Nothing Then
            _timerFiltros.Stop()
            _timerFiltros.Dispose()
            _timerFiltros = Nothing
        End If
    End Sub

    Private Sub Arbol7_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles Arbol7.AfterSelect
        If Arbol7.SelectedNode Is Nothing Then Exit Sub
        id_nodo_mp_select = Arbol7.SelectedNode.Name
        nodo_anterior2 = id_nodo_mp_select
        Arbol7.SelectedNode.BackColor = Utilitarios.ColorSeleccion

        If Not _cargando AndAlso Not String.IsNullOrEmpty(id_nodo_mp_select) Then
            If fecha_ini_inf_mp.Value.Date <= fecha_fin_inf_mp.Value.Date Then
                EjecutarBusquedaCiclos(False)
            End If
        End If
    End Sub

    Private Sub Filtros_Changed(ByVal sender As Object, ByVal e As EventArgs) Handles cmbTipoMpGantt.SelectedIndexChanged, fecha_ini_inf_mp.ValueChanged, fecha_fin_inf_mp.ValueChanged
        If _cargando OrElse String.IsNullOrEmpty(id_nodo_mp_select) OrElse id_nodo_mp_select = "0" Then Exit Sub
        If _timerFiltros IsNot Nothing Then
            _timerFiltros.Stop()
            _timerFiltros.Start()
        End If
    End Sub

    Private Sub TimerFiltros_Tick(ByVal sender As Object, ByVal e As EventArgs)
        If _timerFiltros IsNot Nothing Then _timerFiltros.Stop()
        If _cargando OrElse String.IsNullOrEmpty(id_nodo_mp_select) OrElse id_nodo_mp_select = "0" Then Exit Sub
        If fecha_ini_inf_mp.Value.Date <= fecha_fin_inf_mp.Value.Date Then
            EjecutarBusquedaCiclos(False)
        End If
    End Sub

    Private Sub btnSalirInfMp_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalirInfMp.Click
        Me.Close()
    End Sub

    Private Sub btnBuscarCiclos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarCiclos.Click
        EjecutarBusquedaCiclos(True)
    End Sub

    Private Sub EjecutarBusquedaCiclos(ByVal mostrarValidaciones As Boolean)
        If _buscando Then Exit Sub
        If String.IsNullOrEmpty(id_nodo_mp_select) OrElse id_nodo_mp_select = "0" Then
            If mostrarValidaciones Then
                MsgBox("Debe elegir un ítem para buscar los ciclos.", MsgBoxStyle.Exclamation, "Validación")
            End If
            Exit Sub
        End If
        If Not Utilitarios.ValidarRangoFechas(fecha_ini_inf_mp, fecha_fin_inf_mp, mostrarValidaciones) Then
            Exit Sub
        End If

        Dim mant_prev As New MantPreventiva
        Dim formato_grid As New FormatoGrillas

        _buscando = True
        Cursor = Cursors.WaitCursor
        grillaCiclosMaquinas.SuspendLayout()
        Try
            Using DS_CICLOS As New DataSet()
                mant_prev.InfCiclosMaquinasMp(id_nodo_mp_select, fecha_ini_inf_mp.Value, fecha_fin_inf_mp.Value, cmbTipoMpGantt.Text, DS_CICLOS)
                Utilitarios.QuitarColumnaSeleccionGantt(grillaCiclosMaquinas)
                If DS_CICLOS.Tables.Count > 0 AndAlso DS_CICLOS.Tables(0).Rows.Count > 0 Then
                    Dim dtCiclos As DataTable = DS_CICLOS.Tables(0)
                    DS_CICLOS.Tables.Remove(dtCiclos)
                    grillaCiclosMaquinas.DataSource = dtCiclos
                    formato_grid.grillasMp(grillaCiclosMaquinas)
                    Utilitarios.AjustarColumnasGrilla(grillaCiclosMaquinas)
                    Utilitarios.AsegurarColumnaSeleccionGantt(grillaCiclosMaquinas)
                Else
                    grillaCiclosMaquinas.DataSource = Nothing
                    If mostrarValidaciones Then
                        MsgBox("No se encontraron ciclos para el período seleccionado.", MsgBoxStyle.Information, "Validación")
                    End If
                End If
            End Using
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Ciclos MP Varias Máquinas (Buscar Ciclos)", True, Me)
        Finally
            grillaCiclosMaquinas.ResumeLayout(False)
            Cursor = Cursors.Default
            _buscando = False
        End Try
    End Sub

    Private Sub btnExpGantt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpGantt.Click
        If grillaCiclosMaquinas.RowCount > 0 Then
            FrmCartaGantt.form = Me.Name
            If Arbol7.SelectedNode IsNot Nothing Then
                FrmCartaGantt.item_gantt = Arbol7.SelectedNode.Text
            End If
            If FrmCartaGantt.Visible Then
                FrmCartaGantt.RecargarDesdeOrigen()
                FrmCartaGantt.BringToFront()
            Else
                FrmCartaGantt.Show()
            End If
        Else
            MsgBox("Debe desplegar ciclos antes de exportar al Informe Gantt.", MsgBoxStyle.Exclamation, "Validación")
        End If

    End Sub

    Private Sub Arbol7_BeforeSelect(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewCancelEventArgs) Handles Arbol7.BeforeSelect
        Nodo.LimpiarResaltadoNodos(Arbol7.Nodes)
    End Sub

    Private Sub txtBuscarNodo7_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBuscarNodo7.KeyUp
        If e.KeyCode = Keys.Enter Then e.SuppressKeyPress = True
        If _timerBuscarNodo IsNot Nothing Then _timerBuscarNodo.Stop()
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(Arbol7, txtBuscarNodo7, e, id_nodo_mp_select, nodo_anterior, 2)
    End Sub

    Private Sub txtBuscarNodo7_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBuscarNodo7.TextChanged
        If _cargando Then Exit Sub
        If _timerBuscarNodo IsNot Nothing Then
            _timerBuscarNodo.Stop()
            _timerBuscarNodo.Start()
        End If
    End Sub

    Private Sub TimerBuscarNodo_Tick(ByVal sender As Object, ByVal e As EventArgs)
        If _timerBuscarNodo IsNot Nothing Then _timerBuscarNodo.Stop()
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(Arbol7, txtBuscarNodo7, Nothing, id_nodo_mp_select, nodo_anterior, 2)
    End Sub

    Private Sub btnExpListado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpListado.Click
        Dim informe As New Informes

        Try
            If grillaCiclosMaquinas.RowCount = 0 Then
                MsgBox("Debe realizar una búsqueda antes de exportar.", MsgBoxStyle.Exclamation, "Validación")
            ElseIf Not Utilitarios.ValidarRangoFechas(fecha_ini_inf_mp, fecha_fin_inf_mp) Then
                Exit Sub
            Else
                informe.expInfListadoCiclo(grillaCiclosMaquinas, fecha_ini_inf_mp.Value, fecha_fin_inf_mp.Value)
            End If

        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Informe Ciclos MP Varias Máquinas (Exportar Listado)", True, Me)
        End Try
    End Sub

    Private Sub btnExpPdfListado_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExpPdfListado.Click
        If grillaCiclosMaquinas.RowCount = 0 Then
            MsgBox("Debe realizar una búsqueda antes de exportar a PDF.", MsgBoxStyle.Exclamation, "Validación")
            Exit Sub
        End If
        If Not Utilitarios.ValidarRangoFechas(fecha_ini_inf_mp, fecha_fin_inf_mp) Then Exit Sub

        Dim itemNombre As String = If(Arbol7.SelectedNode IsNot Nothing, Arbol7.SelectedNode.Text, "Ciclos MP")
        Dim rutaPdf As String = Utilitarios.SolicitarRutaGuardadoPdf("Listado_Ciclos_MP_" & itemNombre)
        If String.IsNullOrEmpty(rutaPdf) Then Exit Sub

        Dim subtitulo As String = String.Format("Ítem: {0}   |   Período: {1} al {2}   |   Tipo: {3}",
                                                itemNombre,
                                                fecha_ini_inf_mp.Value.ToString("dd-MM-yyyy"),
                                                fecha_fin_inf_mp.Value.ToString("dd-MM-yyyy"),
                                                cmbTipoMpGantt.Text)
        Dim informe As New Informes
        informe.expInfListadoCicloPDF(grillaCiclosMaquinas, fecha_ini_inf_mp.Value, fecha_fin_inf_mp.Value, itemNombre, cmbTipoMpGantt.Text, rutaPdf)
    End Sub
End Class
