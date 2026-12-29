Public Class FrmCargo
    Private _toolTipCargo As ToolTip
    Private _vistaCargos As DataView
    Private _lblFiltroCargo As Label
    Private _txtFiltroCargo As TextBox

    Public Sub New()
        InitializeComponent()
        txtDescCargo.MaxLength = 30
        _lblFiltroCargo = New Label() With {.Name = "lblFiltroCargo", .Text = "Filtrar cargos:", .AutoSize = True, .Location = New Point(13, 180)}
        _txtFiltroCargo = New TextBox() With {.Name = "txtFiltroCargo", .Location = New Point(108, 176), .Size = New Size(320, 22), .PlaceholderText = "Código o descripción del cargo..."}
        AddHandler _txtFiltroCargo.TextChanged, Sub() AplicarFiltroCargos()
        grillaCargos.Location = New Point(13, 208)
        grillaCargos.Size = New Size(994, 440)
        grillaCargos.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Me.Controls.AddRange(New Control() {_lblFiltroCargo, _txtFiltroCargo})
    End Sub

    Private Sub AjustarLayoutCargo()
        UiLayoutHelper.ConfigurarBotonAccion(btn_buscar_cargo, "Buscar", My.Resources.Resources._16__Find_, UiLayoutHelper.AltoBotonEstandar, _toolTipCargo, "Buscar cargo existente")
        btn_buscar_cargo.Location = New Point(txtDescCargo.Right + 14, txtDescCargo.Top + ((txtDescCargo.Height - btn_buscar_cargo.Height) \ 2))
        GroupBox1.Width = Math.Max(GroupBox1.Width, btn_buscar_cargo.Right + 16)
        GroupBox1.Height = Math.Max(GroupBox1.Height, Math.Max(txtDescCargo.Bottom, btn_buscar_cargo.Bottom) + 14)

        UiLayoutHelper.ConfigurarBotonAccion(btn_guardar_cargo, "Guardar", My.Resources.Resources.guardar, UiLayoutHelper.AltoBotonEstandar, _toolTipCargo, "Guardar cargo")
        UiLayoutHelper.ConfigurarBotonAccion(btn_eliminar_cargo, "Eliminar", My.Resources.Resources.eliminar, UiLayoutHelper.AltoBotonEstandar, _toolTipCargo, "Eliminar cargo")
        UiLayoutHelper.ConfigurarBotonAccion(btn_limpiar, "Limpiar", My.Resources.Resources.clear, UiLayoutHelper.AltoBotonEstandar, _toolTipCargo, "Limpiar campos")
        UiLayoutHelper.ConfigurarBotonAccion(btn_salir, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, _toolTipCargo, "Cerrar ventana de cargos")

        GroupBox2.Left = GroupBox1.Left
        UiLayoutHelper.SepararVertical(GroupBox1, GroupBox2, 8, False)
        UiLayoutHelper.DistribuirFilaBotones(GroupBox2, New Button() {btn_guardar_cargo, btn_eliminar_cargo, btn_limpiar, btn_salir}, 10, 22, 8, UiLayoutHelper.AltoBotonEstandar, 12, 10, True)

        If _lblFiltroCargo IsNot Nothing AndAlso _txtFiltroCargo IsNot Nothing Then
            _txtFiltroCargo.Left = _lblFiltroCargo.Right + 8
            _txtFiltroCargo.Top = GroupBox2.Bottom + 10
            _lblFiltroCargo.Top = _txtFiltroCargo.Top + Math.Max(0, (_txtFiltroCargo.Height - _lblFiltroCargo.Height) \ 2)
            UiLayoutHelper.SepararVertical(_txtFiltroCargo, grillaCargos, 8, True)
            grillaCargos.Left = GroupBox1.Left
            grillaCargos.Width = Math.Max(320, Me.ClientSize.Width - grillaCargos.Left - 12)
        End If
    End Sub

    Private Sub AplicarFiltroCargos()
        If _vistaCargos Is Nothing OrElse _vistaCargos.Table Is Nothing Then Exit Sub
        Dim q As String = Utilitarios.EscaparLike(If(_txtFiltroCargo IsNot Nothing, _txtFiltroCargo.Text.Trim(), String.Empty))
        If String.IsNullOrEmpty(q) Then
            _vistaCargos.RowFilter = String.Empty
        ElseIf _vistaCargos.Table.Columns.Count >= 2 Then
            Dim c0 As String = _vistaCargos.Table.Columns(0).ColumnName
            Dim c1 As String = _vistaCargos.Table.Columns(1).ColumnName
            _vistaCargos.RowFilter = String.Format("CONVERT([{0}], 'System.String') LIKE '%{2}%' OR [{1}] LIKE '%{2}%'", c0, c1, q)
        End If
    End Sub

    Private Function TienePermisoEscrituraCatalogo() As Boolean
        Return Usuario.TienePermisoModulo(Usuario.PermisoItems)
    End Function

    Private Sub CargarListadoCargos()
        Dim cargos As New Cargo
        Dim formato_grid As New FormatoGrillas

        Try
            grillaCargos.SuspendLayout()
            Using DST_CARGOS As New DataSet()
                cargos.CrgCargos(DST_CARGOS)
                If DST_CARGOS.Tables.Count > 0 Then
                    _vistaCargos = New DataView(DST_CARGOS.Tables(0).Copy())
                    grillaCargos.DataSource = _vistaCargos
                    formato_grid.grillaCargos(grillaCargos)
                    Utilitarios.AjustarColumnasGrilla(grillaCargos)
                    AplicarFiltroCargos()
                Else
                    grillaCargos.DataSource = Nothing
                End If
            End Using
        Finally
            grillaCargos.ResumeLayout(False)
        End Try
    End Sub

    Private Sub btn_limpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_limpiar.Click
        Dim cargo As New Cargo
        cargo.LimpiarFrmCargo()
    End Sub

    Private Sub txtCodCargo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCodCargo.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub btn_guardar_cargo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar_cargo.Click
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para crear o modificar cargos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim codLimpio As String = txtCodCargo.Text.Trim()
        Dim descLimpia As String = txtDescCargo.Text.Trim()
        Dim idVal As Integer = 0
        If Not Integer.TryParse(codLimpio, idVal) Then
            MessageBox.Show(Me, "Debe ingresar un código numérico de cargo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtCodCargo.Focus()
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(descLimpia) Then
            MessageBox.Show(Me, "Debe ingresar la descripción del cargo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtDescCargo.Focus()
            Exit Sub
        End If

        Dim cargo As New Cargo
        Dim resp As String = ""
        Dim cod_resp As Integer = cargo.BuscarCargo(codLimpio)
        If cod_resp < 0 Then Exit Sub

        If cod_resp = 0 Then
            cargo.IngCargo(codLimpio, descLimpia, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)
        Else
            cod_resp = 0
            cargo.UpdCargo(codLimpio, descLimpia, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)
        End If

        If cod_resp = 1 Then
            MessageBox.Show(Me, resp, "Cargos", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cargo.LimpiarFrmCargo()
            CargarListadoCargos()
        ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub btn_eliminar_cargo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_eliminar_cargo.Click
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para eliminar cargos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim codLimpio As String = txtCodCargo.Text.Trim()
        Dim idVal As Integer = 0
        If Not Integer.TryParse(codLimpio, idVal) Then
            MessageBox.Show(Me, "Debe seleccionar o ingresar un código de cargo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtCodCargo.Focus()
            Exit Sub
        End If

        If MessageBox.Show(Me, "¿Está seguro de eliminar el cargo '" & txtDescCargo.Text.Trim() & "'?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
            Dim cargo As New Cargo
            Dim cod_resp As Integer = 0
            Dim resp As String = ""

            cargo.DelCargo(codLimpio, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)

            If cod_resp = 1 Then
                MessageBox.Show(Me, resp, "Cargos", MessageBoxButtons.OK, MessageBoxIcon.Information)
                cargo.LimpiarFrmCargo()
                CargarListadoCargos()
            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If
        End If
    End Sub

    Private Sub FrmCargo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para administrar cargos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            _toolTipCargo = New ToolTip()
            _toolTipCargo.SetToolTip(btn_guardar_cargo, "Guardar cargo")
            _toolTipCargo.SetToolTip(btn_eliminar_cargo, "Eliminar cargo")
            _toolTipCargo.SetToolTip(btn_limpiar, "Limpiar campos")
            _toolTipCargo.SetToolTip(btn_salir, "Cerrar ventana de cargos")
            CargarListadoCargos()
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutCargo()
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmCargo_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutCargo()
    End Sub

    Private Sub FrmCargo_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutCargo()
        End If
    End Sub

    Private Sub FrmCargo_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _toolTipCargo IsNot Nothing Then
            _toolTipCargo.Dispose()
            _toolTipCargo = Nothing
        End If
    End Sub

    Private Sub btn_buscar_cargo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_buscar_cargo.Click
        CargarListadoCargos()
        If _txtFiltroCargo IsNot Nothing AndAlso String.IsNullOrWhiteSpace(_txtFiltroCargo.Text) Then
            Dim term As String = If(Not String.IsNullOrWhiteSpace(txtDescCargo.Text), txtDescCargo.Text.Trim(), txtCodCargo.Text.Trim())
            If Not String.IsNullOrEmpty(term) Then
                _txtFiltroCargo.Text = term
                Exit Sub
            End If
        End If
        AplicarFiltroCargos()
    End Sub

    Private Sub btn_salir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_salir.Click
        Me.Close()
    End Sub

    Private Sub grillaCargos_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaCargos.CellDoubleClick
        If e.RowIndex < 0 OrElse e.RowIndex >= grillaCargos.RowCount Then Exit Sub
        Try
            Dim row = grillaCargos.Rows(e.RowIndex)
            If row Is Nothing OrElse row.IsNewRow OrElse grillaCargos.Columns.Count < 2 Then Exit Sub
            txtCodCargo.Text = If(row.Cells(0).Value Is Nothing OrElse IsDBNull(row.Cells(0).Value), String.Empty, row.Cells(0).Value.ToString().Trim())
            txtDescCargo.Text = If(row.Cells(1).Value Is Nothing OrElse IsDBNull(row.Cells(1).Value), String.Empty, row.Cells(1).Value.ToString().Trim())
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargos (Grilla Cargos)", True, Me)
        End Try
    End Sub
End Class
