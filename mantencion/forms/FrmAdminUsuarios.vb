Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmAdminUsuarios
    Public filtro As New DataView
    Private _modoEdicion As Boolean = False
    Private _cargando As Boolean = False

    Private Function ObtenerGrillasPermisos() As DataGridView()
        Return New DataGridView() {grillaPerModulos, grillaModOt, grillaPerMp, grillaPerMantenedores}
    End Function

    Private Sub FrmAdminUsuarios_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not TienePermisoAdminUsuarios(Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        _cargando = True
        Try
            If chkVerClave IsNot Nothing Then
                chkVerClave.Checked = False
                chkVerClave.Visible = True
                chkVerClave.Enabled = True
            End If
            If btnGestionPerfiles IsNot Nothing Then
                btnGestionPerfiles.Enabled = Usuario.EsAdministrador
            End If

            Dim usuarioSvc As New Usuario
            usuarioSvc.CrgCmbPerfil(cmbPerfil1)
            opcActivoSi.Checked = True
            usuarioSvc.CrgPermisosFormUsuario(grillaPerModulos, grillaModOt, grillaPerMp, grillaPerMantenedores)
            RecargarGrillaUsuarios(usuarioSvc)
            EstablecerModoNuevo()
            If cmbPerfil1.SelectedIndex >= 0 Then
                AplicarPlantillaPerfilActual()
            End If
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutUsuarios()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Administración de Usuarios", True, Me)
        Finally
            _cargando = False
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub AjustarLayoutUsuarios()
        If chkVerClave IsNot Nothing AndAlso lblPass IsNot Nothing AndAlso txtClave IsNot Nothing Then
            chkVerClave.Left = Math.Max(lblPass.Right + 8, txtClave.Right - chkVerClave.Width)
            txtClave.Width = Math.Max(txtClave.Width, chkVerClave.Right - txtClave.Left)
            Dim xPerfil As Integer = txtClave.Right + 10
            lblPerfil.Left = xPerfil
            cmbPerfil1.Left = xPerfil
            btnGestionPerfiles.Left = cmbPerfil1.Right + 4
            btnGestionPerfiles.Top = cmbPerfil1.Top + ((cmbPerfil1.Height - 26) \ 2)
            UiLayoutHelper.ConfigurarMicroBotonIcono(btnGestionPerfiles, 30, 26, My.Resources.Resources.operations)
            grpActivo.Left = Math.Max(grpActivo.Left, btnGestionPerfiles.Right + 10)
            lblBuscarUsuario.Left = grpActivo.Right + 10
            txtBuscarUsuario.Left = lblBuscarUsuario.Left
            txtBuscarUsuario.Width = Math.Max(150, GrpUsuarios.ClientSize.Width - txtBuscarUsuario.Left - 12)
        End If
        UiLayoutHelper.ConfigurarBotonAccion(btnIngUsuario, "Ingresar", My.Resources.Resources.icono_escritura, UiLayoutHelper.AltoBotonEstandar, ToolTipIngresar, "Ingresar nuevo usuario")
        UiLayoutHelper.ConfigurarBotonAccion(btnActUsuario, "Actualizar", My.Resources.Resources.guardar, UiLayoutHelper.AltoBotonEstandar, ToolTipActualizar, "Actualizar usuario seleccionado")
        UiLayoutHelper.ConfigurarBotonAccion(btnDelUsuario, "Eliminar", My.Resources.Resources.eliminar, UiLayoutHelper.AltoBotonEstandar, ToolTipEliminar, "Eliminar usuario seleccionado")
        UiLayoutHelper.ConfigurarBotonAccion(btnLimpiarUser, "Limpiar", My.Resources.Resources.clear, UiLayoutHelper.AltoBotonEstandar, ToolTipLimpiar, "Limpiar campos y volver a modo nuevo")
        UiLayoutHelper.ConfigurarBotonAccion(btnSalirUser, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, ToolTipSalir, "Cerrar Administración de Usuarios")
        UiLayoutHelper.DistribuirFilaBotones(grpOperUsuario, New Button() {btnIngUsuario, btnActUsuario, btnDelUsuario, btnLimpiarUser, btnSalirUser}, 10, 18, 8, UiLayoutHelper.AltoBotonEstandar, 10, 8, True)
        grpOperUsuario.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        grpOperUsuario.Left = 10
        UiLayoutHelper.SepararVertical(grpActivo, grpOperUsuario, 6, False)
        UiLayoutHelper.SepararVertical(grpOperUsuario, grillaUsuarios, 8, True)
        If pnlAccionesPermisos IsNot Nothing Then
            UiLayoutHelper.VincularBarraDerecha(pnlAccionesPermisos, 6, 3, 8, UiLayoutHelper.AltoBotonEstandar, btnAplicarPlantilla, btnMarcarTodosPerm, btnDesmarcarTodosPerm)
        End If
    End Sub

    Private Sub FrmAdminUsuarios_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutUsuarios()
    End Sub

    Private Sub FrmAdminUsuarios_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutUsuarios()
        End If
    End Sub

    Public Sub PrepararNuevoUsuario(ByVal rut As String, ByVal nombreUsuario As String)
        EstablecerModoNuevo()
        txtRutUsuario.Text = If(rut, String.Empty).Trim()
        txtNomUsuario.Text = If(nombreUsuario, String.Empty).Trim()
        txtClave.Text = String.Empty
        opcActivoSi.Checked = True
        If cmbPerfil1.SelectedIndex >= 0 Then
            AplicarPlantillaPerfilActual()
        End If
        txtClave.Focus()
    End Sub

    Private Sub RecargarGrillaUsuarios(Optional ByVal usuarioSvc As Usuario = Nothing)
        Dim svc As Usuario = If(usuarioSvc, New Usuario())
        Dim DS As New DataSet
        svc.CrgUsuarios(DS)
        grillaUsuarios.SuspendLayout()
        Try
            If DS.Tables.Count > 0 Then
                Dim tabla As DataTable = DS.Tables(0)
                If tabla.Columns.Count > 2 Then
                    tabla.Columns(2).ReadOnly = False
                    For Each dr As DataRow In tabla.Rows
                        dr(2) = "••••••••"
                    Next
                End If
                filtro = New DataView(tabla)
                AplicarFiltroActualSinExcepcion()
                grillaUsuarios.DataSource = filtro
                ConfigurarEstiloGrillaUsuarios()
            End If
        Finally
            grillaUsuarios.ResumeLayout(False)
        End Try
        Utilitarios.AjustarColumnasGrilla(grillaUsuarios)
    End Sub

    Private Sub EstablecerModoNuevo()
        _modoEdicion = False
        txtRutUsuario.Enabled = True
        txtClave.PlaceholderText = "Contraseña (máx. 128)"
        If chkVerClave IsNot Nothing Then chkVerClave.Checked = False
        txtClave.UseSystemPasswordChar = True
        btnIngUsuario.Enabled = True
        btnActUsuario.Enabled = False
        btnDelUsuario.Enabled = False
        If lblModoUsuario IsNot Nothing Then
            lblModoUsuario.Text = "Modo: Nuevo usuario (ingrese datos o doble clic en tabla para editar)"
            lblModoUsuario.ForeColor = Utilitarios.ColorDeepNavy
        End If
    End Sub

    Private Sub EstablecerModoEdicion(ByVal rut As String, ByVal nombreUsuario As String)
        _modoEdicion = True
        txtRutUsuario.Enabled = False
        txtClave.Text = String.Empty
        txtClave.PlaceholderText = "(sin cambios — escribir solo para cambiar)"
        If chkVerClave IsNot Nothing Then chkVerClave.Checked = False
        txtClave.UseSystemPasswordChar = True
        btnIngUsuario.Enabled = False
        btnActUsuario.Enabled = True
        btnDelUsuario.Enabled = True
        If lblModoUsuario IsNot Nothing Then
            lblModoUsuario.Text = String.Format("Modo: Editando usuario '{0}' (RUT {1})", nombreUsuario, rut)
            lblModoUsuario.ForeColor = Utilitarios.ColorPrimario
        End If
    End Sub

    Private Sub ConfirmarEdicionGrillasPermisos()
        For Each grilla In ObtenerGrillasPermisos()
            If grilla IsNot Nothing AndAlso grilla.IsCurrentCellInEditMode Then
                grilla.EndEdit()
            End If
        Next
    End Sub

    Private Function RecolectarPermisosGrillas() As Dictionary(Of Integer, Boolean)
        ConfirmarEdicionGrillasPermisos()
        Dim mapa As New Dictionary(Of Integer, Boolean)()
        For Each grilla In ObtenerGrillasPermisos()
            If grilla Is Nothing Then Continue For
            For i As Integer = 0 To grilla.RowCount - 1
                Dim row = grilla.Rows(i)
                If row.IsNewRow Then Continue For
                Dim idPerm As Integer
                If row.Cells(0).Value IsNot Nothing AndAlso Not IsDBNull(row.Cells(0).Value) AndAlso
                   Integer.TryParse(row.Cells(0).Value.ToString().Trim(), idPerm) Then
                    Dim valObj As Object = row.Cells(2).Value
                    Dim activo As Boolean = (valObj IsNot Nothing AndAlso Not IsDBNull(valObj) AndAlso Convert.ToBoolean(valObj))
                    mapa(idPerm) = activo
                End If
            Next
        Next
        Return mapa
    End Function

    Private Sub AplicarMapaPermisosAGrillas(ByVal mapa As Dictionary(Of Integer, Boolean))
        For Each grilla In ObtenerGrillasPermisos()
            If grilla Is Nothing OrElse grilla.Columns.Count < 3 Then Continue For
            For i As Integer = 0 To grilla.RowCount - 1
                Dim row = grilla.Rows(i)
                If row.IsNewRow Then Continue For
                Dim idPerm As Integer
                If row.Cells(0).Value IsNot Nothing AndAlso Not IsDBNull(row.Cells(0).Value) AndAlso
                   Integer.TryParse(row.Cells(0).Value.ToString().Trim(), idPerm) Then
                    Dim estado As Boolean = False
                    If mapa IsNot Nothing Then mapa.TryGetValue(idPerm, estado)
                    row.Cells(2).Value = estado
                Else
                    row.Cells(2).Value = False
                End If
            Next
            grilla.RefreshEdit()
        Next
    End Sub

    Private Sub MarcarTodosLosPermisos(ByVal estado As Boolean)
        For Each grilla In ObtenerGrillasPermisos()
            If grilla Is Nothing OrElse grilla.Columns.Count < 3 Then Continue For
            For i As Integer = 0 To grilla.RowCount - 1
                Dim row = grilla.Rows(i)
                If Not row.IsNewRow Then
                    row.Cells(2).Value = estado
                End If
            Next
            grilla.RefreshEdit()
        Next
    End Sub

    Private Sub AplicarPlantillaPerfilActual()
        If cmbPerfil1.SelectedValue Is Nothing OrElse TypeOf cmbPerfil1.SelectedValue Is DataRowView Then Exit Sub
        Dim idPerfil As Integer
        If Not Integer.TryParse(cmbPerfil1.SelectedValue.ToString(), idPerfil) Then Exit Sub
        Dim usuario As New Usuario
        Dim plantilla = usuario.ObtenerPlantillaPermisosPerfil(idPerfil, cmbPerfil1.Text)
        AplicarMapaPermisosAGrillas(plantilla)
    End Sub

    Private Shared Function TienePermisoAdminUsuarios(ByVal owner As IWin32Window) As Boolean
        If Not Usuario.UsuarioAutenticado Then
            If owner IsNot Nothing Then
                MessageBox.Show(owner, "Debe iniciar sesión para administrar usuarios o perfiles.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            Return False
        End If
        If Usuario.TienePermisoModulo(Usuario.PermisoAdminUsuarios) Then Return True
        If owner IsNot Nothing Then
            MessageBox.Show(owner, "No posee permisos para administrar usuarios o perfiles.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        Return False
    End Function

    Private Sub btnIngUsuario_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnIngUsuario.Click
        If Not TienePermisoAdminUsuarios(Me) Then Exit Sub
        Try
            Dim usuario As New Usuario
            Dim cod_resp As Integer = 0
            Dim resp As String = ""

            If Not usuario.ValidarIngUser(resp, True, Me) Then
                MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            Dim permisos = RecolectarPermisosGrillas()
            Dim idPerfilStr As String = If(cmbPerfil1.SelectedValue IsNot Nothing, cmbPerfil1.SelectedValue.ToString(), String.Empty)

            usuario.GuardarUsuarioCompleto(True, txtRutUsuario.Text.Trim(), idPerfilStr, txtNomUsuario.Text.Trim(), txtClave.Text.Trim(), opcActivoSi.Checked, permisos, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)

            If cod_resp = 1 Then
                MessageBox.Show(Me, resp, "Administración de Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarFormularioCompleto(usuario)
            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Ingresar Usuario", True, Me)
        End Try
    End Sub

    Private Sub btnActUsuario_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnActUsuario.Click
        If Not TienePermisoAdminUsuarios(Me) Then Exit Sub
        Try
            If Not _modoEdicion Then
                MessageBox.Show(Me, "Seleccione un usuario con doble clic desde la tabla antes de actualizar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            Dim usuario As New Usuario
            Dim cod_resp As Integer = 0
            Dim resp As String = ""

            If Not usuario.ValidarIngUser(resp, False, Me) Then
                MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            Dim permisos = RecolectarPermisosGrillas()
            Dim idPerfilStr As String = If(cmbPerfil1.SelectedValue IsNot Nothing, cmbPerfil1.SelectedValue.ToString(), String.Empty)
            Dim rutEditado As String = txtRutUsuario.Text.Trim()
            Dim nomEditado As String = txtNomUsuario.Text.Trim()
            Dim claveEditada As String = txtClave.Text.Trim()

            usuario.GuardarUsuarioCompleto(False, rutEditado, idPerfilStr, nomEditado, claveEditada, opcActivoSi.Checked, permisos, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)

            If cod_resp = 1 Then
                ' Si el usuario modificado corresponde a la sesión activa, refrescar permisos en caliente
                If String.Equals(rutEditado, Usuario.RutUsuarioActual, StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(nomEditado, Usuario.NombreUsuarioActual, StringComparison.OrdinalIgnoreCase) Then
                    usuario.RefrescarPermisosSesionActual()
                    principal.lblUsuario.Text = UCase(nomEditado)
                End If
                MessageBox.Show(Me, resp, "Administración de Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarFormularioCompleto(usuario)
            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Actualizar Usuario", True, Me)
        End Try
    End Sub

    Private Sub btnDelUsuario_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelUsuario.Click
        If Not TienePermisoAdminUsuarios(Me) Then Exit Sub
        Try
            Dim rutSel As String = txtRutUsuario.Text.Trim()
            Dim nomSel As String = txtNomUsuario.Text.Trim()
            If Not _modoEdicion OrElse String.IsNullOrEmpty(rutSel) Then
                MessageBox.Show(Me, "Seleccione un usuario con doble clic desde la tabla antes de eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            If MessageBox.Show(Me, String.Format("¿Está seguro que desea eliminar permanentemente al usuario '{0}' (RUT {1}) del sistema?", UCase(nomSel), rutSel), "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                Dim usuario As New Usuario
                Dim cod_resp As Integer = 0
                Dim resp As String = ""

                usuario.DelUsuario(rutSel, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)

                If cod_resp = 1 Then
                    MessageBox.Show(Me, resp, "Administración de Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LimpiarFormularioCompleto(usuario)
                ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                    MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Eliminar Usuario", True, Me)
        End Try
    End Sub

    Private Sub LimpiarFormularioCompleto(Optional ByVal usuarioSvc As Usuario = Nothing)
        Dim usuario As Usuario = If(usuarioSvc, New Usuario())
        _cargando = True
        Try
            txtRutUsuario.Text = String.Empty
            txtNomUsuario.Text = String.Empty
            txtClave.Text = String.Empty
            opcActivoSi.Checked = True
            EstablecerModoNuevo()
            RecargarGrillaUsuarios(usuario)
            usuario.CrgPermisosFormUsuario(grillaPerModulos, grillaModOt, grillaPerMp, grillaPerMantenedores)
            If cmbPerfil1.SelectedIndex >= 0 Then
                AplicarPlantillaPerfilActual()
            End If
        Finally
            _cargando = False
        End Try
    End Sub

    Public Sub ConfigurarEstiloGrillaUsuarios()
        If grillaUsuarios Is Nothing OrElse grillaUsuarios.Columns.Count < 5 Then Exit Sub
        With grillaUsuarios
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .RowTemplate.Height = 24

            If .Columns.Count > 0 Then
                With .Columns(0)
                    .HeaderText = "RUT"
                    .Width = 95
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .Tag = "Fijo"
                End With
            End If

            If .Columns.Count > 1 Then
                With .Columns(1)
                    .HeaderText = "Nombre de Usuario"
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                    .HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                End With
            End If

            If .Columns.Count > 2 Then
                With .Columns(2)
                    .HeaderText = "Contraseña"
                    .Width = 110
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                    .HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                    .Tag = "Fijo"
                End With
            End If

            If .Columns.Count > 3 Then
                With .Columns(3)
                    .HeaderText = "Perfil"
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
                    .HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft
                End With
            End If

            If .Columns.Count > 4 Then
                With .Columns(4)
                    .HeaderText = "Estado"
                    .Width = 70
                    .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
                    .Tag = "Fijo"
                End With
            End If
        End With
    End Sub

    Private Sub btnLimpiarUser_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiarUser.Click
        txtBuscarUsuario.Text = String.Empty
        LimpiarFormularioCompleto()
        txtRutUsuario.Focus()
    End Sub

    Private Sub btnSalirUser_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalirUser.Click
        Me.Close()
    End Sub

    Private Sub grillaUsuarios_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaUsuarios.CellDoubleClick
        If e.RowIndex < 0 OrElse e.RowIndex >= grillaUsuarios.RowCount Then Exit Sub
        Try
            Dim row As DataGridViewRow = grillaUsuarios.Rows(e.RowIndex)
            If row Is Nothing OrElse row.IsNewRow Then Exit Sub

            Dim rutVal As String = If(row.Cells(0).Value Is Nothing OrElse IsDBNull(row.Cells(0).Value), String.Empty, row.Cells(0).Value.ToString().Trim())
            Dim nomVal As String = If(row.Cells(1).Value Is Nothing OrElse IsDBNull(row.Cells(1).Value), String.Empty, row.Cells(1).Value.ToString().Trim())
            Dim perfilVal As String = If(row.Cells(3).Value Is Nothing OrElse IsDBNull(row.Cells(3).Value), String.Empty, row.Cells(3).Value.ToString().Trim())
            Dim estadoVal As String = If(row.Cells(4).Value Is Nothing OrElse IsDBNull(row.Cells(4).Value), String.Empty, row.Cells(4).Value.ToString().Trim())

            _cargando = True
            Try
                txtRutUsuario.Text = rutVal
                txtNomUsuario.Text = nomVal
                If Not String.IsNullOrEmpty(perfilVal) Then
                    cmbPerfil1.Text = perfilVal
                End If
                If String.Equals(estadoVal, "A", StringComparison.OrdinalIgnoreCase) Then
                    opcActivoSi.Checked = True
                Else
                    opcActivoNo.Checked = True
                End If
                EstablecerModoEdicion(rutVal, nomVal)
                Dim esPropioNoAdmin As Boolean = Not Usuario.EsAdministrador AndAlso
                                                 (String.Equals(rutVal, Usuario.RutUsuarioActual, StringComparison.OrdinalIgnoreCase) OrElse
                                                  String.Equals(nomVal, Usuario.NombreUsuarioActual, StringComparison.OrdinalIgnoreCase))
                If (Not Usuario.EsAdministrador AndAlso Usuario.EsPerfilAdministrador(perfilVal)) OrElse esPropioNoAdmin Then
                    btnActUsuario.Enabled = False
                    btnDelUsuario.Enabled = False
                End If

                Dim usrMgr As New Usuario
                Dim mapaPermisos = usrMgr.ObtenerMapaPermisosUsuario(rutVal)
                AplicarMapaPermisosAGrillas(mapaPermisos)
            Finally
                _cargando = False
            End Try
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Datos y Permisos de Usuario", True, Me)
        End Try
    End Sub

    Private Sub txtBuscarUsuario_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBuscarUsuario.TextChanged
        AplicarFiltroActualSinExcepcion()
    End Sub

    Private Sub AplicarFiltroActualSinExcepcion()
        If filtro Is Nothing OrElse filtro.Table Is Nothing Then Exit Sub
        Try
            Dim q As String = Utilitarios.EscaparLike(txtBuscarUsuario.Text.Trim())
            If String.IsNullOrEmpty(q) Then
                filtro.RowFilter = String.Empty
            Else
                filtro.RowFilter = String.Format("RUT LIKE '%{0}%' OR NOMBRE LIKE '%{0}%' OR PERFIL LIKE '%{0}%' OR ESTADO LIKE '%{0}%'", q)
            End If
        Catch
            filtro.RowFilter = String.Empty
        End Try
    End Sub

    Private Sub txtRutUsuario_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtRutUsuario.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub chkVerClave_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkVerClave.CheckedChanged
        txtClave.UseSystemPasswordChar = Not chkVerClave.Checked
    End Sub

    Private Sub cmbPerfil1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbPerfil1.SelectedIndexChanged
        If _cargando OrElse _modoEdicion Then Exit Sub
        AplicarPlantillaPerfilActual()
    End Sub

    Private Sub btnAplicarPlantilla_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAplicarPlantilla.Click
        AplicarPlantillaPerfilActual()
    End Sub

    Private Sub btnMarcarTodosPerm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMarcarTodosPerm.Click
        MarcarTodosLosPermisos(True)
    End Sub

    Private Sub btnDesmarcarTodosPerm_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDesmarcarTodosPerm.Click
        MarcarTodosLosPermisos(False)
    End Sub

    Private Sub GrillaPermisos_CurrentCellDirtyStateChanged(ByVal sender As Object, ByVal e As EventArgs) Handles grillaPerModulos.CurrentCellDirtyStateChanged, grillaModOt.CurrentCellDirtyStateChanged, grillaPerMp.CurrentCellDirtyStateChanged, grillaPerMantenedores.CurrentCellDirtyStateChanged
        Dim dgv = TryCast(sender, DataGridView)
        If dgv IsNot Nothing AndAlso dgv.IsCurrentCellDirty Then
            dgv.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub grillaUsuarios_CellFormatting(ByVal sender As Object, ByVal e As DataGridViewCellFormattingEventArgs) Handles grillaUsuarios.CellFormatting
        ' Enmascarar siempre las contraseñas en la grilla principal para evitar exposición de credenciales
        If e.ColumnIndex = 2 AndAlso e.Value IsNot Nothing AndAlso Not IsDBNull(e.Value) Then
            e.Value = "••••••••"
            e.FormattingApplied = True
        End If
    End Sub

    Private Sub btnGestionPerfiles_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGestionPerfiles.Click
        If Not Usuario.UsuarioAutenticado OrElse Not Usuario.EsAdministrador Then
            MessageBox.Show(Me, "Solo los usuarios con perfil Administrador pueden gestionar perfiles.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        MostrarDialogoGestionPerfiles()
    End Sub

    ''' <summary>
    ''' Cuadro modal corporativo para crear, renombrar o eliminar perfiles de usuario (perfiles_usuario).
    ''' </summary>
    Private Sub MostrarDialogoGestionPerfiles()
        Dim perfilSeleccionadoAnterior As String = cmbPerfil1.Text
        Dim usuarioSvc As New Usuario()

        Using dlg As New Form(),
              fntTit As New Font("Segoe UI", 10.0F, FontStyle.Bold),
              fntLbl As New Font("Segoe UI", 9.0F, FontStyle.Bold)
            dlg.Text = "Gestión de Perfiles de Usuario"
            dlg.StartPosition = FormStartPosition.CenterParent
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog
            dlg.MaximizeBox = False
            dlg.MinimizeBox = False
            dlg.ClientSize = New Size(478, 360)
            dlg.BackColor = Utilitarios.ColorFondoPanel

            Dim lblTitulo As New Label() With {
                .Text = "Administrar Perfiles (Crear, Renombrar y Eliminar)",
                .Font = fntTit,
                .ForeColor = Utilitarios.ColorPrimario,
                .Location = New Point(14, 12),
                .AutoSize = True
            }

            Dim lblNombre As New Label() With {
                .Text = "Nombre del Perfil:",
                .Font = fntLbl,
                .ForeColor = Utilitarios.ColorTextoPrincipal,
                .Location = New Point(14, 44),
                .AutoSize = True
            }

            Dim txtNombrePerfil As New TextBox() With {
                .Location = New Point(14, 65),
                .Size = New Size(262, 24),
                .MaxLength = 50
            }

            Dim btnCrear As New Button() With {
                .Text = "Agregar",
                .Location = New Point(282, 63),
                .Size = New Size(78, 27)
            }
            Dim btnGuardarNombre As New Button() With {
                .Text = "Renombrar",
                .Location = New Point(366, 63),
                .Size = New Size(98, 27),
                .Enabled = False
            }

            Dim dgvPerfiles As New DataGridView() With {
                .Location = New Point(14, 100),
                .Size = New Size(450, 204),
                .ReadOnly = True,
                .AllowUserToAddRows = False,
                .AllowUserToDeleteRows = False,
                .AllowUserToResizeRows = False,
                .MultiSelect = False,
                .RowHeadersVisible = False,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            }

            Dim btnEliminar As New Button() With {
                .Text = "Eliminar Seleccionado",
                .Location = New Point(14, 316),
                .Size = New Size(165, 30),
                .Enabled = False
            }
            Dim btnLimpiarPerfil As New Button() With {
                .Text = "Limpiar",
                .Location = New Point(187, 316),
                .Size = New Size(85, 30)
            }
            Dim btnCerrar As New Button() With {
                .Text = "Cerrar",
                .Location = New Point(379, 316),
                .Size = New Size(85, 30),
                .DialogResult = DialogResult.OK
            }
            dlg.CancelButton = btnCerrar

            Dim idSeleccionado As Integer = 0

            Dim recargarLista As Action =
                Sub()
                    Dim dt As DataTable = Nothing
                    usuarioSvc.ObtenerPerfiles(dt)
                    dgvPerfiles.DataSource = dt
                    If dgvPerfiles.Columns.Count >= 3 Then
                        dgvPerfiles.Columns(0).HeaderText = "ID"
                        dgvPerfiles.Columns(0).FillWeight = 20
                        dgvPerfiles.Columns(1).HeaderText = "Nombre de Perfil"
                        dgvPerfiles.Columns(1).FillWeight = 55
                        dgvPerfiles.Columns(2).HeaderText = "Usuarios"
                        dgvPerfiles.Columns(2).FillWeight = 25
                    End If
                    idSeleccionado = 0
                    txtNombrePerfil.Text = String.Empty
                    btnGuardarNombre.Enabled = False
                    btnEliminar.Enabled = False
                End Sub

            AddHandler dgvPerfiles.SelectionChanged,
                Sub(s2, e2)
                    If dgvPerfiles.SelectedRows.Count = 0 Then Exit Sub
                    Dim row = dgvPerfiles.SelectedRows(0)
                    If row.Cells(0).Value IsNot Nothing AndAlso Integer.TryParse(row.Cells(0).Value.ToString(), idSeleccionado) Then
                        txtNombrePerfil.Text = If(row.Cells(1).Value, String.Empty).ToString().Trim()
                        Dim esAdmin As Boolean = (idSeleccionado = 100 OrElse Usuario.EsPerfilAdministrador(txtNombrePerfil.Text))
                        btnGuardarNombre.Enabled = Not esAdmin
                        btnEliminar.Enabled = Not esAdmin
                    End If
                End Sub

            AddHandler btnLimpiarPerfil.Click,
                Sub(s2, e2)
                    dgvPerfiles.ClearSelection()
                    idSeleccionado = 0
                    txtNombrePerfil.Text = String.Empty
                    btnGuardarNombre.Enabled = False
                    btnEliminar.Enabled = False
                    txtNombrePerfil.Focus()
                End Sub

            AddHandler btnCrear.Click,
                Sub(s2, e2)
                    Dim cod As Integer = 0
                    Dim msg As String = String.Empty
                    usuarioSvc.IngPerfil(txtNombrePerfil.Text, Usuario.ObtenerSesionActualSegura(), cod, msg)
                    If cod = 1 Then
                        MessageBox.Show(dlg, msg, "Perfiles", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        recargarLista()
                    ElseIf Not String.IsNullOrWhiteSpace(msg) Then
                        MessageBox.Show(dlg, msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Sub

            AddHandler btnGuardarNombre.Click,
                Sub(s2, e2)
                    Dim cod As Integer = 0
                    Dim msg As String = String.Empty
                    usuarioSvc.UpdPerfil(idSeleccionado, txtNombrePerfil.Text, Usuario.ObtenerSesionActualSegura(), cod, msg)
                    If cod = 1 Then
                        MessageBox.Show(dlg, msg, "Perfiles", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        recargarLista()
                    ElseIf Not String.IsNullOrWhiteSpace(msg) Then
                        MessageBox.Show(dlg, msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Sub

            AddHandler btnEliminar.Click,
                Sub(s2, e2)
                    If idSeleccionado <= 0 Then Exit Sub
                    If MessageBox.Show(dlg, "¿Desea eliminar el perfil '" & txtNombrePerfil.Text.Trim() & "'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
                        Exit Sub
                    End If
                    Dim cod As Integer = 0
                    Dim msg As String = String.Empty
                    usuarioSvc.DelPerfil(idSeleccionado, Usuario.ObtenerSesionActualSegura(), cod, msg)
                    If cod = 1 Then
                        MessageBox.Show(dlg, msg, "Perfiles", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        recargarLista()
                    ElseIf Not String.IsNullOrWhiteSpace(msg) Then
                        MessageBox.Show(dlg, msg, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End Sub

            dlg.Controls.AddRange(New Control() {lblTitulo, lblNombre, txtNombrePerfil, btnCrear, btnGuardarNombre, dgvPerfiles, btnEliminar, btnLimpiarPerfil, btnCerrar})
            recargarLista()
            Utilitarios.AplicarTemaModerno(dlg)
            dlg.ShowDialog(Me)
        End Using

        ' Refrescar combo y grilla principal con los perfiles actualizados
        _cargando = True
        Try
            usuarioSvc.CrgCmbPerfil(cmbPerfil1)
            If Not String.IsNullOrWhiteSpace(perfilSeleccionadoAnterior) Then
                cmbPerfil1.Text = perfilSeleccionadoAnterior
            End If
            RecargarGrillaUsuarios(usuarioSvc)
        Finally
            _cargando = False
        End Try
    End Sub
End Class
