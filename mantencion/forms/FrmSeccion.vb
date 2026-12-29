Public Class FrmSeccion
    Private _toolTipSeccion As ToolTip
    Private _lblPlantaSeccion As Label
    Private _cmbPlanta As ComboBox
    Private _chkSeccionActiva As CheckBox
    Private _btnToggleEstado As Button
    Private _grpListado As GroupBox
    Private _lblFiltroSeccion As Label
    Private _txtFiltro As TextBox
    Private _chkSoloActivas As CheckBox
    Private _lblDetSeccion As Label
    Private _dgvSecciones As DataGridView
    Private _dgvDetalleSeccion As DataGridView
    Private _vistaSecciones As DataView

    Public Sub New()
        InitializeComponent()
        InicializarControlesExtendidos()
    End Sub

    Private Sub InicializarControlesExtendidos()
        GrpSeccion.Location = New Point(13, 14)
        GrpSeccion.Size = New Size(704, 84)
        lblCodSeccion.Location = New Point(8, 22)
        txtCodSeccion.Location = New Point(8, 42)
        txtCodSeccion.Size = New Size(86, 20)

        lblDescSeccion.Location = New Point(104, 22)
        txtDescSeccion.Location = New Point(104, 42)
        txtDescSeccion.Size = New Size(168, 20)
        txtDescSeccion.MaxLength = 20

        _lblPlantaSeccion = New Label() With {.Name = "lblPlantaSeccion", .Text = "Planta Asociada", .AutoSize = True, .Location = New Point(282, 22), .Font = lblDescSeccion.Font}
        _cmbPlanta = New ComboBox() With {.Name = "cmbPlantaSeccion", .Location = New Point(282, 41), .Size = New Size(206, 21), .DropDownStyle = ComboBoxStyle.DropDownList}
        _chkSeccionActiva = New CheckBox() With {.Name = "chkSeccionActiva", .Text = "Activa", .AutoSize = True, .Checked = True, .Location = New Point(498, 43)}
        btnBuscarSeccion.Location = New Point(584, 37)
        btnBuscarSeccion.Size = New Size(96, UiLayoutHelper.AltoBotonEstandar)
        GrpSeccion.Controls.AddRange(New Control() {_lblPlantaSeccion, _cmbPlanta, _chkSeccionActiva})

        GrpOperaciones.Location = New Point(13, 108)
        GrpOperaciones.Size = New Size(740, 62)
        _btnToggleEstado = New Button() With {
            .Name = "btnToggleEstadoSeccion",
            .Text = "Activar / Desactivar",
            .Size = New Size(176, UiLayoutHelper.AltoBotonEstandar),
            .Location = New Point(448, 22),
            .Image = My.Resources.Resources.icono_escritura_2,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        AddHandler _btnToggleEstado.Click, AddressOf btnToggleEstadoSeccion_Click
        GrpOperaciones.Controls.Add(_btnToggleEstado)

        _grpListado = New GroupBox() With {
            .Name = "grpListadoSecciones",
            .Text = "Catálogo de Secciones y Personal Asociado",
            .Location = New Point(13, 180),
            .Size = New Size(994, 468),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(229, 235, 235)
        }

        _lblFiltroSeccion = New Label() With {.Name = "lblFiltroSeccion", .Text = "Buscar sección:", .AutoSize = True, .Location = New Point(12, 26)}
        _txtFiltro = New TextBox() With {.Name = "txtFiltroSeccion", .Location = New Point(116, 22), .Size = New Size(260, 22), .PlaceholderText = "Código, descripción o planta..."}
        AddHandler _txtFiltro.TextChanged, Sub() AplicarFiltroSecciones()
        _chkSoloActivas = New CheckBox() With {.Name = "chkSoloActivasSecc", .Text = "Solo activas", .AutoSize = True, .Location = New Point(390, 25), .Checked = False}
        AddHandler _chkSoloActivas.CheckedChanged, Sub() AplicarFiltroSecciones()

        _lblDetSeccion = New Label() With {
            .Name = "lblDetallePersonalSeccion",
            .Text = "Personal asignado a la sección seleccionada:",
            .AutoSize = True,
            .Location = New Point(604, 26),
            .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.0F, FontStyle.Bold)
        }

        _dgvSecciones = New DataGridView() With {
            .Name = "dgvSecciones",
            .Location = New Point(12, 54),
            .Size = New Size(576, 402),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }
        AddHandler _dgvSecciones.SelectionChanged, Sub() ActualizarPersonalDeSeccionActual()
        AddHandler _dgvSecciones.CellDoubleClick, AddressOf dgvSecciones_CellDoubleClick

        _dgvDetalleSeccion = New DataGridView() With {
            .Name = "dgvPersonalSeccion",
            .Location = New Point(604, 54),
            .Size = New Size(378, 402),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }

        _grpListado.Controls.AddRange(New Control() {_lblFiltroSeccion, _txtFiltro, _chkSoloActivas, _lblDetSeccion, _dgvSecciones, _dgvDetalleSeccion})
        Me.Controls.Add(_grpListado)
    End Sub

    Private Sub AjustarLayoutSeccion()
        If _cmbPlanta IsNot Nothing AndAlso txtDescSeccion IsNot Nothing Then
            txtCodSeccion.Top = txtDescSeccion.Top
            _lblPlantaSeccion.Location = New Point(txtDescSeccion.Right + 14, lblDescSeccion.Top)
            _cmbPlanta.Location = New Point(_lblPlantaSeccion.Left, txtDescSeccion.Top - 1)
            _chkSeccionActiva.Location = New Point(_cmbPlanta.Right + 14, txtDescSeccion.Top + Math.Max(0, (txtDescSeccion.Height - _chkSeccionActiva.Height) \ 2))
            UiLayoutHelper.ConfigurarBotonAccion(btnBuscarSeccion, "Buscar", My.Resources.Resources._16__Find_, UiLayoutHelper.AltoBotonEstandar, _toolTipSeccion, "Buscar sección en catálogo")
            btnBuscarSeccion.Location = New Point(_chkSeccionActiva.Right + 16, txtDescSeccion.Top + ((txtDescSeccion.Height - btnBuscarSeccion.Height) \ 2))
            GrpSeccion.Width = Math.Max(GrpSeccion.Width, btnBuscarSeccion.Right + 16)
            GrpSeccion.Height = Math.Max(GrpSeccion.Height, Math.Max(_cmbPlanta.Bottom, btnBuscarSeccion.Bottom) + 14)
        End If
        UiLayoutHelper.ConfigurarBotonAccion(btnIngSeccion, "Ingresar", My.Resources.Resources.icono_escritura, UiLayoutHelper.AltoBotonEstandar, _toolTipSeccion, "Ingresar nueva sección")
        UiLayoutHelper.ConfigurarBotonAccion(btnUpdSeccion, "Actualizar", My.Resources.Resources.guardar, UiLayoutHelper.AltoBotonEstandar, _toolTipSeccion, "Actualizar sección")
        UiLayoutHelper.ConfigurarBotonAccion(btnDelSeccion, "Eliminar", My.Resources.Resources.eliminar, UiLayoutHelper.AltoBotonEstandar, _toolTipSeccion, "Eliminar sección")
        UiLayoutHelper.ConfigurarBotonAccion(btnLimpiarSeccion, "Limpiar", My.Resources.Resources.clear, UiLayoutHelper.AltoBotonEstandar, _toolTipSeccion, "Limpiar campos")
        UiLayoutHelper.ConfigurarBotonAccion(_btnToggleEstado, "Activar / Desactivar", My.Resources.Resources.icono_escritura_2, UiLayoutHelper.AltoBotonEstandar, _toolTipSeccion, "Activar o desactivar sección conservando historial")
        UiLayoutHelper.ConfigurarBotonAccion(btn_salir_seccion, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, _toolTipSeccion, "Cerrar ventana de secciones")
        GrpOperaciones.Left = GrpSeccion.Left
        UiLayoutHelper.SepararVertical(GrpSeccion, GrpOperaciones, 8, False)
        UiLayoutHelper.DistribuirFilaBotones(GrpOperaciones, New Button() {btnIngSeccion, btnUpdSeccion, btnDelSeccion, btnLimpiarSeccion, _btnToggleEstado, btn_salir_seccion}, 10, 22, 8, UiLayoutHelper.AltoBotonEstandar, 12, 10, True)
        If _grpListado IsNot Nothing Then
            _grpListado.Left = GrpSeccion.Left
            _grpListado.Width = Math.Max(680, Me.ClientSize.Width - _grpListado.Left - 12)
            UiLayoutHelper.SepararVertical(GrpOperaciones, _grpListado, 10, True)
            If _lblFiltroSeccion IsNot Nothing AndAlso _txtFiltro IsNot Nothing Then
                _txtFiltro.Left = _lblFiltroSeccion.Right + 8
                _chkSoloActivas.Left = _txtFiltro.Right + 14
                Dim topTabla As Integer = Math.Max(_txtFiltro.Bottom, _chkSoloActivas.Bottom) + 10
                Dim anchoIzq As Integer = Math.Max(320, CInt((_grpListado.ClientSize.Width - 36) * 0.56))
                _dgvSecciones.Location = New Point(12, topTabla)
                _dgvSecciones.Size = New Size(anchoIzq, Math.Max(120, _grpListado.ClientSize.Height - topTabla - 12))
                _dgvDetalleSeccion.Location = New Point(_dgvSecciones.Right + 12, topTabla)
                _dgvDetalleSeccion.Size = New Size(Math.Max(220, _grpListado.ClientSize.Width - _dgvDetalleSeccion.Left - 12), _dgvSecciones.Height)
                _lblDetSeccion.Location = New Point(_dgvDetalleSeccion.Left, _lblFiltroSeccion.Top)
            End If
        End If
    End Sub

    Private Sub CargarComboPlantas()
        Using ds As New DataSet()
            Dim p As New Planta()
            p.CrgGrillaPlanta(ds)
            Dim dt As New DataTable()
            dt.Columns.Add("CODIGO", GetType(Integer))
            dt.Columns.Add("DESCRIPCION", GetType(String))
            dt.Rows.Add(0, "(Sin asignar)")
            If ds.Tables.Count > 0 Then
                For Each r As DataRow In ds.Tables(0).Rows
                    Dim idC As Integer = Utilitarios.SafeInt(r(0), 0)
                    Dim descC As String = Convert.ToString(r(1)).Trim()
                    If idC > 0 Then dt.Rows.Add(idC, descC)
                Next
            End If
            _cmbPlanta.DisplayMember = "DESCRIPCION"
            _cmbPlanta.ValueMember = "CODIGO"
            _cmbPlanta.DataSource = dt
            _cmbPlanta.SelectedValue = 0
        End Using
    End Sub

    Private Function ObtenerIdCentroSeleccionado() As Integer
        If _cmbPlanta.SelectedValue Is Nothing OrElse TypeOf _cmbPlanta.SelectedValue Is DataRowView Then Return 0
        Return Utilitarios.SafeInt(_cmbPlanta.SelectedValue, 0)
    End Function

    Private Sub RecargarCatalogoSecciones()
        Using ds As New DataSet()
            Dim s As New Seccion()
            s.crgSeccion(ds)
            If ds.Tables.Count > 0 Then
                _vistaSecciones = New DataView(ds.Tables(0).Copy())
                _dgvSecciones.DataSource = _vistaSecciones
                For Each hiddenName In New String() {"IdCentro", "Activo"}
                    If _dgvSecciones.Columns.Contains(hiddenName) Then _dgvSecciones.Columns(hiddenName).Visible = False
                Next
                Utilitarios.AjustarColumnasGrilla(_dgvSecciones)
                AplicarFiltroSecciones()
            End If
        End Using
    End Sub

    Private Sub AplicarFiltroSecciones()
        If _vistaSecciones Is Nothing OrElse _vistaSecciones.Table Is Nothing Then Exit Sub
        Dim partes As New List(Of String)()
        Dim q As String = Utilitarios.EscaparLike(_txtFiltro.Text.Trim())
        If Not String.IsNullOrEmpty(q) Then
            Dim subCols As New List(Of String)() From {
                "CONVERT([Código], 'System.String') LIKE '%" & q & "%'",
                "[Descripción] LIKE '%" & q & "%'"
            }
            If _vistaSecciones.Table.Columns.Contains("Planta") Then
                subCols.Add("[Planta] LIKE '%" & q & "%'")
            End If
            partes.Add("(" & String.Join(" OR ", subCols) & ")")
        End If
        If _chkSoloActivas.Checked AndAlso _vistaSecciones.Table.Columns.Contains("Activo") Then
            partes.Add("Activo = True")
        End If
        _vistaSecciones.RowFilter = String.Join(" AND ", partes)
        ActualizarPersonalDeSeccionActual()
    End Sub

    Private Sub ActualizarPersonalDeSeccionActual()
        If _dgvSecciones.CurrentRow Is Nothing OrElse _dgvSecciones.CurrentRow.IsNewRow Then
            _dgvDetalleSeccion.DataSource = Nothing
            Exit Sub
        End If
        Dim idSec As Integer = Utilitarios.SafeInt(_dgvSecciones.CurrentRow.Cells(0).Value, 0)
        Dim s As New Seccion()
        _dgvDetalleSeccion.DataSource = s.CrgPersonalDeSeccion(idSec)
        Utilitarios.AjustarColumnasGrilla(_dgvDetalleSeccion)
    End Sub

    Public Sub SincronizarSeleccionDetalle(ByVal idCentro As Integer, ByVal activo As Boolean)
        Try
            If _cmbPlanta IsNot Nothing AndAlso _cmbPlanta.DataSource IsNot Nothing Then
                _cmbPlanta.SelectedValue = idCentro
                If _cmbPlanta.SelectedIndex < 0 Then _cmbPlanta.SelectedValue = 0
            End If
        Catch
        End Try
        If _chkSeccionActiva IsNot Nothing Then _chkSeccionActiva.Checked = activo
    End Sub

    Private Sub dgvSecciones_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.RowIndex >= _dgvSecciones.RowCount Then Exit Sub
        Dim row = _dgvSecciones.Rows(e.RowIndex)
        If row.IsNewRow OrElse row.Cells.Count < 2 Then Exit Sub
        txtCodSeccion.Text = Convert.ToString(row.Cells(0).Value).Trim()
        txtDescSeccion.Text = Convert.ToString(row.Cells(1).Value).Trim()
        Dim idC As Integer = If(_dgvSecciones.Columns.Contains("IdCentro"), Utilitarios.SafeInt(row.Cells("IdCentro").Value, 0), 0)
        Dim act As Boolean = If(_dgvSecciones.Columns.Contains("Activo") AndAlso Not IsDBNull(row.Cells("Activo").Value), Convert.ToBoolean(row.Cells("Activo").Value), True)
        SincronizarSeleccionDetalle(idC, act)
    End Sub

    Private Function TienePermisoEscrituraCatalogo() As Boolean
        Return Usuario.TienePermisoModulo(Usuario.PermisoItems)
    End Function

    Private Sub LimpiarYReiniciarCampos(ByVal seccion As Seccion)
        seccion.LimpiarFrmSeccion()
        SincronizarSeleccionDetalle(0, True)
    End Sub

    Private Sub btnIngSeccion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnIngSeccion.Click
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para ingresar secciones.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim seccion As New Seccion
        Dim cod_resp As Integer = 0
        Dim resp As String = ""

        seccion.IngSeccion(txtCodSeccion.Text.Trim(), txtDescSeccion.Text.Trim(), Usuario.ObtenerSesionActualSegura(), cod_resp, resp, ObtenerIdCentroSeleccionado(), _chkSeccionActiva.Checked)
        If cod_resp = 1 Then
            MessageBox.Show(Me, resp, "Secciones", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimpiarYReiniciarCampos(seccion)
            RecargarCatalogoSecciones()
        ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub btnUpdSeccion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdSeccion.Click
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para modificar secciones.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim seccion As New Seccion
        Dim cod_resp As Integer = 0
        Dim resp As String = ""

        seccion.UpdSeccion(txtCodSeccion.Text.Trim(), txtDescSeccion.Text.Trim(), Usuario.ObtenerSesionActualSegura(), cod_resp, resp, ObtenerIdCentroSeleccionado(), _chkSeccionActiva.Checked)
        If cod_resp = 1 Then
            MessageBox.Show(Me, resp, "Secciones", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimpiarYReiniciarCampos(seccion)
            RecargarCatalogoSecciones()
        ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub btnToggleEstadoSeccion_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para cambiar el estado de secciones.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtCodSeccion.Text) AndAlso _dgvSecciones.CurrentRow IsNot Nothing AndAlso Not _dgvSecciones.CurrentRow.IsNewRow Then
            dgvSecciones_CellDoubleClick(_dgvSecciones, New DataGridViewCellEventArgs(0, _dgvSecciones.CurrentRow.Index))
        End If
        If String.IsNullOrWhiteSpace(txtCodSeccion.Text) Then
            MessageBox.Show(Me, "Seleccione una sección antes de activar o desactivar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim nuevoEstado As Boolean = Not _chkSeccionActiva.Checked
        Dim msgAcc As String = If(nuevoEstado, "activar", "desactivar")
        If MessageBox.Show(Me, String.Format("¿Desea {0} la sección '{1}'?", msgAcc, txtDescSeccion.Text.Trim()), "Confirmar Estado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Exit Sub
        End If
        Dim seccion As New Seccion()
        Dim cod As Integer = 0
        Dim resp As String = String.Empty
        seccion.CambiarEstadoSeccion(txtCodSeccion.Text.Trim(), nuevoEstado, Usuario.ObtenerSesionActualSegura(), cod, resp)
        If cod = 1 Then
            _chkSeccionActiva.Checked = nuevoEstado
            MessageBox.Show(Me, resp, "Secciones", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RecargarCatalogoSecciones()
        ElseIf cod <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelSeccion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelSeccion.Click
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para eliminar secciones.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtCodSeccion.Text) Then
            MessageBox.Show(Me, "Debe ingresar o seleccionar el código de sección antes de eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtCodSeccion.Focus()
            Exit Sub
        End If

        If MessageBox.Show(Me, "¿Está seguro que desea eliminar la sección seleccionada? Si tiene personal asociado deberá desactivarla.", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Exit Sub
        End If

        Dim seccion As New Seccion
        Dim cod_resp As Integer = 0
        Dim resp As String = ""

        seccion.DelSeccion(txtCodSeccion.Text.Trim(), Usuario.ObtenerSesionActualSegura(), cod_resp, resp)

        If cod_resp = 1 Then
            MessageBox.Show(Me, resp, "Secciones", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimpiarYReiniciarCampos(seccion)
            RecargarCatalogoSecciones()
        ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub btnLimpiarSeccion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiarSeccion.Click
        LimpiarYReiniciarCampos(New Seccion())
    End Sub

    Private Sub txtCodSeccion_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCodSeccion.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub FrmSeccion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not TienePermisoEscrituraCatalogo() Then
            MessageBox.Show(Me, "No posee permisos para administrar secciones.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            CargarComboPlantas()
            RecargarCatalogoSecciones()
            _toolTipSeccion = New ToolTip()
            _toolTipSeccion.SetToolTip(btnIngSeccion, "Ingresar nueva sección")
            _toolTipSeccion.SetToolTip(btnUpdSeccion, "Actualizar sección")
            _toolTipSeccion.SetToolTip(btnDelSeccion, "Eliminar sección")
            _toolTipSeccion.SetToolTip(btnLimpiarSeccion, "Limpiar campos")
            _toolTipSeccion.SetToolTip(_btnToggleEstado, "Activar o desactivar sección conservando historial")
            _toolTipSeccion.SetToolTip(btn_salir_seccion, "Cerrar ventana de secciones")
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutSeccion()
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmSeccion_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutSeccion()
    End Sub

    Private Sub FrmSeccion_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutSeccion()
        End If
    End Sub

    Private Sub FrmSeccion_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _toolTipSeccion IsNot Nothing Then
            _toolTipSeccion.Dispose()
            _toolTipSeccion = Nothing
        End If
    End Sub

    Private Sub btn_salir_seccion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_salir_seccion.Click
        Me.Close()
    End Sub

    Private Sub btnBuscarSeccion_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarSeccion.Click
        Using dlg As New FrmBuscarSeccion()
            dlg.ShowDialog(Me)
        End Using
    End Sub
End Class
