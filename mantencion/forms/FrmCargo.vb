Public Class FrmCargo
    Private _toolTipCargo As ToolTip
    Private _vistaCargos As DataView
    Private _txtFiltroCargo As TextBox

    Public Sub New()
        InitializeComponent()
        txtDescCargo.MaxLength = 30
        Dim lblF As New Label() With {.Text = "Filtrar cargos:", .AutoSize = True, .Location = New Point(13, 224)}
        _txtFiltroCargo = New TextBox() With {.Name = "txtFiltroCargo", .Location = New Point(108, 221), .Size = New Size(320, 22), .PlaceholderText = "Código o descripción del cargo..."}
        AddHandler _txtFiltroCargo.TextChanged, Sub() AplicarFiltroCargos()
        grillaCargos.Location = New Point(13, 253)
        grillaCargos.Size = New Size(994, 394)
        grillaCargos.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Me.Controls.AddRange(New Control() {lblF, _txtFiltroCargo})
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
        Finally
            Me.ResumeLayout(True)
        End Try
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
