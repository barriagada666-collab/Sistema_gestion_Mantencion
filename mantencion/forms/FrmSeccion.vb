Public Class FrmSeccion
    Private _toolTipSeccion As ToolTip
    Private _cmbPlanta As ComboBox
    Private _chkSeccionActiva As CheckBox
    Private _btnToggleEstado As Button
    Private _grpListado As GroupBox
    Private _txtFiltro As TextBox
    Private _chkSoloActivas As CheckBox
    Private _dgvSecciones As DataGridView
    Private _dgvDetalleSeccion As DataGridView
    Private _vistaSecciones As DataView

    Public Sub New()
        InitializeComponent()
        InicializarControlesExtendidos()
    End Sub

    Private Sub InicializarControlesExtendidos()
        GrpSeccion.Location = New Point(13, 14)
        GrpSeccion.Size = New Size(692, 84)
        lblCodSeccion.Location = New Point(8, 22)
        txtCodSeccion.Location = New Point(8, 42)
        txtCodSeccion.Size = New Size(86, 20)

        lblDescSeccion.Location = New Point(104, 22)
        txtDescSeccion.Location = New Point(104, 42)
        txtDescSeccion.Size = New Size(168, 20)
        txtDescSeccion.MaxLength = 20

        Dim lblPlanta As New Label() With {.Text = "Planta Asociada", .AutoSize = True, .Location = New Point(282, 22), .Font = lblDescSeccion.Font}
        _cmbPlanta = New ComboBox() With {.Name = "cmbPlantaSeccion", .Location = New Point(282, 41), .Size = New Size(206, 21), .DropDownStyle = ComboBoxStyle.DropDownList}
        _chkSeccionActiva = New CheckBox() With {.Name = "chkSeccionActiva", .Text = "Activa", .AutoSize = True, .Checked = True, .Location = New Point(498, 43)}
        btnBuscarSeccion.Location = New Point(584, 38)
        btnBuscarSeccion.Size = New Size(94, 26)
        GrpSeccion.Controls.AddRange(New Control() {lblPlanta, _cmbPlanta, _chkSeccionActiva})

        GrpOperaciones.Location = New Point(13, 108)
        GrpOperaciones.Size = New Size(382, 62)
        _btnToggleEstado = New Button() With {
            .Name = "btnToggleEstadoSeccion",
            .Text = "Activar / Desactivar",
            .Size = New Size(180, 29),
            .Location = New Point(188, 24),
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
            .Location = New Point(13, 178),
            .Size = New Size(994, 470),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(229, 235, 235)
        }

        Dim lblF As New Label() With {.Text = "Buscar sección:", .AutoSize = True, .Location = New Point(12, 26)}
        _txtFiltro = New TextBox() With {.Name = "txtFiltroSeccion", .Location = New Point(112, 22), .Size = New Size(260, 22), .PlaceholderText = "Código, descripción o planta..."}
        AddHandler _txtFiltro.TextChanged, Sub() AplicarFiltroSecciones()
        _chkSoloActivas = New CheckBox() With {.Name = "chkSoloActivasSecc", .Text = "Solo activas", .AutoSize = True, .Location = New Point(386, 25), .Checked = False}
        AddHandler _chkSoloActivas.CheckedChanged, Sub() AplicarFiltroSecciones()

        Dim lblDet As New Label() With {
            .Text = "Personal asignado a la sección seleccionada:",
            .AutoSize = True,
            .Location = New Point(604, 26),
            .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.0F, FontStyle.Bold)
        }

        _dgvSecciones = New DataGridView() With {
            .Name = "dgvSecciones",
            .Location = New Point(12, 54),
            .Size = New Size(576, 404),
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
            .Size = New Size(378, 404),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }

        _grpListado.Controls.AddRange(New Control() {lblF, _txtFiltro, _chkSoloActivas, lblDet, _dgvSecciones, _dgvDetalleSeccion})
        Me.Controls.Add(_grpListado)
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
        Finally
            Me.ResumeLayout(True)
        End Try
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
