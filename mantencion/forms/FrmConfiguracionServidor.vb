Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Microsoft.Data.SqlClient

Public Class FrmConfiguracionServidor
    Inherits Form

    Private panHeader As Panel
    Private lblTituloHeader As Label
    Private lblSubtituloHeader As Label

    Private pnlEstadoConexionActual As Panel
    Private picFarolConexion As PictureBox
    Private lblConexionActual As Label

    Private _srvInicial As String = String.Empty
    Private _bdInicial As String = String.Empty
    Private _usrInicial As String = String.Empty
    Private _passwordGuardada As String = String.Empty
    Private _passwordRestaurada As Boolean = False
    Private _timeoutInicial As Integer = 15
    Private ReadOnly _recursosADesechar As New List(Of IDisposable)()

    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property AutorizadoRecuperacionPreLogin As Boolean = False

    Private Function TienePermisoConfigurarServidor() As Boolean
        Return (Usuario.UsuarioAutenticado AndAlso Usuario.EsAdministrador) OrElse AutorizadoRecuperacionPreLogin
    End Function

    Private grpParametros As GroupBox
    Private lblServidor As Label
    Private txtServidor As TextBox
    Private lblCatalogo As Label
    Private txtCatalogo As TextBox
    Private lblUsuario As Label
    Private txtUsuario As TextBox
    Private lblPassword As Label
    Private txtPassword As TextBox
    Private chkMostrarPassword As CheckBox
    Private lblTimeout As Label
    Private numTimeout As NumericUpDown
    Private lblEntorno As Label
    Private WithEvents btnEntornoProd As Button
    Private WithEvents btnEntornoPruebas As Button

    Private lblPreview As Label
    Private txtPreview As TextBox

    Private lblEstado As Label
    Private panBotones As Panel
    Private WithEvents btnProbar As Button
    Private WithEvents btnRestaurar As Button
    Private WithEvents btnVerLogs As Button
    Private WithEvents btnGuardar As Button
    Private WithEvents btnCancelar As Button

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Function CrearFuente(ByVal familyName As String, ByVal emSize As Single, Optional ByVal style As FontStyle = FontStyle.Regular) As Font
        Dim f As New Font(familyName, emSize, style, GraphicsUnit.Point)
        _recursosADesechar.Add(f)
        Return f
    End Function

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If picFarolConexion IsNot Nothing Then
                picFarolConexion.Image = Nothing
            End If
            For Each r In _recursosADesechar
                Try
                    If r IsNot Nothing Then r.Dispose()
                Catch
                End Try
            Next
            _recursosADesechar.Clear()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Configuración de Servidor de Base de Datos"
        Me.Size = New Size(640, 565)
        Me.MinimumSize = New Size(640, 565)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.DoubleBuffered = True
        Me.BackColor = Utilitarios.ColorFondoForm
        Me.Font = CrearFuente("Segoe UI", 9.0F, FontStyle.Regular)

        ' 1. Header Banner
        panHeader = New Panel()
        panHeader.Dock = DockStyle.Top
        panHeader.Height = 65
        panHeader.BackColor = Utilitarios.ColorPrimario

        lblTituloHeader = New Label()
        lblTituloHeader.Text = "Servidor de Base de Datos - Cambiaso Hnos. S.A.C."
        lblTituloHeader.Font = CrearFuente("Segoe UI", 12.0F, FontStyle.Bold)
        lblTituloHeader.ForeColor = Color.White
        lblTituloHeader.Location = New Point(16, 10)
        lblTituloHeader.AutoSize = True

        lblSubtituloHeader = New Label()
        lblSubtituloHeader.Text = "Ajuste el servidor y credenciales SQL. La configuración se guarda cifrada (DPAPI) y respaldada."
        lblSubtituloHeader.Font = CrearFuente("Segoe UI", 8.5F, FontStyle.Regular)
        lblSubtituloHeader.ForeColor = Color.FromArgb(224, 244, 246)
        lblSubtituloHeader.Location = New Point(17, 36)
        lblSubtituloHeader.AutoSize = True

        panHeader.Controls.Add(lblTituloHeader)
        panHeader.Controls.Add(lblSubtituloHeader)

        ' 1b. Banda de estado actual con farol verde/rojo
        pnlEstadoConexionActual = New Panel()
        pnlEstadoConexionActual.Location = New Point(16, 74)
        pnlEstadoConexionActual.Size = New Size(592, 34)
        pnlEstadoConexionActual.BackColor = Color.White
        pnlEstadoConexionActual.BorderStyle = BorderStyle.FixedSingle

        picFarolConexion = New PictureBox()
        picFarolConexion.Location = New Point(12, 8)
        picFarolConexion.Size = New Size(16, 16)
        picFarolConexion.SizeMode = PictureBoxSizeMode.CenterImage
        picFarolConexion.BackColor = Color.Transparent
        picFarolConexion.Image = Utilitarios.ObtenerIconoFarolEstado(True, 14)

        lblConexionActual = New Label()
        lblConexionActual.Location = New Point(34, 6)
        lblConexionActual.Size = New Size(546, 20)
        lblConexionActual.Font = CrearFuente("Segoe UI", 9.0F, FontStyle.Bold)
        lblConexionActual.ForeColor = Utilitarios.ColorDeepNavy
        lblConexionActual.TextAlign = ContentAlignment.MiddleLeft
        lblConexionActual.AutoEllipsis = True
        lblConexionActual.Text = "Verificando conexión activa..."

        pnlEstadoConexionActual.Controls.Add(picFarolConexion)
        pnlEstadoConexionActual.Controls.Add(lblConexionActual)

        ' 2. GroupBox Parámetros
        grpParametros = New GroupBox()
        grpParametros.Text = " Parámetros de Conexión SQL Server "
        grpParametros.Font = CrearFuente("Segoe UI", 9.5F, FontStyle.Bold)
        grpParametros.ForeColor = Utilitarios.ColorPrimario
        grpParametros.Location = New Point(16, 114)
        grpParametros.Size = New Size(592, 280)
        grpParametros.BackColor = Color.White

        Dim fntLabelBold = CrearFuente("Segoe UI", 9.0F, FontStyle.Bold)
        Dim fntInput = CrearFuente("Segoe UI", 9.0F, FontStyle.Regular)

        ' Servidor
        lblServidor = New Label()
        lblServidor.Text = "Servidor / Host:"
        lblServidor.Location = New Point(20, 32)
        lblServidor.Size = New Size(140, 20)
        lblServidor.Font = fntLabelBold
        lblServidor.ForeColor = Utilitarios.ColorTextoPrincipal

        txtServidor = New TextBox()
        txtServidor.Name = "txtServidor"
        txtServidor.Location = New Point(165, 29)
        txtServidor.Size = New Size(400, 24)
        txtServidor.Font = fntInput
        txtServidor.PlaceholderText = "SERVIDOR_SQL"

        ' Catálogo / BD
        lblCatalogo = New Label()
        lblCatalogo.Text = "Base de Datos:"
        lblCatalogo.Location = New Point(20, 68)
        lblCatalogo.Size = New Size(140, 20)
        lblCatalogo.Font = fntLabelBold
        lblCatalogo.ForeColor = Utilitarios.ColorTextoPrincipal

        txtCatalogo = New TextBox()
        txtCatalogo.Location = New Point(165, 65)
        txtCatalogo.Size = New Size(400, 24)
        txtCatalogo.Font = fntInput

        ' Usuario
        lblUsuario = New Label()
        lblUsuario.Text = "Usuario SQL:"
        lblUsuario.Location = New Point(20, 104)
        lblUsuario.Size = New Size(140, 20)
        lblUsuario.Font = fntLabelBold
        lblUsuario.ForeColor = Utilitarios.ColorTextoPrincipal

        txtUsuario = New TextBox()
        txtUsuario.Location = New Point(165, 101)
        txtUsuario.Size = New Size(400, 24)
        txtUsuario.Font = fntInput

        ' Contraseña
        lblPassword = New Label()
        lblPassword.Text = "Contraseña SQL:"
        lblPassword.Location = New Point(20, 140)
        lblPassword.Size = New Size(140, 20)
        lblPassword.Font = fntLabelBold
        lblPassword.ForeColor = Utilitarios.ColorTextoPrincipal

        txtPassword = New TextBox()
        txtPassword.Location = New Point(165, 137)
        txtPassword.Size = New Size(250, 24)
        txtPassword.Font = fntInput
        txtPassword.PasswordChar = "*"c
        txtPassword.PlaceholderText = "(sin cambios — escribir solo para reemplazar)"

        chkMostrarPassword = New CheckBox()
        chkMostrarPassword.Text = "Mostrar"
        chkMostrarPassword.Location = New Point(425, 138)
        chkMostrarPassword.Size = New Size(80, 22)
        chkMostrarPassword.Font = CrearFuente("Segoe UI", 8.5F)
        chkMostrarPassword.ForeColor = Utilitarios.ColorTextoPrincipal

        ' Timeout
        lblTimeout = New Label()
        lblTimeout.Text = "Timeout (segundos):"
        lblTimeout.Location = New Point(20, 176)
        lblTimeout.Size = New Size(140, 20)
        lblTimeout.Font = fntLabelBold
        lblTimeout.ForeColor = Utilitarios.ColorTextoPrincipal

        numTimeout = New NumericUpDown()
        numTimeout.Location = New Point(165, 173)
        numTimeout.Size = New Size(76, 24)
        numTimeout.Minimum = 5
        numTimeout.Maximum = 120
        numTimeout.Value = 15
        numTimeout.Font = fntInput

        lblEntorno = New Label()
        lblEntorno.Text = "Entorno:"
        lblEntorno.Location = New Point(254, 176)
        lblEntorno.Size = New Size(58, 20)
        lblEntorno.Font = fntLabelBold
        lblEntorno.ForeColor = Utilitarios.ColorTextoPrincipal

        btnEntornoProd = New Button()
        btnEntornoProd.Name = "btnEntornoProd"
        btnEntornoProd.Text = "Producción"
        btnEntornoProd.Image = Global.mantencion.My.Resources.Resources.guardar_16x16
        btnEntornoProd.Location = New Point(316, 170)
        btnEntornoProd.Size = New Size(120, 28)
        btnEntornoProd.Font = CrearFuente("Segoe UI", 8.5F, FontStyle.Bold)
        btnEntornoProd.ImageAlign = ContentAlignment.MiddleLeft
        btnEntornoProd.TextAlign = ContentAlignment.MiddleCenter
        btnEntornoProd.TextImageRelation = TextImageRelation.ImageBeforeText
        Utilitarios.AplicarEstiloBoton(btnEntornoProd)

        btnEntornoPruebas = New Button()
        btnEntornoPruebas.Name = "btnEntornoPruebas"
        btnEntornoPruebas.Text = "Pruebas"
        Dim bmpOp As New Bitmap(Global.mantencion.My.Resources.Resources.operations, New Size(16, 16))
        _recursosADesechar.Add(bmpOp)
        btnEntornoPruebas.Image = bmpOp
        btnEntornoPruebas.Location = New Point(442, 170)
        btnEntornoPruebas.Size = New Size(123, 28)
        btnEntornoPruebas.Font = CrearFuente("Segoe UI", 8.5F, FontStyle.Bold)
        btnEntornoPruebas.ImageAlign = ContentAlignment.MiddleLeft
        btnEntornoPruebas.TextAlign = ContentAlignment.MiddleCenter
        btnEntornoPruebas.TextImageRelation = TextImageRelation.ImageBeforeText
        Utilitarios.AplicarEstiloBoton(btnEntornoPruebas)

        ' Preview de cadena
        lblPreview = New Label()
        lblPreview.Text = "Cadena Resultante (contraseña protegida):"
        lblPreview.Location = New Point(20, 210)
        lblPreview.Size = New Size(280, 20)
        lblPreview.Font = CrearFuente("Segoe UI", 8.5F, FontStyle.Regular)
        lblPreview.ForeColor = Utilitarios.ColorTextoAtenuado

        txtPreview = New TextBox()
        txtPreview.Location = New Point(20, 232)
        txtPreview.Size = New Size(545, 36)
        txtPreview.Multiline = True
        txtPreview.ReadOnly = True
        txtPreview.Font = CrearFuente("Consolas", 8.0F)
        txtPreview.BackColor = Utilitarios.ColorFondoSoloLectura
        txtPreview.ForeColor = Utilitarios.ColorTextoPrincipal

        grpParametros.Controls.AddRange(New Control() {
            lblServidor, txtServidor,
            lblCatalogo, txtCatalogo,
            lblUsuario, txtUsuario,
            lblPassword, txtPassword, chkMostrarPassword,
            lblTimeout, numTimeout,
            lblEntorno, btnEntornoProd, btnEntornoPruebas,
            lblPreview, txtPreview
        })

        ' 3. Estado de conexión
        lblEstado = New Label()
        lblEstado.Name = "lblEstado"
        lblEstado.Location = New Point(16, 402)
        lblEstado.Size = New Size(592, 48)
        lblEstado.Padding = New Padding(6, 4, 6, 4)
        lblEstado.Font = CrearFuente("Segoe UI", 8.75F, FontStyle.Bold)
        lblEstado.TextAlign = ContentAlignment.MiddleLeft
        lblEstado.AutoEllipsis = True
        lblEstado.BackColor = Color.White
        lblEstado.BorderStyle = BorderStyle.FixedSingle
        lblEstado.Text = "Ingrese los datos del servidor y presione 'Probar Conexión' o 'Guardar'."
        lblEstado.ForeColor = Utilitarios.ColorTextoPrincipal

        ' 4. Panel de botones
        panBotones = New Panel()
        panBotones.Dock = DockStyle.Bottom
        panBotones.Height = 65
        panBotones.BackColor = Color.FromArgb(242, 246, 246)

        Dim fntBtnBold = CrearFuente("Segoe UI", 8.75F, FontStyle.Bold)
        Dim fntBtn = CrearFuente("Segoe UI", 8.75F)

        btnProbar = New Button()
        btnProbar.Text = "Probar Conexión"
        btnProbar.Image = Global.mantencion.My.Resources.Resources._16__Find_
        btnProbar.Location = New Point(12, 14)
        btnProbar.Size = New Size(138, 36)
        btnProbar.Font = fntBtnBold

        btnRestaurar = New Button()
        btnRestaurar.Text = "Original"
        btnRestaurar.Image = Global.mantencion.My.Resources.Resources._16__Clear_
        btnRestaurar.Location = New Point(156, 14)
        btnRestaurar.Size = New Size(94, 36)
        btnRestaurar.Font = fntBtn

        btnVerLogs = New Button()
        btnVerLogs.Text = "Ver Logs"
        btnVerLogs.Image = Global.mantencion.My.Resources.Resources.notas
        btnVerLogs.Location = New Point(256, 14)
        btnVerLogs.Size = New Size(96, 36)
        btnVerLogs.Font = fntBtn

        btnGuardar = New Button()
        btnGuardar.Text = "Guardar y Aplicar"
        btnGuardar.Image = Global.mantencion.My.Resources.Resources.guardar_16x16
        btnGuardar.Location = New Point(360, 14)
        btnGuardar.Size = New Size(150, 36)
        btnGuardar.Font = fntBtnBold

        btnCancelar = New Button()
        btnCancelar.Text = "Cancelar"
        btnCancelar.Image = Global.mantencion.My.Resources.Resources._16__Exit_
        btnCancelar.Location = New Point(516, 14)
        btnCancelar.Size = New Size(96, 36)
        btnCancelar.Font = fntBtn

        For Each bBtn As Button In New Button() {btnProbar, btnRestaurar, btnVerLogs, btnGuardar, btnCancelar}
            bBtn.ImageAlign = ContentAlignment.MiddleLeft
            bBtn.TextAlign = ContentAlignment.MiddleCenter
            bBtn.TextImageRelation = TextImageRelation.ImageBeforeText
            Utilitarios.AplicarEstiloBoton(bBtn)
        Next

        panBotones.Controls.AddRange(New Control() {btnProbar, btnRestaurar, btnVerLogs, btnGuardar, btnCancelar})

        Me.Controls.AddRange(New Control() {panHeader, pnlEstadoConexionActual, grpParametros, lblEstado, panBotones})
        Me.CancelButton = btnCancelar

        ' Eventos de actualización en tiempo real
        AddHandler txtServidor.TextChanged, AddressOf ActualizarPreview
        AddHandler txtCatalogo.TextChanged, AddressOf ActualizarPreview
        AddHandler txtUsuario.TextChanged, AddressOf ActualizarPreview
        AddHandler txtPassword.TextChanged, Sub(s, ev)
                                                _passwordRestaurada = False
                                                ActualizarPreview(s, ev)
                                            End Sub
        AddHandler numTimeout.ValueChanged, AddressOf ActualizarPreview
        AddHandler chkMostrarPassword.CheckedChanged, Sub() txtPassword.PasswordChar = If(chkMostrarPassword.Checked, ControlChars.NullChar, "*"c)
        AddHandler Me.Load, AddressOf FrmConfiguracionServidor_Load
    End Sub

    Private Sub FrmConfiguracionServidor_Load(ByVal sender As Object, ByVal e As EventArgs)
        If Not TienePermisoConfigurarServidor() Then
            MessageBox.Show(Me, "Solo los usuarios con perfil Administrador pueden acceder a la configuración del servidor.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
            Exit Sub
        End If

        Try
            Dim builder As SqlConnectionStringBuilder = Conexion.ObtenerParametrosActuales()
            txtServidor.Text = builder.DataSource
            txtCatalogo.Text = builder.InitialCatalog
            txtUsuario.Text = builder.UserID
            _passwordGuardada = If(builder.Password, String.Empty)
            txtPassword.Text = String.Empty
            If builder.ConnectTimeout >= numTimeout.Minimum AndAlso builder.ConnectTimeout <= numTimeout.Maximum Then
                numTimeout.Value = builder.ConnectTimeout
            Else
                numTimeout.Value = 15
            End If
        Catch
            Try
                Dim defBuilder As New SqlConnectionStringBuilder(Conexion.CadenaPredeterminadaOriginal)
                txtServidor.Text = defBuilder.DataSource
                txtCatalogo.Text = defBuilder.InitialCatalog
                txtUsuario.Text = defBuilder.UserID
                _passwordGuardada = If(defBuilder.Password, String.Empty)
                txtPassword.Text = String.Empty
                numTimeout.Value = If(defBuilder.ConnectTimeout >= numTimeout.Minimum AndAlso defBuilder.ConnectTimeout <= numTimeout.Maximum, defBuilder.ConnectTimeout, 15)
            Catch
                txtServidor.Text = String.Empty
                txtCatalogo.Text = String.Empty
                txtUsuario.Text = String.Empty
                _passwordGuardada = String.Empty
                txtPassword.Text = String.Empty
                numTimeout.Value = 15
            End Try
        End Try

        _srvInicial = txtServidor.Text.Trim()
        _bdInicial = txtCatalogo.Text.Trim()
        _usrInicial = txtUsuario.Text.Trim()
        _timeoutInicial = CInt(numTimeout.Value)

        ActualizarPreview(Nothing, EventArgs.Empty)
        Dim estCache = Conexion.ObtenerEstadoConexionActual(False)
        ActualizarBandaEstadoConexion(estCache.Servidor, estCache.BaseDatos, estCache.Conectado)

        System.Threading.ThreadPool.QueueUserWorkItem(Sub()
                                                         Try
                                                             Dim est = Conexion.ObtenerEstadoConexionActual(True)
                                                             If Me.IsDisposed OrElse Not Me.IsHandleCreated Then Exit Sub
                                                             Me.BeginInvoke(New Action(Sub()
                                                                                           If Me.IsDisposed Then Exit Sub
                                                                                           ActualizarBandaEstadoConexion(est.Servidor, est.BaseDatos, est.Conectado)
                                                                                       End Sub))
                                                         Catch
                                                         End Try
                                                     End Sub)
    End Sub

    Private Sub ActualizarBandaEstadoConexion(ByVal servidor As String, ByVal baseDatos As String, ByVal conectado As Boolean)
        If picFarolConexion Is Nothing OrElse lblConexionActual Is Nothing Then Exit Sub
        picFarolConexion.Image = Utilitarios.ObtenerIconoFarolEstado(conectado, 14)
        lblConexionActual.Text = Conexion.FormatearEstadoConexion(servidor, baseDatos, conectado)
        lblConexionActual.ForeColor = If(conectado, Utilitarios.ColorDeepNavy, Utilitarios.ColorTextoDestacado)
    End Sub

    Private Function ObtenerPasswordEfectiva() As String
        If Not String.IsNullOrEmpty(txtPassword.Text) Then
            Return txtPassword.Text
        End If
        Return _passwordGuardada
    End Function

    Private Function ConstruirCadena() As String
        Dim sb As New SqlConnectionStringBuilder()
        sb.DataSource = txtServidor.Text.Trim()
        sb.InitialCatalog = txtCatalogo.Text.Trim()
        sb.UserID = txtUsuario.Text.Trim()
        sb.Password = ObtenerPasswordEfectiva()
        sb.ConnectTimeout = CInt(numTimeout.Value)
        sb.Pooling = True
        sb.Encrypt = SqlConnectionEncryptOption.Optional
        sb.TrustServerCertificate = True
        sb.ApplicationName = "Sistema de Gestion Mantencion"
        Return sb.ConnectionString
    End Function

    Private Function ConstruirCadenaParaPreview() As String
        Dim sb As New SqlConnectionStringBuilder()
        sb.DataSource = txtServidor.Text.Trim()
        sb.InitialCatalog = txtCatalogo.Text.Trim()
        sb.UserID = txtUsuario.Text.Trim()
        Dim pwdEfectiva As String = ObtenerPasswordEfectiva()
        If Not String.IsNullOrEmpty(pwdEfectiva) Then
            sb.Password = "********"
        End If
        sb.ConnectTimeout = CInt(numTimeout.Value)
        sb.Pooling = True
        sb.Encrypt = SqlConnectionEncryptOption.Optional
        sb.TrustServerCertificate = True
        sb.ApplicationName = "Sistema de Gestion Mantencion"
        Return sb.ConnectionString
    End Function

    Private Sub ActualizarPreview(ByVal sender As Object, ByVal e As EventArgs)
        Try
            txtPreview.Text = ConstruirCadenaParaPreview()
        Catch ex As Exception
            txtPreview.Text = "Error en parámetros: " & ex.Message
        End Try
    End Sub

    Private Async Sub btnProbar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnProbar.Click
        lblEstado.Text = " Probando conexión con el servidor SQL..."
        lblEstado.BackColor = Color.FromArgb(254, 243, 199)
        lblEstado.ForeColor = Color.FromArgb(146, 64, 14)
        btnProbar.Enabled = False
        btnGuardar.Enabled = False
        btnRestaurar.Enabled = False
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim srv As String = txtServidor.Text.Trim()
            Dim bd As String = txtCatalogo.Text.Trim()
            Dim cadena As String = ConstruirCadena()
            Dim resultado = Await Task.Run(Function() Conexion.ProbarConexion(cadena))
            If Me.IsDisposed Then Return

            If resultado.Exito Then
                lblEstado.Text = " [OK] " & resultado.Mensaje
                lblEstado.BackColor = Color.FromArgb(220, 252, 231)
                lblEstado.ForeColor = Color.FromArgb(22, 101, 52)
                ActualizarBandaEstadoConexion(srv, bd, True)
            Else
                lblEstado.Text = " [ERROR] " & resultado.Mensaje
                lblEstado.BackColor = Color.FromArgb(254, 226, 226)
                lblEstado.ForeColor = Color.FromArgb(153, 27, 27)
                ActualizarBandaEstadoConexion(srv, bd, False)
            End If
        Catch ex As Exception
            If Not Me.IsDisposed Then
                lblEstado.Text = " [ERROR] Parámetros de conexión inválidos: " & ex.Message
                lblEstado.BackColor = Color.FromArgb(254, 226, 226)
                lblEstado.ForeColor = Color.FromArgb(153, 27, 27)
                ActualizarBandaEstadoConexion(txtServidor.Text.Trim(), txtCatalogo.Text.Trim(), False)
            End If
        Finally
            If Not Me.IsDisposed Then
                btnProbar.Enabled = True
                btnGuardar.Enabled = True
                btnRestaurar.Enabled = True
                Me.Cursor = Cursors.Default
            End If
        End Try
    End Sub

    Private Sub CargarPresetDesdeCadena(ByVal cadena As String, ByVal mensajeEstado As String)
        Dim b As New SqlConnectionStringBuilder(cadena)
        txtServidor.Text = b.DataSource
        txtCatalogo.Text = b.InitialCatalog
        txtUsuario.Text = b.UserID
        _passwordGuardada = If(b.Password, String.Empty)
        txtPassword.Text = String.Empty
        _passwordRestaurada = True
        numTimeout.Value = If(b.ConnectTimeout >= numTimeout.Minimum AndAlso b.ConnectTimeout <= numTimeout.Maximum, b.ConnectTimeout, 15)
        ActualizarPreview(Nothing, EventArgs.Empty)
        lblEstado.Text = mensajeEstado
        lblEstado.BackColor = Color.FromArgb(224, 244, 246)
        lblEstado.ForeColor = Utilitarios.ColorPrimario
    End Sub

    Private Sub btnEntornoProd_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnEntornoProd.Click
        CargarPresetDesdeCadena(Conexion.ObtenerCadenaPorEntorno(False, True),
                                " Entorno Producción cargado. Presione 'Probar Conexión' o 'Guardar y Aplicar'.")
    End Sub

    Private Sub btnEntornoPruebas_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnEntornoPruebas.Click
        CargarPresetDesdeCadena(Conexion.ObtenerCadenaPorEntorno(True, True),
                                " Entorno Pruebas / Debug cargado. Presione 'Probar Conexión' o 'Guardar y Aplicar'.")
    End Sub

    Private Sub btnRestaurar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnRestaurar.Click
        Dim resp = MessageBox.Show(Me, "¿Desea restablecer los valores de conexión predeterminados?",
                                   "Restaurar Conexión Original", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If resp = DialogResult.Yes Then
            CargarPresetDesdeCadena(Conexion.CadenaPredeterminadaOriginal,
                                    " Se cargaron los valores predeterminados. Presione 'Guardar y Aplicar' para confirmar.")
        End If
    End Sub

    Private Sub btnGuardar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnGuardar.Click
        If Not TienePermisoConfigurarServidor() Then
            MessageBox.Show(Me, "Solo los usuarios con perfil Administrador pueden modificar la configuración del servidor.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txtServidor.Text) Then
            MessageBox.Show(Me, "Debe especificar el Servidor / Host de SQL Server.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtServidor.Focus()
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txtCatalogo.Text) Then
            MessageBox.Show(Me, "Debe especificar la Base de Datos / Catálogo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCatalogo.Focus()
            Exit Sub
        End If

        Dim srvNuevo As String = txtServidor.Text.Trim()
        Dim bdNuevo As String = txtCatalogo.Text.Trim()
        Dim usrNuevo As String = txtUsuario.Text.Trim()
        Dim cambioPwd As Boolean = _passwordRestaurada OrElse Not String.IsNullOrEmpty(txtPassword.Text)
        Dim timeoutNuevo As Integer = CInt(numTimeout.Value)

        Dim huboCambios As Boolean =
            Not String.Equals(_srvInicial, srvNuevo, StringComparison.OrdinalIgnoreCase) OrElse
            Not String.Equals(_bdInicial, bdNuevo, StringComparison.OrdinalIgnoreCase) OrElse
            Not String.Equals(_usrInicial, usrNuevo, StringComparison.OrdinalIgnoreCase) OrElse
            cambioPwd OrElse
            (_timeoutInicial <> timeoutNuevo)

        Dim requiereReinicio As Boolean = huboCambios AndAlso Usuario.UsuarioAutenticado
        Dim mensajeConfirm As String
        If requiereReinicio Then
            mensajeConfirm = "Se actualizará la configuración de conexión del sistema." & vbCrLf & vbCrLf &
                             "Se guardará de forma protegida (DPAPI) y la aplicación se reiniciará para iniciar con los nuevos datos de conexión." & vbCrLf & vbCrLf &
                             "¿Desea guardar, aplicar y reiniciar ahora?"
        ElseIf huboCambios Then
            mensajeConfirm = "Se actualizará y aplicará la configuración de conexión para el inicio de sesión." & vbCrLf & vbCrLf &
                             "¿Desea guardar de forma protegida (DPAPI)?"
        Else
            mensajeConfirm = "No se detectaron cambios en los parámetros actuales." & vbCrLf & vbCrLf &
                             "¿Desea confirmar y cerrar esta ventana?"
        End If

        Dim confirm = MessageBox.Show(Me, mensajeConfirm, "Confirmar Guardado", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm <> DialogResult.Yes Then Exit Sub

        Dim nuevaCadena As String = ConstruirCadena()
        Dim resultado = Conexion.GuardarNuevaConexion(nuevaCadena)

        If resultado.Exito Then
            If requiereReinicio Then
                MessageBox.Show(Me, "La configuración de conexión ha sido actualizada exitosamente." & vbCrLf & vbCrLf &
                                "Servidor: " & srvNuevo & vbCrLf &
                                "Base de Datos: " & bdNuevo & vbCrLf &
                                "Usuario: " & usrNuevo & vbCrLf & vbCrLf &
                                "La aplicación se reiniciará ahora para aplicar los nuevos cambios.",
                                "Configuración Guardada — Reiniciando", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
                Utilitarios.ReiniciarAplicacion()
            Else
                If huboCambios Then
                    MessageBox.Show(Me, "La configuración de conexión ha sido guardada y aplicada." & vbCrLf & vbCrLf &
                                    "Servidor: " & srvNuevo & vbCrLf &
                                    "Base de Datos: " & bdNuevo,
                                    "Configuración Aplicada", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                Me.DialogResult = DialogResult.OK
                Me.Close()
            End If
        Else
            MessageBox.Show(Me, resultado.Mensaje, "Error al Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnVerLogs_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnVerLogs.Click
        RegistroErrores.AbrirCarpetaLogs()
    End Sub

    Private Sub btnCancelar_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
