Imports Microsoft.Data.SqlClient

Public Class Login

    Private Shared ReadOnly _logoLateralCache As Image = My.Resources.Resources.cambiaso_logo_nuevo
    Private _intentosFallidos As Integer = 0
    Private _bloqueoHastaUtc As DateTime = DateTime.MinValue
    Private _cargandoDestino As Boolean = False
    Private _indiceDestinoActual As Integer = 0
    Private _indiceOpcionPersonalizar As Integer = -1
    Private _toolTipLogin As ToolTip

    Private Sub Login_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles Me.FormClosed
        If _toolTipLogin IsNot Nothing Then
            _toolTipLogin.Dispose()
            _toolTipLogin = Nothing
        End If
    End Sub

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        If _bloqueoHastaUtc > DateTime.UtcNow Then
            Dim segRestantes As Integer = Math.Max(1, CInt(Math.Ceiling((_bloqueoHastaUtc - DateTime.UtcNow).TotalSeconds)))
            MessageBox.Show(Me, String.Format("Demasiados intentos fallidos. Espere {0} segundo(s) antes de volver a intentar.", segRestantes), "Seguridad de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Password.Focus()
            Exit Sub
        End If

        Dim nombreUsuario As String = User.Text.Trim()
        Dim clave As String = Password.Text

        If String.IsNullOrEmpty(nombreUsuario) Then
            MessageBox.Show(Me, "Debe ingresar su nombre de usuario.", "Inicio de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            User.Focus()
            Exit Sub
        End If
        If String.IsNullOrEmpty(clave) Then
            MessageBox.Show(Me, "Debe ingresar su contraseña.", "Inicio de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Password.Focus()
            Exit Sub
        End If

        Dim usuario As New Usuario
        Dim cod_resp As Integer = 0
        Dim resp As String = ""

        Me.Cursor = Cursors.WaitCursor
        OK.Enabled = False
        Try
            usuario.buscarUsuario(nombreUsuario, clave, cod_resp, resp)
        Finally
            OK.Enabled = True
            Me.Cursor = Cursors.Default
        End Try

        If cod_resp = 1 Then
            _intentosFallidos = 0
            _bloqueoHastaUtc = DateTime.MinValue
            usuario.CrgPermisosUsuarioLogin(nombreUsuario, clave, "0")
            If Not Usuario.UsuarioAutenticado Then
                MessageBox.Show(Me, "No fue posible cargar los permisos del usuario. Revise la conexión SQL.", "Inicio de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Password.Focus()
                Exit Sub
            End If
            principal.lblUsuario.Text = UCase(nombreUsuario)
            Nodo.PrecalentarCachesAsync()
            principal.Show()
            Me.Close()
        ElseIf cod_resp = -1 Then
            ' El error técnico/red ya fue capturado, guardado en disco y explicado al usuario por RegistroErrores.
            Password.Focus()
        Else
            _intentosFallidos += 1
            If _intentosFallidos >= 5 Then
                _bloqueoHastaUtc = DateTime.UtcNow.AddSeconds(15)
            End If
            Dim msgValidacion As String = If(String.IsNullOrWhiteSpace(resp), "Usuario o contraseña incorrectos.", resp)
            MessageBox.Show(Me, msgValidacion, "Validación de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Password.Text = ""
            User.Focus()
        End If
    End Sub

    Private Sub Login_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            Conexion.PrecalentarPool()
            Utilitarios.RegistrarTemaGlobal()
            Utilitarios.AplicarTemaModerno(Me)
            Me.BackColor = Utilitarios.ColorFondoPanel
            UsernameLabel.BackColor = Utilitarios.ColorFondoPanel
            PasswordLabel.BackColor = Utilitarios.ColorFondoPanel
            lblDestinoConexion.BackColor = Utilitarios.ColorFondoPanel
            If _toolTipLogin Is Nothing Then _toolTipLogin = New ToolTip()
            _toolTipLogin.SetToolTip(cmbEntornoDestino, "Seleccione la base de datos o servidor SQL al que desea conectarse antes de iniciar sesión")
            _toolTipLogin.SetToolTip(btnConfigServidor, "Configurar servidor, base de datos o credenciales SQL")
            CargarSelectorDestinoConexion()
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub Login_VisibleChanged(ByVal sender As Object, ByVal e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible AndAlso Me.IsHandleCreated Then
            CargarSelectorDestinoConexion()
        End If
    End Sub

    Private Sub CargarSelectorDestinoConexion()
        If cmbEntornoDestino Is Nothing OrElse cmbEntornoDestino.IsDisposed Then Exit Sub
        _cargandoDestino = True
        Try
            Dim sbActual = Conexion.ObtenerParametrosActuales()
            Dim sbProd = New SqlConnectionStringBuilder(Conexion.ObtenerCadenaPorEntorno(False, True))
            Dim sbPruebas = New SqlConnectionStringBuilder(Conexion.ObtenerCadenaPorEntorno(True, True))

            cmbEntornoDestino.Items.Clear()
            cmbEntornoDestino.Items.Add(String.Format("Producción ({0} · {1})", sbProd.DataSource, sbProd.InitialCatalog))
            cmbEntornoDestino.Items.Add(String.Format("Pruebas ({0} · {1})", sbPruebas.DataSource, sbPruebas.InitialCatalog))

            Dim idxSel As Integer = 0
            If Conexion.EsEntornoPruebasActual() Then
                idxSel = 1
            ElseIf Not Conexion.EsEntornoProduccionActual() Then
                cmbEntornoDestino.Items.Add(String.Format("Personalizado ({0} · {1})", sbActual.DataSource, sbActual.InitialCatalog))
                idxSel = 2
            End If

            _indiceOpcionPersonalizar = cmbEntornoDestino.Items.Add("Configurar otro servidor / BD...")
            _indiceDestinoActual = idxSel
            cmbEntornoDestino.SelectedIndex = idxSel
        Catch
        Finally
            _cargandoDestino = False
        End Try
    End Sub

    Private Sub AbrirConfiguracionConexion()
        Try
            Using frmCfg As New FrmConfiguracionServidor()
                If frmCfg.ShowDialog(Me) = DialogResult.OK Then
                    Conexion.PrecalentarPool()
                End If
            End Using
            CargarSelectorDestinoConexion()
            If Not String.IsNullOrWhiteSpace(User.Text) Then
                Password.Focus()
            Else
                User.Focus()
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Configurar Conexión SQL", True, Me, False)
        End Try
    End Sub

    Private Sub cmbEntornoDestino_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles cmbEntornoDestino.SelectedIndexChanged
        If _cargandoDestino Then Exit Sub
        Dim idx As Integer = cmbEntornoDestino.SelectedIndex
        If idx < 0 OrElse idx = _indiceDestinoActual Then Exit Sub

        If idx = _indiceOpcionPersonalizar Then
            _cargandoDestino = True
            Try
                cmbEntornoDestino.SelectedIndex = _indiceDestinoActual
            Finally
                _cargandoDestino = False
            End Try
            AbrirConfiguracionConexion()
            Exit Sub
        End If

        If idx = 0 OrElse idx = 1 Then
            Dim esPruebas As Boolean = (idx = 1)
            Dim res = Conexion.AplicarEntornoPreLogin(esPruebas)
            If res.Exito Then
                _indiceDestinoActual = idx
                Conexion.PrecalentarPool()
            Else
                MessageBox.Show(Me, res.Mensaje, "Conexión SQL", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                CargarSelectorDestinoConexion()
            End If
        End If
    End Sub

    Private Sub btnConfigServidor_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnConfigServidor.Click
        AbrirConfiguracionConexion()
    End Sub

    Private Sub pnlLateral_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles pnlLateral.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Using br As New System.Drawing.Drawing2D.LinearGradientBrush(
            pnlLateral.ClientRectangle,
            Utilitarios.ColorPrimario,
            Utilitarios.ColorSecundario,
            System.Drawing.Drawing2D.LinearGradientMode.Vertical)
            g.FillRectangle(br, pnlLateral.ClientRectangle)
        End Using

        ' Tarjeta blanca redondeada con el logotipo institucional de Cambiaso
        Dim cardW As Integer = Math.Max(80, pnlLateral.Width - 28)
        Dim cardH As Integer = 64
        Dim cardX As Integer = (pnlLateral.Width - cardW) \ 2
        Dim cardY As Integer = 34
        Dim rad As Integer = 10
        Dim d As Integer = rad * 2

        Using gpShadow As New System.Drawing.Drawing2D.GraphicsPath()
            gpShadow.AddArc(cardX + 2, cardY + 3, d, d, 180, 90)
            gpShadow.AddArc(cardX + 2 + cardW - d, cardY + 3, d, d, 270, 90)
            gpShadow.AddArc(cardX + 2 + cardW - d, cardY + 3 + cardH - d, d, d, 0, 90)
            gpShadow.AddArc(cardX + 2, cardY + 3 + cardH - d, d, d, 90, 90)
            gpShadow.CloseFigure()
            Using brShadow As New SolidBrush(Color.FromArgb(45, 0, 0, 0))
                g.FillPath(brShadow, gpShadow)
            End Using
        End Using

        Using gpCard As New System.Drawing.Drawing2D.GraphicsPath()
            gpCard.AddArc(cardX, cardY, d, d, 180, 90)
            gpCard.AddArc(cardX + cardW - d, cardY, d, d, 270, 90)
            gpCard.AddArc(cardX + cardW - d, cardY + cardH - d, d, d, 0, 90)
            gpCard.AddArc(cardX, cardY + cardH - d, d, d, 90, 90)
            gpCard.CloseFigure()
            Using brCard As New SolidBrush(Color.White)
                g.FillPath(brCard, gpCard)
            End Using
        End Using

        Try
            Dim logo As Image = _logoLateralCache
            If logo IsNot Nothing AndAlso logo.Height > 0 Then
                Dim maxW As Integer = cardW - 18
                Dim maxH As Integer = cardH - 14
                Dim ratio As Double = Math.Min(CDbl(maxW) / logo.Width, CDbl(maxH) / logo.Height)
                Dim drawW As Integer = CInt(Math.Round(logo.Width * ratio))
                Dim drawH As Integer = CInt(Math.Round(logo.Height * ratio))
                Dim drawX As Integer = cardX + (cardW - drawW) \ 2
                Dim drawY As Integer = cardY + (cardH - drawH) \ 2
                g.DrawImage(logo, New Rectangle(drawX, drawY, drawW, drawH))
            End If
        Catch
        End Try

        Using fSub As New Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
              sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Near}
            g.DrawString("Acceso" & Environment.NewLine & "Autorizado", fSub, Brushes.White, New RectangleF(8, cardY + cardH + 18, pnlLateral.Width - 16, 48), sf)
        End Using
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        Me.Close()
    End Sub

End Class
