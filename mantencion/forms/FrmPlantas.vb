Public Class FrmPlantas
    Private _chkPlantaActiva As CheckBox
    Private _btnToggleEstado As Button
    Private _grpCatalogo As GroupBox
    Private _lblFiltroPlanta As Label
    Private _txtFiltroPlanta As TextBox
    Private _chkSoloActivas As CheckBox
    Private _dgvPlantas As DataGridView
    Private _dgvSeccionesPlanta As DataGridView
    Private _lblDetallePlanta As Label
    Private _vistaPlantas As DataView
    Private _toolTipPlantas As ToolTip

    Public Sub New()
        InitializeComponent()
        InicializarControlesExtendidos()
    End Sub

    Private Sub InicializarControlesExtendidos()
        GrpInfoPlanta.Size = New Size(610, 77)
        txtNomPlanta.MaxLength = 30
        _chkPlantaActiva = New CheckBox() With {
            .Name = "chkPlantaActiva",
            .Text = "Activa",
            .AutoSize = True,
            .Checked = True,
            .Location = New Point(txtNomPlanta.Right + 16, txtNomPlanta.Top + 2)
        }
        btnBuscarPlanta.Size = New Size(94, UiLayoutHelper.AltoBotonEstandar)
        btnBuscarPlanta.Location = New Point(_chkPlantaActiva.Right + 18, txtNomPlanta.Top - 4)
        GrpInfoPlanta.Controls.Add(_chkPlantaActiva)

        GrpOperaciones.Size = New Size(750, 62)
        _btnToggleEstado = New Button() With {
            .Name = "btnToggleEstadoPlanta",
            .Text = "Activar / Desactivar",
            .Size = New Size(176, UiLayoutHelper.AltoBotonEstandar),
            .Location = New Point(422, 22),
            .Image = My.Resources.Resources.icono_escritura_2,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        AddHandler _btnToggleEstado.Click, AddressOf btnToggleEstadoPlanta_Click
        GrpOperaciones.Controls.Add(_btnToggleEstado)

        _grpCatalogo = New GroupBox() With {
            .Name = "grpListadoPlantas",
            .Text = "Catálogo de Plantas y Secciones Asociadas",
            .Location = New Point(12, 178),
            .Size = New Size(996, 470),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(229, 235, 235)
        }

        _lblFiltroPlanta = New Label() With {.Name = "lblFiltroPlanta", .Text = "Buscar planta:", .AutoSize = True, .Location = New Point(12, 26)}
        _txtFiltroPlanta = New TextBox() With {.Name = "txtFiltroPlanta", .Location = New Point(112, 22), .Size = New Size(260, 22), .PlaceholderText = "Código o nombre de planta..."}
        AddHandler _txtFiltroPlanta.TextChanged, Sub() AplicarFiltroCatalogo()
        _chkSoloActivas = New CheckBox() With {.Name = "chkSoloActivasPlantas", .Text = "Solo activas", .AutoSize = True, .Location = New Point(386, 25), .Checked = False}
        AddHandler _chkSoloActivas.CheckedChanged, Sub() AplicarFiltroCatalogo()

        _lblDetallePlanta = New Label() With {
            .Name = "lblDetallePlanta",
            .Text = "Secciones asociadas a la planta seleccionada:",
            .AutoSize = True,
            .Location = New Point(596, 26),
            .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.0F, FontStyle.Bold)
        }

        _dgvPlantas = New DataGridView() With {
            .Name = "dgvPlantas",
            .Location = New Point(12, 54),
            .Size = New Size(568, 404),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }
        AddHandler _dgvPlantas.SelectionChanged, AddressOf dgvPlantas_SelectionChanged
        AddHandler _dgvPlantas.CellDoubleClick, AddressOf dgvPlantas_CellDoubleClick

        _dgvSeccionesPlanta = New DataGridView() With {
            .Name = "dgvSeccionesPlanta",
            .Location = New Point(596, 54),
            .Size = New Size(388, 404),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }

        _grpCatalogo.Controls.AddRange(New Control() {_lblFiltroPlanta, _txtFiltroPlanta, _chkSoloActivas, _lblDetallePlanta, _dgvPlantas, _dgvSeccionesPlanta})
        Me.Controls.Add(_grpCatalogo)
    End Sub

    Private Sub AjustarLayoutPlantas()
        If _chkPlantaActiva IsNot Nothing AndAlso txtNomPlanta IsNot Nothing Then
            _chkPlantaActiva.Location = New Point(txtNomPlanta.Right + 16, txtNomPlanta.Top + Math.Max(0, (txtNomPlanta.Height - _chkPlantaActiva.Height) \ 2))
            UiLayoutHelper.ConfigurarBotonAccion(btnBuscarPlanta, "Buscar", My.Resources.Resources._16__Find_, UiLayoutHelper.AltoBotonEstandar, _toolTipPlantas, "Buscar planta en catálogo")
            btnBuscarPlanta.Location = New Point(_chkPlantaActiva.Right + 18, txtNomPlanta.Top + ((txtNomPlanta.Height - btnBuscarPlanta.Height) \ 2))
            GrpInfoPlanta.Width = Math.Max(GrpInfoPlanta.Width, btnBuscarPlanta.Right + 16)
            GrpInfoPlanta.Height = Math.Max(GrpInfoPlanta.Height, Math.Max(txtNomPlanta.Bottom, btnBuscarPlanta.Bottom) + 14)
        End If
        UiLayoutHelper.ConfigurarBotonAccion(btnIngPlanta, "Ingresar", My.Resources.Resources.icono_escritura, UiLayoutHelper.AltoBotonEstandar, _toolTipPlantas, "Ingresar nueva planta")
        UiLayoutHelper.ConfigurarBotonAccion(btnActPlanta, "Actualizar", My.Resources.Resources.guardar, UiLayoutHelper.AltoBotonEstandar, _toolTipPlantas, "Actualizar datos de planta")
        UiLayoutHelper.ConfigurarBotonAccion(btnDelPlanta, "Eliminar", My.Resources.Resources.eliminar, UiLayoutHelper.AltoBotonEstandar, _toolTipPlantas, "Eliminar planta")
        UiLayoutHelper.ConfigurarBotonAccion(btnLimpiarFrmPlanta, "Limpiar", My.Resources.Resources.clear, UiLayoutHelper.AltoBotonEstandar, _toolTipPlantas, "Limpiar campos")
        UiLayoutHelper.ConfigurarBotonAccion(_btnToggleEstado, "Activar / Desactivar", My.Resources.Resources.icono_escritura_2, UiLayoutHelper.AltoBotonEstandar, _toolTipPlantas, "Activar o desactivar planta conservando historial")
        UiLayoutHelper.ConfigurarBotonAccion(btn_salir, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, _toolTipPlantas, "Cerrar Mantenedor de Plantas")
        GrpOperaciones.Left = GrpInfoPlanta.Left
        UiLayoutHelper.SepararVertical(GrpInfoPlanta, GrpOperaciones, 8, False)
        UiLayoutHelper.DistribuirFilaBotones(GrpOperaciones, New Button() {btnIngPlanta, btnActPlanta, btnDelPlanta, btnLimpiarFrmPlanta, _btnToggleEstado, btn_salir}, 10, 22, 8, UiLayoutHelper.AltoBotonEstandar, 12, 10, True)
        If _grpCatalogo IsNot Nothing Then
            _grpCatalogo.Left = GrpInfoPlanta.Left
            _grpCatalogo.Width = Math.Max(680, Me.ClientSize.Width - _grpCatalogo.Left - 12)
            UiLayoutHelper.SepararVertical(GrpOperaciones, _grpCatalogo, 10, True)
            If _lblFiltroPlanta IsNot Nothing AndAlso _txtFiltroPlanta IsNot Nothing Then
                _txtFiltroPlanta.Left = _lblFiltroPlanta.Right + 8
                _chkSoloActivas.Left = _txtFiltroPlanta.Right + 14
                Dim topTabla As Integer = Math.Max(_txtFiltroPlanta.Bottom, _chkSoloActivas.Bottom) + 10
                Dim anchoIzq As Integer = Math.Max(320, CInt((_grpCatalogo.ClientSize.Width - 36) * 0.56))
                _dgvPlantas.Location = New Point(12, topTabla)
                _dgvPlantas.Size = New Size(anchoIzq, Math.Max(120, _grpCatalogo.ClientSize.Height - topTabla - 12))
                _dgvSeccionesPlanta.Location = New Point(_dgvPlantas.Right + 12, topTabla)
                _dgvSeccionesPlanta.Size = New Size(Math.Max(220, _grpCatalogo.ClientSize.Width - _dgvSeccionesPlanta.Left - 12), _dgvPlantas.Height)
                _lblDetallePlanta.Location = New Point(_dgvSeccionesPlanta.Left, _lblFiltroPlanta.Top)
            End If
        End If
    End Sub

    Private Function TienePermisoEscrituraCatalogo() As Boolean
        Return Usuario.TienePermisoModulo(Usuario.PermisoItems)
    End Function

    Private Sub RecargarCatalogoPlantas()
        Using ds As New DataSet()
            Dim planta As New Planta()
            planta.CrgGrillaPlanta(ds)
            If ds.Tables.Count > 0 Then
                _vistaPlantas = New DataView(ds.Tables(0).Copy())
                _dgvPlantas.DataSource = _vistaPlantas
                If _dgvPlantas.Columns.Contains("Activo") Then
                    _dgvPlantas.Columns("Activo").Visible = False
                End If
                Utilitarios.AjustarColumnasGrilla(_dgvPlantas)
                AplicarFiltroCatalogo()
            End If
        End Using
    End Sub

    Private Sub AplicarFiltroCatalogo()
        If _vistaPlantas Is Nothing OrElse _vistaPlantas.Table Is Nothing Then Exit Sub
        Dim partes As New List(Of String)()
        Dim q As String = Utilitarios.EscaparLike(_txtFiltroPlanta.Text.Trim())
        If Not String.IsNullOrEmpty(q) Then
            Dim cols As New List(Of String)()
            If _vistaPlantas.Table.Columns.Contains("Código") Then
                cols.Add("CONVERT([Código], 'System.String') LIKE '%" & q & "%'")
            ElseIf _vistaPlantas.Table.Columns.Count > 0 Then
                cols.Add("CONVERT([" & _vistaPlantas.Table.Columns(0).ColumnName & "], 'System.String') LIKE '%" & q & "%'")
            End If
            If _vistaPlantas.Table.Columns.Contains("Descripción") Then
                cols.Add("[Descripción] LIKE '%" & q & "%'")
            ElseIf _vistaPlantas.Table.Columns.Count > 1 Then
                cols.Add("[" & _vistaPlantas.Table.Columns(1).ColumnName & "] LIKE '%" & q & "%'")
            End If
            If cols.Count > 0 Then partes.Add("(" & String.Join(" OR ", cols) & ")")
        End If
        If _chkSoloActivas.Checked AndAlso _vistaPlantas.Table.Columns.Contains("Activo") Then
            partes.Add("Activo = True")
        End If
        _vistaPlantas.RowFilter = String.Join(" AND ", partes)
        ActualizarSeccionesAsociadasSeleccionActual()
    End Sub

    Private Sub ActualizarSeccionesAsociadasSeleccionActual()
        If _dgvPlantas.CurrentRow Is Nothing OrElse _dgvPlantas.CurrentRow.IsNewRow Then
            _dgvSeccionesPlanta.DataSource = Nothing
            Exit Sub
        End If
        Dim idCentro As Integer = Utilitarios.SafeInt(_dgvPlantas.CurrentRow.Cells(0).Value, 0)
        Dim planta As New Planta()
        _dgvSeccionesPlanta.DataSource = planta.CrgSeccionesDePlanta(idCentro)
        Utilitarios.AjustarColumnasGrilla(_dgvSeccionesPlanta)
    End Sub

    Private Sub dgvPlantas_SelectionChanged(ByVal sender As Object, ByVal e As EventArgs)
        ActualizarSeccionesAsociadasSeleccionActual()
    End Sub

    Private Sub dgvPlantas_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.RowIndex >= _dgvPlantas.RowCount Then Exit Sub
        Dim row = _dgvPlantas.Rows(e.RowIndex)
        If row.IsNewRow OrElse row.Cells.Count < 2 Then Exit Sub
        txtCodPlanta.Text = Convert.ToString(row.Cells(0).Value).Trim()
        txtNomPlanta.Text = Convert.ToString(row.Cells(1).Value).Trim()
        If _dgvPlantas.Columns.Contains("Activo") AndAlso row.Cells("Activo").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("Activo").Value) Then
            _chkPlantaActiva.Checked = Convert.ToBoolean(row.Cells("Activo").Value)
        Else
            _chkPlantaActiva.Checked = True
        End If
    End Sub

    Private Sub btnIngPlanta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnIngPlanta.Click
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para ingresar plantas.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim planta As New Planta
        Dim cod_resp As Integer = 0
        Dim resp As String = ""

        planta.IngPlanta(txtCodPlanta.Text.Trim(), txtNomPlanta.Text.Trim(), Usuario.ObtenerSesionActualSegura(), cod_resp, resp, _chkPlantaActiva.Checked)
        If cod_resp = 1 Then
            MessageBox.Show(Me, resp, "Plantas", MessageBoxButtons.OK, MessageBoxIcon.Information)
            planta.LimpiarFrmPlanta()
            _chkPlantaActiva.Checked = True
            RecargarCatalogoPlantas()
        ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtCodPlanta.Focus()
        End If
    End Sub

    Private Sub btnLimpiarFrmPlanta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiarFrmPlanta.Click
        Dim planta As New Planta
        planta.LimpiarFrmPlanta()
        _chkPlantaActiva.Checked = True
    End Sub

    Private Sub btnActPlanta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnActPlanta.Click
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para actualizar plantas.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtCodPlanta.Text) OrElse String.IsNullOrWhiteSpace(txtNomPlanta.Text) Then
            MessageBox.Show(Me, "Debe ingresar el código y nombre de la planta antes de actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtCodPlanta.Focus()
            Exit Sub
        End If
        If MessageBox.Show(Me, "¿Está seguro que desea actualizar esta planta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Exit Sub
        End If

        Dim planta As New Planta
        Dim cod_resp As Integer = 0
        Dim resp As String = ""

        planta.UpdPlanta(txtCodPlanta.Text.Trim(), txtNomPlanta.Text.Trim(), Usuario.ObtenerSesionActualSegura(), cod_resp, resp, _chkPlantaActiva.Checked)

        If cod_resp = 1 Then
            MessageBox.Show(Me, resp, "Plantas", MessageBoxButtons.OK, MessageBoxIcon.Information)
            planta.LimpiarFrmPlanta()
            _chkPlantaActiva.Checked = True
            RecargarCatalogoPlantas()
        ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub btnToggleEstadoPlanta_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para activar/desactivar plantas.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtCodPlanta.Text) AndAlso _dgvPlantas.CurrentRow IsNot Nothing AndAlso Not _dgvPlantas.CurrentRow.IsNewRow Then
            dgvPlantas_CellDoubleClick(_dgvPlantas, New DataGridViewCellEventArgs(0, _dgvPlantas.CurrentRow.Index))
        End If
        If String.IsNullOrWhiteSpace(txtCodPlanta.Text) Then
            MessageBox.Show(Me, "Seleccione una planta en el catálogo antes de cambiar su estado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim nuevoEstado As Boolean = Not _chkPlantaActiva.Checked
        Dim accionTxt As String = If(nuevoEstado, "activar", "desactivar")
        If MessageBox.Show(Me, String.Format("¿Desea {0} la planta '{1}' (código {2})?", accionTxt, txtNomPlanta.Text.Trim(), txtCodPlanta.Text.Trim()), "Confirmar Estado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Exit Sub
        End If
        Dim planta As New Planta()
        Dim cod As Integer = 0
        Dim resp As String = String.Empty
        planta.CambiarEstadoPlanta(txtCodPlanta.Text.Trim(), nuevoEstado, Usuario.ObtenerSesionActualSegura(), cod, resp)
        If cod = 1 Then
            _chkPlantaActiva.Checked = nuevoEstado
            MessageBox.Show(Me, resp, "Plantas", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RecargarCatalogoPlantas()
        ElseIf cod <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelPlanta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelPlanta.Click
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para eliminar plantas.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtCodPlanta.Text) Then
            MessageBox.Show(Me, "Debe seleccionar o ingresar el código de planta antes de eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtCodPlanta.Focus()
            Exit Sub
        End If

        Dim planta As New Planta
        Dim cod_resp As Integer = 0
        Dim resp As String = ""

        If MessageBox.Show(Me, "¿Está seguro que desea eliminar la planta del sistema? Si tiene personal o secciones asociadas deberá desactivarla.", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
            planta.DelPlanta(txtCodPlanta.Text.Trim(), Usuario.ObtenerSesionActualSegura(), cod_resp, resp)

            If cod_resp = 1 Then
                MessageBox.Show(Me, resp, "Plantas", MessageBoxButtons.OK, MessageBoxIcon.Information)
                planta.LimpiarFrmPlanta()
                _chkPlantaActiva.Checked = True
                RecargarCatalogoPlantas()
            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If
        End If
    End Sub

    Private Sub txtCodPlanta_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCodPlanta.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub btnBuscarPlanta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarPlanta.Click
        Using dlg As New FrmBuscarPlanta()
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub FrmPlantas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para administrar plantas.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            _toolTipPlantas = New ToolTip()
            RecargarCatalogoPlantas()
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutPlantas()
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmPlantas_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutPlantas()
    End Sub

    Private Sub FrmPlantas_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutPlantas()
        End If
    End Sub

    Private Sub FrmPlantas_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _toolTipPlantas IsNot Nothing Then
            _toolTipPlantas.Dispose()
            _toolTipPlantas = Nothing
        End If
    End Sub

    Private Sub btn_salir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_salir.Click
        Me.Close()
    End Sub

    Public Sub SincronizarEstadoSeleccionado(ByVal activo As Boolean)
        _chkPlantaActiva.Checked = activo
    End Sub
End Class
