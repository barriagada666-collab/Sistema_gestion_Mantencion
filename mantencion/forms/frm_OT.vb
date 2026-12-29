Imports Microsoft.Data.SqlClient
Public Class frm_OT
    Dim utilitario As New Utilitarios
    Public id_nodo_ot_select As String
    Public nodo_anterior As String = ""
    Public nodo_anterior2 As String = ""
    Public DST_ARBOL As New DataSet
    Public DSPOT As New DataSet
    Public DSIOT As New DataSet
    Public DSOEXOT As New DataSet
    Public form_limpio As Boolean = False
    Public ot_cargada_actual As String = ""
    Private _cargandoOt As Boolean = False
    Private _tabMaquinasOt As TabPage
    Private _tabDetencionesOt As TabPage
    Private _grillaMaquinasOt As DataGridView
    Private _grillaDetencionesOt As DataGridView
    Private _dtpDetIni As DateTimePicker
    Private _dtpDetFin As DateTimePicker
    Private _txtDetMotivo As TextBox

    Public Sub New()
        InitializeComponent()
        InicializarTabsMultiMaquinaYDetenciones()
    End Sub

    Private Sub InicializarTabsMultiMaquinaYDetenciones()
        _tabMaquinasOt = New TabPage() With {.Name = "tabMaquinasOt", .Text = "Máquinas Asociadas", .UseVisualStyleBackColor = True}
        Dim lblMaqTip As New Label() With {.Text = "Seleccione una máquina en el árbol izquierdo y presione '+' (Agregar) para asociar múltiples equipos a esta OT.", .AutoSize = True, .Location = New Point(6, 6)}
        _grillaMaquinasOt = New DataGridView() With {
            .Name = "grillaMaquinasOt",
            .Location = New Point(4, 28),
            .Size = New Size(478, 134),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }
        _grillaMaquinasOt.Columns.Add("colMaqId", "ID Nodo")
        _grillaMaquinasOt.Columns.Add("colMaqNombre", "Máquina / Equipo")
        _grillaMaquinasOt.Columns.Add("colMaqObs", "Observación")
        _grillaMaquinasOt.Columns(0).ReadOnly = True
        _grillaMaquinasOt.Columns(0).Width = 70
        _grillaMaquinasOt.Columns(1).ReadOnly = True
        _grillaMaquinasOt.Columns(1).Width = 220
        _grillaMaquinasOt.Columns(2).Width = 170
        _tabMaquinasOt.Controls.AddRange(New Control() {lblMaqTip, _grillaMaquinasOt})

        _tabDetencionesOt = New TabPage() With {.Name = "tabDetencionesOt", .Text = "Detenciones", .UseVisualStyleBackColor = True}
        Dim lblD1 As New Label() With {.Text = "Inicio:", .AutoSize = True, .Location = New Point(6, 8)}
        _dtpDetIni = New DateTimePicker() With {.Name = "dtpDetIni", .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd-MM-yyyy HH:mm", .Location = New Point(46, 4), .Size = New Size(124, 21)}
        Dim lblD2 As New Label() With {.Text = "Fin:", .AutoSize = True, .Location = New Point(176, 8)}
        _dtpDetFin = New DateTimePicker() With {.Name = "dtpDetFin", .Format = DateTimePickerFormat.Custom, .CustomFormat = "dd-MM-yyyy HH:mm", .Location = New Point(204, 4), .Size = New Size(124, 21)}
        _txtDetMotivo = New TextBox() With {.Name = "txtDetMotivo", .Location = New Point(334, 4), .Size = New Size(148, 21), .MaxLength = 150, .PlaceholderText = "Motivo de detención..."}
        _grillaDetencionesOt = New DataGridView() With {
            .Name = "grillaDetencionesOt",
            .Location = New Point(4, 30),
            .Size = New Size(478, 132),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }
        _grillaDetencionesOt.Columns.Add("colDetIdNodo", "ID Nodo")
        _grillaDetencionesOt.Columns.Add("colDetMaquina", "Máquina")
        _grillaDetencionesOt.Columns.Add("colDetIni", "Inicio")
        _grillaDetencionesOt.Columns.Add("colDetFin", "Fin")
        _grillaDetencionesOt.Columns.Add("colDetHrs", "Horas")
        _grillaDetencionesOt.Columns.Add("colDetMotivo", "Motivo")
        _grillaDetencionesOt.Columns(0).Width = 55
        _grillaDetencionesOt.Columns(1).Width = 115
        _grillaDetencionesOt.Columns(2).Width = 98
        _grillaDetencionesOt.Columns(3).Width = 98
        _grillaDetencionesOt.Columns(4).Width = 50
        _grillaDetencionesOt.Columns(5).Width = 100
        _tabDetencionesOt.Controls.AddRange(New Control() {lblD1, _dtpDetIni, lblD2, _dtpDetFin, _txtDetMotivo, _grillaDetencionesOt})

        TabOt.TabPages.Add(_tabMaquinasOt)
        TabOt.TabPages.Add(_tabDetencionesOt)
    End Sub

    Public Sub LimpiarMaquinasYDetencionesUi()
        If _grillaMaquinasOt IsNot Nothing Then _grillaMaquinasOt.Rows.Clear()
        If _grillaDetencionesOt IsNot Nothing Then _grillaDetencionesOt.Rows.Clear()
        If _txtDetMotivo IsNot Nothing Then _txtDetMotivo.Clear()
    End Sub

    Public Function RecolectarNodosAdicionalesOt() As List(Of OT.OtNodoItem)
        Dim lista As New List(Of OT.OtNodoItem)()
        If _grillaMaquinasOt Is Nothing Then Return lista
        For Each row As DataGridViewRow In _grillaMaquinasOt.Rows
            If row.IsNewRow Then Continue For
            Dim idN As Integer = Utilitarios.SafeInt(CeldaStr(row, 0), 0)
            If idN > 0 Then
                lista.Add(New OT.OtNodoItem() With {
                    .IdNodo = idN,
                    .DescNodo = CeldaStr(row, 1),
                    .EsPrincipal = False,
                    .Observacion = CeldaStr(row, 2)
                })
            End If
        Next
        Return lista
    End Function

    Public Function RecolectarDetencionesOt() As List(Of OT.OtDetencionItem)
        Dim lista As New List(Of OT.OtDetencionItem)()
        If _grillaDetencionesOt Is Nothing Then Return lista
        For Each row As DataGridViewRow In _grillaDetencionesOt.Rows
            If row.IsNewRow Then Continue For
            Dim idN As Integer = Utilitarios.SafeInt(CeldaStr(row, 0), 0)
            Dim fIni As DateTime = Utilitarios.ObtenerFechaSegura(CeldaStr(row, 2))
            Dim fFin As DateTime = Utilitarios.ObtenerFechaSegura(CeldaStr(row, 3), fIni)
            Dim hrs As Double = Utilitarios.SafeDouble(CeldaStr(row, 4), 0.0R)
            If idN > 0 Then
                lista.Add(New OT.OtDetencionItem() With {
                    .IdNodo = idN,
                    .DescNodo = CeldaStr(row, 1),
                    .FechaInicio = fIni,
                    .FechaFin = fFin,
                    .DuracionHoras = hrs,
                    .Motivo = CeldaStr(row, 5)
                })
            End If
        Next
        Return lista
    End Function

    Private Function CeldaStr(ByVal row As DataGridViewRow, ByVal colIndex As Integer) As String
        If row Is Nothing OrElse colIndex < 0 OrElse colIndex >= row.Cells.Count Then Return ""
        Dim val = row.Cells(colIndex).Value
        If val Is Nothing OrElse IsDBNull(val) Then Return ""
        Return val.ToString().Trim()
    End Function

    Private Shared Function ValorComboStr(ByVal cmb As ComboBox) As String
        If cmb Is Nothing OrElse cmb.SelectedValue Is Nothing OrElse TypeOf cmb.SelectedValue Is DataRowView Then
            Return String.Empty
        End If
        Return cmb.SelectedValue.ToString()
    End Function

    Private Sub frm_OT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            Dim nd As New Nodo
            Dim nodoRaiz As New TreeNode
            Dim Cargo As New Cargo
            Dim OT As New OT
            Dim falla As New ModoFalla
            Dim sintoma As New Sintoma

            Cargo.crgTipoInter(cmb_Tipo_Det)
            sintoma.crgCmbSintoma(cmbSintoma)
            nodoRaiz.Name = "1"
            nodoRaiz.Text = "Cambiaso Hnos. S.A.C."
            nd.CRG_NODO_HIJO(nodoRaiz)
            arbol3.BeginUpdate()
            arbol3.Nodes.Clear()
            arbol3.Nodes.Add(nodoRaiz)
            arbol3.EndUpdate()
            OT.CrgCmbDetencion(cmb_det)
            OT.autocompletar_personal(txtRecibidoPor, txtSolicitadoPor, txtCerradoPor)
            falla.crgTipoFalla(cmb_Tipo_trab)
            falla.crgModoFalla(cmbFalla)
            PanFechaCierreOt.Enabled = False
            cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(0))
            cmbEstadoOt.Enabled = False
            btn_guardar.Enabled = Usuario.PermisoGuardarOt
            btn_eliminar.Enabled = Usuario.PermisoEliminarOt
            ToolTip1.SetToolTip(btnAgrfilaOt, "Agregar fila en la pestaña actual")
            ToolTip1.SetToolTip(btnDelFilaOt, "Eliminar fila seleccionada en la pestaña actual")
            tipo_turno()
            Utilitarios.AplicarTemaModerno(Me)
            UiLayoutHelper.ConfigurarMicroBotonIcono(btn_buscar_per, 30, 30, My.Resources.Resources.icono_buscar1, ToolTip1, "Buscar y agregar personal")
            UiLayoutHelper.ConfigurarMicroBotonIcono(btnAgrfilaOt, 28, 28, My.Resources.Resources.add, ToolTip1, "Agregar fila en la pestaña actual")
            UiLayoutHelper.ConfigurarMicroBotonIcono(btnDelFilaOt, 28, 28, My.Resources.Resources.eliminar, ToolTip1, "Eliminar fila seleccionada en la pestaña actual")
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Function RecolectarPersonalOt() As List(Of OT.OtPersonalItem)
        Dim lista As New List(Of OT.OtPersonalItem)()
        For i As Integer = 0 To grillaPersonalOt.RowCount - 1
            Dim row = grillaPersonalOt.Rows(i)
            If row.IsNewRow Then Continue For
            Dim rutPer As String = CeldaStr(row, 0)
            If Not String.IsNullOrEmpty(rutPer) Then
                lista.Add(New OT.OtPersonalItem() With {.Rut = rutPer, .Observacion = CeldaStr(row, 2)})
            End If
        Next
        Return lista
    End Function

    Private Function RecolectarInsumosOt() As List(Of OT.OtInsumoItem)
        Dim lista As New List(Of OT.OtInsumoItem)()
        For i As Integer = 0 To grillaInsumosOt.RowCount - 1
            Dim row = grillaInsumosOt.Rows(i)
            If row.IsNewRow Then Continue For
            Dim codIns As String = CeldaStr(row, 0)
            If Not String.IsNullOrEmpty(codIns) Then
                lista.Add(New OT.OtInsumoItem() With {.IdInsumo = codIns, .Cantidad = CeldaStr(row, 3), .UnidadMedida = CeldaStr(row, 4)})
            End If
        Next
        Return lista
    End Function

    Private Function RecolectarExternasOt() As List(Of OT.OtExternaItem)
        Dim lista As New List(Of OT.OtExternaItem)()
        For i As Integer = 0 To grillaOtExternas.RowCount - 1
            Dim row = grillaOtExternas.Rows(i)
            If row.IsNewRow Then Continue For
            Dim codExt As String = CeldaStr(row, 0)
            If Not String.IsNullOrEmpty(codExt) Then
                lista.Add(New OT.OtExternaItem() With {.NumOtExterna = codExt, .Observacion = CeldaStr(row, 1)})
            End If
        Next
        Return lista
    End Function

    Private Sub CargarGrillasHijasOt(ByVal otSvc As OT)
        Dim formato_grid As New FormatoGrillas

        If DSPOT.Tables.Count = 0 Then
            grillaPersonalOt.Columns.Clear()
            otSvc.CrgPersonalOt(txtNot.Text, DSPOT)
            If DSPOT.Tables.Count > 0 Then
                grillaPersonalOt.DataSource = DSPOT.Tables(0)
                formato_grid.grillasOT(grillaPersonalOt)
            End If
        End If

        If DSIOT.Tables.Count = 0 Then
            otSvc.CrgInsumosOt(txtNot.Text, DSIOT)
            If DSIOT.Tables.Count > 0 AndAlso DSIOT.Tables(0).Rows.Count > 0 Then
                Dim j As Integer = 0
                For i = 0 To DSIOT.Tables(0).Rows.Count - 1
                    grillaInsumosOt.Rows.Add()
                    grillaInsumosOt.Rows(j).Cells(0).Value = DSIOT.Tables(0).Rows(i).Item(0).ToString
                    grillaInsumosOt.Rows(j).Cells(1).Value = DSIOT.Tables(0).Rows(i).Item(1).ToString
                    grillaInsumosOt.Rows(j).Cells(2).Value = DSIOT.Tables(0).Rows(i).Item(2).ToString
                    grillaInsumosOt.Rows(j).Cells(3).Value = DSIOT.Tables(0).Rows(i).Item(3).ToString
                    grillaInsumosOt.Rows(j).Cells(4).Value = DSIOT.Tables(0).Rows(i).Item(4).ToString
                    grillaInsumosOt.Rows(j).Cells(5).Value = DSIOT.Tables(0).Rows(i).Item(5).ToString
                    j = j + 1
                Next
            End If
            formato_grid.grillasOT(grillaInsumosOt)
        End If

        If DSOEXOT.Tables.Count = 0 Then
            otSvc.CrgOtExterna(txtNot.Text, DSOEXOT)
            grillaOtExternas.Columns.Clear()
            If DSOEXOT.Tables.Count > 0 Then
                grillaOtExternas.DataSource = DSOEXOT.Tables(0)
                formato_grid.grillasOT(grillaOtExternas)
            End If
        End If

        LimpiarMaquinasYDetencionesUi()
        Dim dtMaq As DataTable = otSvc.CrgNodosAdicionalesOt(txtNot.Text)
        If dtMaq IsNot Nothing AndAlso dtMaq.Rows.Count > 0 AndAlso _grillaMaquinasOt IsNot Nothing Then
            For Each r As DataRow In dtMaq.Rows
                Dim esPrin As Boolean = (Not IsDBNull(r("Principal")) AndAlso Convert.ToBoolean(r("Principal")))
                If Not esPrin Then
                    _grillaMaquinasOt.Rows.Add(r("ID Nodo"), r("Máquina / Equipo"), r("Observación"))
                End If
            Next
        End If

        Dim dtDet As DataTable = otSvc.CrgDetencionesOt(txtNot.Text)
        If dtDet IsNot Nothing AndAlso dtDet.Rows.Count > 0 AndAlso _grillaDetencionesOt IsNot Nothing Then
            For Each r As DataRow In dtDet.Rows
                Dim fIni As DateTime = Utilitarios.ObtenerFechaSegura(r("Inicio"))
                Dim fFin As DateTime = Utilitarios.ObtenerFechaSegura(r("Fin"), fIni)
                _grillaDetencionesOt.Rows.Add(r("ID Nodo"), r("Máquina"), fIni.ToString("dd-MM-yyyy HH:mm"), fFin.ToString("dd-MM-yyyy HH:mm"), Utilitarios.SafeDouble(r("Duración (Hrs)"), 0.0R).ToString("0.00"), Convert.ToString(r("Motivo")).Trim())
            Next
        End If
    End Sub

    Private Sub btn_guardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar.Click
        If Not Usuario.PermisoGuardarOt Then
            MessageBox.Show(Me, "No posee permisos para ingresar o modificar órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            If grillaPersonalOt.IsCurrentCellInEditMode Then grillaPersonalOt.EndEdit()
            If grillaInsumosOt.IsCurrentCellInEditMode Then grillaInsumosOt.EndEdit()
            If grillaOtExternas.IsCurrentCellInEditMode Then grillaOtExternas.EndEdit()

            Dim cod_resp As Integer = 0
            Dim resp As String = ""
            Dim OT As New OT
            Dim esCerrada As Boolean = chkOtCierre.Checked
            Dim msgValid As String = If(esCerrada, OT.validarOtCerrada(), OT.validarOtAbierta())

            If Not String.IsNullOrEmpty(msgValid) Then
                MsgBox(msgValid, MsgBoxStyle.Exclamation, "Validación")
                Exit Sub
            End If

            Dim existe_ot As String = OT.BuscarNumOt(txtNot.Text)
            Dim esNuevo As Boolean = String.IsNullOrEmpty(existe_ot)

            If esNuevo AndAlso Not Usuario.PermisoIngresarOt Then
                MessageBox.Show(Me, "No posee permisos para ingresar nuevas órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If Not esNuevo AndAlso Not Usuario.PermisoModificarOt Then
                MessageBox.Show(Me, "No posee permisos para modificar órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim estado_ot As String = "abierta"
            If esCerrada Then
                If cmbEstadoOt.Text = "CERRADA" Then
                    estado_ot = "cerrada"
                ElseIf cmbEstadoOt.Text = "NULA" Then
                    If Not Usuario.PermisoAnularOt AndAlso Not Usuario.EsAdministrador Then
                        MessageBox.Show(Me, "No posee permisos para anular órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                    If MsgBox("¿Está seguro de anular la OT " & txtNot.Text.Trim() & "?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Anular Orden de Trabajo") <> MsgBoxResult.Yes Then
                        Exit Sub
                    End If
                    estado_ot = "nula"
                Else
                    MsgBox("Opción inválida: debe seleccionar el estado 'CERRADA' o 'NULA'.", MsgBoxStyle.Exclamation, "Validación")
                    Exit Sub
                End If
            End If

            Dim mant_interna As Boolean = chkOtMpInterna.Checked
            OT.GuardarOtCompleta(esNuevo, esCerrada, txtNot.Text, id_nodo_ot_select, ValorComboStr(cmbSintoma), ValorComboStr(cmbFalla),
                                 dt_fecha_rec.Value, dt_hr_rec.Value, dt_fecha_ini.Value, dt_hr_ini.Value,
                                 dt_fecha_ter.Value, dt_hr_ter.Value, dt_fecha_cierre.Value, dt_hr_cierre.Value,
                                 txtDuracionOt.Text, ValorComboStr(cmb_Tipo_Det), cmb_det.Text, text_des_falla.Text, txtDescTrab.Text,
                                 txtSolicitadoPor.Text, txtRecibidoPor.Text, txtCerradoPor.Text, ValorComboStr(cmb_Tipo_trab),
                                 Usuario.ObtenerSesionActualSegura(), estado_ot, mant_interna,
                                 RecolectarPersonalOt(), RecolectarInsumosOt(), RecolectarExternasOt(), cod_resp, resp,
                                 RecolectarNodosAdicionalesOt(), RecolectarDetencionesOt())

            If cod_resp = 1 Then
                MsgBox(resp, MsgBoxStyle.Information, "Validación")
                OT.LimpiarFrmOt()
            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                MsgBox(resp, MsgBoxStyle.Critical, "Validación")
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Guardar Orden de Trabajo", True, Me)
        End Try
    End Sub

    Private Sub dt_hr_rec_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_hr_rec.ValueChanged
        tipo_turno()
        If _cargandoOt Then Exit Sub
        dt_hr_ini.Value = dt_hr_rec.Value
    End Sub

    Private Sub tipo_turno()
        Dim totalMinutos As Integer = dt_hr_rec.Value.Hour * 60 + dt_hr_rec.Value.Minute
        If totalMinutos >= 15 * 60 Then
            text_turno.Text = "TT"
        ElseIf totalMinutos >= 7 * 60 + 30 Then
            text_turno.Text = "TM"
        Else
            text_turno.Text = "TN"
        End If
    End Sub

    Private Sub CalcularDuracionOt()
        Dim f_inicio As DateTime = dt_fecha_ini.Value.Date.Add(New TimeSpan(dt_hr_ini.Value.Hour, dt_hr_ini.Value.Minute, 0))
        Dim f_termino As DateTime = dt_fecha_ter.Value.Date.Add(New TimeSpan(dt_hr_ter.Value.Hour, dt_hr_ter.Value.Minute, 0))
        Dim horas As Double = Math.Max(0.0R, (f_termino - f_inicio).TotalHours)
        txtDuracionOt.Text = horas.ToString("0.0")
    End Sub

    Private Sub text_not_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNot.KeyPress
        utilitario.solonumeros(e)
    End Sub

    Private Sub btn_limpiar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_limpiar.Click
        Dim OT As New OT
        OT.LimpiarFrmOt()
    End Sub

    Private Sub btn_salir_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_salir.Click
        Me.Close()
    End Sub

    Private Sub arbol3_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles arbol3.AfterSelect
        If arbol3.SelectedNode Is Nothing Then Exit Sub
        id_nodo_ot_select = arbol3.SelectedNode.Name
        nodo_anterior2 = id_nodo_ot_select
        arbol3.SelectedNode.BackColor = Utilitarios.ColorSeleccion
    End Sub

    Private Sub txtBuscarNodo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBuscarNodo.KeyUp
        If e.KeyCode = Keys.Enter Then e.SuppressKeyPress = True
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol3, txtBuscarNodo, e, id_nodo_ot_select, nodo_anterior, 2)
    End Sub

    Private Sub txtBuscarNodo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBuscarNodo.TextChanged
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol3, txtBuscarNodo, Nothing, id_nodo_ot_select, nodo_anterior, 2)
    End Sub

    Private Sub chkOtCierre_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOtCierre.CheckedChanged
        If chkOtCierre.Checked Then
            PanFechaCierreOt.Enabled = True
            Dim OT As New OT
            OT.autocompletar_personal(txtCerradoPor)
            cmbEstadoOt.Enabled = True
            If Not _cargandoOt AndAlso cmbEstadoOt.Items.Count > 1 Then
                cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(1))
            End If
        Else
            PanFechaCierreOt.Enabled = False
            If cmbEstadoOt.Items.Count > 0 Then
                cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(0))
            End If
            cmbEstadoOt.Enabled = False
        End If
    End Sub

    Private Sub dt_hr_ter_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_hr_ter.ValueChanged
        If _cargandoOt Then Exit Sub
        CalcularDuracionOt()
        dt_hr_cierre.Value = dt_hr_ter.Value
    End Sub

    Private Sub btnAgrfilaOt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAgrfilaOt.Click
        Try
            If TabOt.SelectedTab Is Nothing Then Exit Sub
            Select Case TabOt.SelectedTab.Text
                Case "Personal"
                    If DSPOT.Tables.Count > 0 Then
                        Dim fila As DataRow = DSPOT.Tables(0).NewRow()
                        DSPOT.Tables(0).Rows.Add(fila)
                    Else
                        grillaPersonalOt.Rows.Add()
                    End If

                Case "Insumos, Repuestos"
                    grillaInsumosOt.Rows.Add()

                Case "OT Externas"
                    If DSOEXOT.Tables.Count > 0 Then
                        Dim fila As DataRow = DSOEXOT.Tables(0).NewRow
                        DSOEXOT.Tables(0).Rows.Add(fila)
                    Else
                        grillaOtExternas.Rows.Add()
                    End If

                Case "Máquinas Asociadas"
                    If arbol3.SelectedNode Is Nothing OrElse String.IsNullOrWhiteSpace(id_nodo_ot_select) Then
                        MsgBox("Seleccione una máquina o componente adicional en el árbol izquierdo antes de agregar.", MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If
                    Dim idAdd As Integer = Utilitarios.SafeInt(id_nodo_ot_select, 0)
                    If idAdd <= 1 Then
                        MsgBox("Seleccione una máquina válida distinta del nodo raíz.", MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If
                    For Each r As DataGridViewRow In _grillaMaquinasOt.Rows
                        If Utilitarios.SafeInt(CeldaStr(r, 0), 0) = idAdd Then
                            MsgBox("La máquina '" & arbol3.SelectedNode.Text & "' ya se encuentra asociada.", MsgBoxStyle.Information, "Validación")
                            Exit Sub
                        End If
                    Next
                    _grillaMaquinasOt.Rows.Add(idAdd.ToString(), arbol3.SelectedNode.Text, "")

                Case "Detenciones"
                    If arbol3.SelectedNode Is Nothing OrElse String.IsNullOrWhiteSpace(id_nodo_ot_select) Then
                        MsgBox("Seleccione la máquina en el árbol izquierdo para registrar el intervalo de detención.", MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If
                    Dim idDetNode As Integer = Utilitarios.SafeInt(id_nodo_ot_select, 0)
                    Dim fIni As DateTime = _dtpDetIni.Value
                    Dim fFin As DateTime = _dtpDetFin.Value
                    If fFin <= fIni Then
                        MsgBox("La fecha/hora de término de la detención debe ser posterior al inicio.", MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If
                    Dim candidato = RecolectarDetencionesOt()
                    Dim hrsSolo As Double = Math.Round((fFin - fIni).TotalHours, 2)
                    candidato.Add(New OT.OtDetencionItem() With {
                        .IdNodo = idDetNode,
                        .DescNodo = arbol3.SelectedNode.Text,
                        .FechaInicio = fIni,
                        .FechaFin = fFin,
                        .DuracionHoras = hrsSolo,
                        .Motivo = _txtDetMotivo.Text.Trim()
                    })
                    Dim totalNetas As Double = 0.0R
                    Dim errDet As String = String.Empty
                    If Not OT.ValidarYCalcularDetenciones(candidato, totalNetas, errDet) Then
                        MsgBox(errDet, MsgBoxStyle.Exclamation, "Solapamiento de Detenciones")
                        Exit Sub
                    End If
                    _grillaDetencionesOt.Rows.Add(idDetNode.ToString(), arbol3.SelectedNode.Text, fIni.ToString("dd-MM-yyyy HH:mm"), fFin.ToString("dd-MM-yyyy HH:mm"), hrsSolo.ToString("0.00"), _txtDetMotivo.Text.Trim())
                    _txtDetMotivo.Clear()
                    cmb_det.Text = "SI"
                    txtDuracionOt.Text = totalNetas.ToString("0.0")
            End Select
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Órdenes de Trabajo (Agregar Fila OT)", True, Me)
        End Try
    End Sub

    Private Sub grillaPersonalOt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grillaPersonalOt.KeyDown
        If grillaPersonalOt.CurrentCell IsNot Nothing AndAlso grillaPersonalOt.CurrentCell.ColumnIndex = 1 Then
            If e.KeyCode = Keys.Enter Then
                FrmBuscarPersonal.nombre_form = "frm_OT"
                FrmBuscarPersonal.ShowDialog(Me)
            End If
        End If
    End Sub

    Public Function CargarOrdenTrabajoExistente(ByVal numOtTexto As String, Optional ByVal solicitarConfirmacion As Boolean = False) As Boolean
        Dim numOtActual As String = If(numOtTexto, String.Empty).Trim()
        If String.IsNullOrEmpty(numOtActual) Then
            ot_cargada_actual = ""
            Return False
        End If

        Dim numOtInt As Integer = 0
        If Not Utilitarios.TrySafeInt(numOtActual, numOtInt) OrElse numOtInt <= 0 Then
            Return False
        End If
        numOtActual = numOtInt.ToString()

        Try
            Dim OT As New OT
            Dim DST_OT As New DataSet
            Dim id_nodo As String = ""
            Dim fecha_inicio As DateTime

            If solicitarConfirmacion Then
                Dim resp_num_ot As String = OT.BuscarNumOt(numOtActual)
                If String.IsNullOrEmpty(resp_num_ot) Then
                    ot_cargada_actual = ""
                    Return False
                End If
                If MsgBox(resp_num_ot & Environment.NewLine & "¿Desea modificarla?", MsgBoxStyle.YesNo, "Validación") <> MsgBoxResult.Yes Then
                    txtNot.Clear()
                    ot_cargada_actual = ""
                    txtNot.Focus()
                    Return False
                End If
            End If

            OT.CrgOrdenTrabajo(numOtActual, DST_OT)
            If DST_OT.Tables.Count = 0 OrElse DST_OT.Tables(0).Rows.Count = 0 Then
                If Not solicitarConfirmacion Then
                    MessageBox.Show(Me, String.Format("No se encontró información editable para la OT N° {0}.", numOtActual), "Orden de Trabajo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                Return False
            End If

            If DSIOT.Tables.Count > 0 Then DSIOT.Tables.Clear()
            If DSPOT.Tables.Count > 0 Then DSPOT.Tables.Clear()
            If DSOEXOT.Tables.Count > 0 Then DSOEXOT.Tables.Clear()

            OT.LimpiarFrmOt()

            fecha_inicio = Utilitarios.ObtenerFechaSegura(DST_OT.Tables(0).Rows(0).Item(8), DateTime.Today)

            Dim rowOt As DataRow = DST_OT.Tables(0).Rows(0)
            Dim estadoOt As String = If(IsDBNull(rowOt.Item(17)), String.Empty, rowOt.Item(17).ToString().Trim().ToLowerInvariant())
            Dim esHistorico As Boolean = False

            _cargandoOt = True
            Try
                txtNot.Text = rowOt.Item(0).ToString()
                cmb_Tipo_Det.Text = rowOt.Item(5).ToString()
                cmbSintoma.Text = rowOt.Item(3).ToString()
                cmbFalla.Text = rowOt.Item(4).ToString()
                Utilitarios.AsignarFechaSegura(dt_fecha_rec, rowOt.Item(6), DateTime.Today)
                Utilitarios.AsignarFechaSegura(dt_hr_rec, rowOt.Item(7), DateTime.Now)
                Utilitarios.AsignarFechaSegura(dt_fecha_ini, rowOt.Item(8), DateTime.Today)
                Utilitarios.AsignarFechaSegura(dt_hr_ini, rowOt.Item(9), DateTime.Now)
                cmb_det.Text = rowOt.Item(14).ToString()
                text_des_falla.Text = rowOt.Item(15).ToString()
                cmb_Tipo_trab.Text = rowOt.Item(2).ToString()
                txtRecibidoPor.Text = rowOt.Item(19).ToString()
                txtSolicitadoPor.Text = rowOt.Item(20).ToString()
                chkOtMpInterna.Checked = (rowOt.Item(22).ToString().ToLower() = "true" OrElse rowOt.Item(22).ToString() = "1")
                txtDescTrab.Text = rowOt.Item(16).ToString()
                id_nodo = rowOt.Item(1).ToString()
                Nodo.SeleccionarNodoPorId(arbol3, id_nodo, id_nodo_ot_select)

                If estadoOt = "abierta" Then
                    cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(0))
                ElseIf estadoOt = "cerrada" OrElse estadoOt = "nula" Then
                    chkOtCierre.Checked = True
                    chkOtCierre.Enabled = (estadoOt = "nula")
                    cmbEstadoOt.Enabled = True

                    If fecha_inicio < New DateTime(2012, 1, 1) Then
                        esHistorico = True
                        MsgBox("La orden está en modo de solo lectura," & Environment.NewLine & "pertenece al histórico y no puede ser modificada.", MsgBoxStyle.Information, "Validación")
                    End If

                    cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(If(estadoOt = "cerrada", 1, 2)))
                    Utilitarios.AsignarFechaSegura(dt_fecha_ter, rowOt.Item(10), dt_fecha_ini.Value)
                    Utilitarios.AsignarFechaSegura(dt_hr_ter, rowOt.Item(11), dt_hr_ini.Value)
                    txtDuracionOt.Text = rowOt.Item(18).ToString()
                    Utilitarios.AsignarFechaSegura(dt_fecha_cierre, rowOt.Item(12), dt_fecha_ter.Value)
                    Utilitarios.AsignarFechaSegura(dt_hr_cierre, rowOt.Item(13), dt_hr_ter.Value)
                    txtCerradoPor.Text = rowOt.Item(21).ToString()
                End If
            Finally
                _cargandoOt = False
            End Try

            btn_guardar.Enabled = (Not esHistorico) AndAlso Usuario.PermisoModificarOt
            btn_eliminar.Enabled = (Not esHistorico) AndAlso Usuario.PermisoEliminarOt
            txtNot.ReadOnly = True

            CargarGrillasHijasOt(OT)
            ot_cargada_actual = txtNot.Text.Trim()
            If Not solicitarConfirmacion Then
                text_des_falla.Focus()
            End If
            Return True
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Orden de Trabajo", True, Me)
            Return False
        End Try
    End Function

    Private Sub txtNot_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNot.LostFocus
        If principal.CambiandoAmbiente OrElse Not Me.Visible OrElse Me.Disposing Then Exit Sub
        If btn_salir.Focused OrElse btn_limpiar.Focused Then Exit Sub

        Dim numOtActual As String = txtNot.Text.Trim()
        If numOtActual = "" Then
            ot_cargada_actual = ""
            Exit Sub
        End If

        If String.Equals(numOtActual, ot_cargada_actual, StringComparison.OrdinalIgnoreCase) Then
            Exit Sub
        End If

        CargarOrdenTrabajoExistente(numOtActual, True)
    End Sub

    Private Sub grillaInsumosOt_DataError(ByVal sender As Object, ByVal e As DataGridViewDataErrorEventArgs) Handles grillaInsumosOt.DataError
        e.ThrowException = False
    End Sub

    Private Sub arbol3_BeforeSelect(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewCancelEventArgs) Handles arbol3.BeforeSelect
        Nodo.LimpiarResaltadoNodos(arbol3.Nodes)
    End Sub

    Private Sub btn_eliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_eliminar.Click
        If Not Usuario.PermisoEliminarOt Then
            MessageBox.Show(Me, "No posee permisos para eliminar órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If txtNot.Text = "" Then
            MsgBox("Debe ingresar un N° de OT antes de eliminar", MsgBoxStyle.Exclamation, "Validación")
        Else
            If MsgBox("¿Está seguro de que desea eliminar la orden N° " & txtNot.Text.Trim() & "?", MsgBoxStyle.YesNo, "Validación") = MsgBoxResult.Yes Then
                Dim ot As New OT
                Dim cod_resp As Integer = 0
                Dim resp As String = ""

                ot.DelOrdenTrabajo(txtNot.Text, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)

                If cod_resp = 1 Then
                    MsgBox(resp, MsgBoxStyle.Information, "Validación")
                    ot.LimpiarFrmOt()
                    Exit Sub
                ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                    MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                    Exit Sub
                End If
            End If
        End If

    End Sub

    Private Sub btnDelFilaOt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelFilaOt.Click
        If Not Usuario.PermisoGuardarOt AndAlso Not Usuario.PermisoEliminarOt Then
            MessageBox.Show(Me, "No posee permisos para eliminar elementos de órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim OT As New OT
        Dim otPersistida As Boolean = Not String.IsNullOrWhiteSpace(ot_cargada_actual) AndAlso
                                      String.Equals(ot_cargada_actual.Trim(), txtNot.Text.Trim(), StringComparison.OrdinalIgnoreCase)

        Try
            If TabOt.SelectedTab Is Nothing Then Exit Sub
            Select Case TabOt.SelectedTab.Text
                Case "Personal"
                    With grillaPersonalOt
                        If .RowCount = 0 OrElse .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then
                            MsgBox("No hay una fila válida seleccionada para eliminar.", MsgBoxStyle.Exclamation, "Validación")
                            Exit Sub
                        End If
                        Dim rutPer As String = CeldaStr(.CurrentRow, 0)
                        If Not otPersistida OrElse String.IsNullOrEmpty(rutPer) OrElse DSPOT.Tables.Count = 0 Then
                            .Rows.Remove(.CurrentRow)
                            Exit Sub
                        End If

                        If MsgBox("¿Está seguro que desea eliminar el personal: " & CeldaStr(.CurrentRow, 1) & "?", MsgBoxStyle.YesNo, "Validación") = MsgBoxResult.Yes Then
                            Dim cod_resp As Integer = 0
                            Dim resp As String = ""
                            OT.DelPersonalOt(txtNot.Text, rutPer, cod_resp, resp)

                            If cod_resp = 1 OrElse cod_resp = 0 Then
                                If Not String.IsNullOrWhiteSpace(resp) Then MsgBox(resp, MsgBoxStyle.Information, "Validación")
                                .Rows.Remove(.CurrentRow)
                            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                                MsgBox(resp, MsgBoxStyle.Exclamation, "Validación")
                            End If
                        End If
                    End With

                Case "Insumos, Repuestos"
                    With grillaInsumosOt
                        If .RowCount = 0 OrElse .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then
                            MsgBox("No hay una fila válida seleccionada para eliminar.", MsgBoxStyle.Exclamation, "Validación")
                            Exit Sub
                        End If
                        Dim codIns As String = CeldaStr(.CurrentRow, 0)
                        Dim existeEnDs As Boolean = False
                        If DSIOT.Tables.Count > 0 Then
                            For Each dr As DataRow In DSIOT.Tables(0).Rows
                                If String.Equals(Convert.ToString(dr(0)).Trim(), codIns, StringComparison.OrdinalIgnoreCase) Then
                                    existeEnDs = True
                                    Exit For
                                End If
                            Next
                        End If

                        If Not otPersistida OrElse String.IsNullOrEmpty(codIns) OrElse Not existeEnDs Then
                            .Rows.Remove(.CurrentRow)
                            Exit Sub
                        End If

                        If MsgBox("¿Está seguro de eliminar el insumo seleccionado?", MsgBoxStyle.YesNo, "Validación") = MsgBoxResult.Yes Then
                            Dim cod_resp As Integer = 0
                            Dim resp As String = ""
                            OT.DelInsumoOt(txtNot.Text, codIns, cod_resp, resp)

                            If cod_resp = 1 Then
                                MsgBox(resp, MsgBoxStyle.Information, "Validación")
                                .Rows.Remove(.CurrentRow)
                            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                                MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                            End If
                        End If
                    End With

                Case "OT Externas"
                    With grillaOtExternas
                        If .RowCount = 0 OrElse .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then
                            MsgBox("No hay una fila válida seleccionada para eliminar.", MsgBoxStyle.Exclamation, "Validación")
                            Exit Sub
                        End If
                        Dim codExt As String = CeldaStr(.CurrentRow, 0)
                        If Not otPersistida OrElse String.IsNullOrEmpty(codExt) OrElse DSOEXOT.Tables.Count = 0 Then
                            .Rows.Remove(.CurrentRow)
                            Exit Sub
                        End If

                        If MsgBox("¿Está seguro de eliminar la orden externa: " & codExt & "?", MsgBoxStyle.YesNo, "Validación") = MsgBoxResult.Yes Then
                            Dim cod_resp As Integer = 0
                            Dim resp As String = ""
                            OT.DelOtExterna(txtNot.Text, codExt, cod_resp, resp)
                            If cod_resp = 1 OrElse cod_resp = 0 Then
                                If Not String.IsNullOrWhiteSpace(resp) Then MsgBox(resp, MsgBoxStyle.Information, "Validación")
                                .Rows.Remove(.CurrentRow)
                            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                                MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                            End If
                        End If
                    End With

                Case "Máquinas Asociadas"
                    If _grillaMaquinasOt.CurrentRow Is Nothing OrElse _grillaMaquinasOt.CurrentRow.IsNewRow Then
                        MsgBox("Seleccione una máquina asociada para quitar.", MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If
                    _grillaMaquinasOt.Rows.Remove(_grillaMaquinasOt.CurrentRow)

                Case "Detenciones"
                    If _grillaDetencionesOt.CurrentRow Is Nothing OrElse _grillaDetencionesOt.CurrentRow.IsNewRow Then
                        MsgBox("Seleccione una fila de detención para quitar.", MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If
                    _grillaDetencionesOt.Rows.Remove(_grillaDetencionesOt.CurrentRow)
                    Dim detsRest = RecolectarDetencionesOt()
                    Dim totalRest As Double = 0.0R
                    Dim errMsg As String = String.Empty
                    If detsRest.Count > 0 AndAlso OT.ValidarYCalcularDetenciones(detsRest, totalRest, errMsg) Then
                        txtDuracionOt.Text = totalRest.ToString("0.0")
                    End If
            End Select
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Órdenes de Trabajo (Eliminar Fila OT)", True, Me)
        End Try

    End Sub

    Private Sub grillaInsumosOt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grillaInsumosOt.KeyDown
        If e.KeyCode = Keys.Enter Then
            FrmBuscarInsumo.nombre_form = "OT"
            FrmBuscarInsumo.ShowDialog(Me)
        End If
    End Sub

    Private Sub dt_fecha_rec_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_fecha_rec.ValueChanged
        If _cargandoOt Then Exit Sub
        dt_fecha_ini.Value = dt_fecha_rec.Value
    End Sub

    Private Sub dt_fecha_ini_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_fecha_ini.ValueChanged
        If Not _cargandoOt AndAlso chkOtCierre.Checked Then
            CalcularDuracionOt()
        End If
    End Sub

    Private Sub dt_hr_ini_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_hr_ini.ValueChanged
        If Not _cargandoOt AndAlso chkOtCierre.Checked Then
            CalcularDuracionOt()
        End If
    End Sub

    Private Sub dt_fecha_ter_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_fecha_ter.ValueChanged
        If _cargandoOt Then Exit Sub
        CalcularDuracionOt()
        dt_fecha_cierre.Value = dt_fecha_ter.Value
    End Sub

    Private Sub dt_fecha_cierre_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_fecha_cierre.ValueChanged
        If _cargandoOt Then Exit Sub
        CalcularDuracionOt()
    End Sub

    Private Sub btn_buscar_per_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_buscar_per.Click
        FrmBuscarPersonal.nombre_form = "frm_OT"
        FrmBuscarPersonal.ShowDialog(Me)
    End Sub

    Private Sub arbol3_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles arbol3.Enter
        If form_limpio AndAlso arbol3.SelectedNode IsNot Nothing Then
            id_nodo_ot_select = arbol3.SelectedNode.Name
            nodo_anterior2 = id_nodo_ot_select
            arbol3.SelectedNode.BackColor = Utilitarios.ColorSeleccion
        End If
    End Sub

    Private Sub ValidarFormatoPersonalTextBox(ByVal tb As TextBox)
        If Me.Disposing OrElse tb Is Nothing Then Exit Sub
        Dim limpio As String = If(tb.Text, String.Empty).Replace(" "c, String.Empty).Replace("."c, String.Empty).Trim().ToUpperInvariant()
        If tb.Text <> limpio Then
            tb.Text = limpio
        End If
    End Sub

    Private Sub txtRecibidoPor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtRecibidoPor.KeyPress
        utilitario.ValidarPersonalOT(e)
    End Sub

    Private Sub txtRecibidoPor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRecibidoPor.LostFocus
        ValidarFormatoPersonalTextBox(txtRecibidoPor)
    End Sub

    Private Sub txtSolicitadoPor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSolicitadoPor.KeyPress
        utilitario.ValidarPersonalOT(e)
    End Sub

    Private Sub txtSolicitadoPor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSolicitadoPor.LostFocus
        ValidarFormatoPersonalTextBox(txtSolicitadoPor)
    End Sub

    Private Sub txtCerradoPor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCerradoPor.KeyPress
        utilitario.ValidarPersonalOT(e)
    End Sub

    Private Sub txtCerradoPor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCerradoPor.LostFocus
        ValidarFormatoPersonalTextBox(txtCerradoPor)
    End Sub
End Class
