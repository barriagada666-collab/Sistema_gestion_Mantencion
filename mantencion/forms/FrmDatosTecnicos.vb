Public Class FrmDatosTecnicos

    Private Shared Function TienePermisoDatosTecnicos() As Boolean
        Return Usuario.TienePermisoModulo(Usuario.PermisoItems)
    End Function

    Private Sub FrmDatosTecnicos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not TienePermisoDatosTecnicos() Then
            MessageBox.Show(Me, "No posee permisos para administrar datos técnicos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutDatosTecnicos()
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmDatosTecnicos_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutDatosTecnicos()
    End Sub

    Private Sub FrmDatosTecnicos_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutDatosTecnicos()
        End If
    End Sub

    Private Sub AjustarLayoutDatosTecnicos()
        UiLayoutHelper.AjustarTituloSobrePanel(Label4, Panel3, 2)
        Panel1.Height = Math.Max(Panel1.Height, Math.Max(txtDescDatoTecnico.Bottom, Panel3.Bottom) + 14)

        UiLayoutHelper.ConfigurarBotonAccion(btnNuevoDato, "Nuevo", My.Resources.Resources.nuevo_documento_24x24, UiLayoutHelper.AltoBotonEstandar, ToolTip1, "Generar nuevo ID de dato técnico")
        UiLayoutHelper.ConfigurarBotonAccion(btnBuscarDatos, "Buscar", My.Resources.Resources.icono_buscar1, UiLayoutHelper.AltoBotonEstandar, ToolTip5, "Buscar dato técnico existente")
        UiLayoutHelper.DistribuirFilaBotones(Panel1, New Button() {btnNuevoDato, btnBuscarDatos}, Panel3.Right + 14, Panel3.Top + Math.Max(0, (Panel3.Height - UiLayoutHelper.AltoBotonEstandar) \ 2), 8, UiLayoutHelper.AltoBotonEstandar, 14, 12, True)
        UiLayoutHelper.AjustarTituloSobrePanel(Label3, Panel1, 2)

        Panel2.Left = Panel1.Left
        Panel2.Top = Panel1.Bottom + 26
        UiLayoutHelper.ConfigurarBotonAccion(btnGuardar, "Guardar", My.Resources.Resources.guardar, UiLayoutHelper.AltoBotonEstandar, ToolTip2, "Guardar dato técnico")
        UiLayoutHelper.ConfigurarBotonAccion(btnLimpiar, "Limpiar", My.Resources.Resources.clear, UiLayoutHelper.AltoBotonEstandar, ToolTip3, "Limpiar campos")
        UiLayoutHelper.ConfigurarBotonAccion(btnSalir, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, ToolTip4, "Cerrar ventana de datos técnicos")
        UiLayoutHelper.DistribuirFilaBotones(Panel2, New Button() {btnGuardar, btnLimpiar, btnSalir}, 10, 12, 8, UiLayoutHelper.AltoBotonEstandar, 12, 12, True)
        UiLayoutHelper.AjustarTituloSobrePanel(Label5, Panel2, 2)
    End Sub

    Private Sub btnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalir.Click
        Me.Close()
    End Sub

    Private Sub btnNuevoDato_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNuevoDato.Click
        Try
            Dim datos_tecnicos As New DatosTecnicos
            txtIdDatoTecnico.Text = datos_tecnicos.NUEVO_ID_DATO_TECNICO().ToString()
            txtDescDatoTecnico.ResetText()
            opcDatoActivado.Checked = True
            txtDescDatoTecnico.Focus()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos (Nuevo)", True, Me)
        End Try
    End Sub

    Private Sub btnLimpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiar.Click
        Try
            txtIdDatoTecnico.ResetText()
            txtDescDatoTecnico.ResetText()
            opcDatoActivado.Checked = True
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos (Limpiar)", True, Me)
        End Try
    End Sub

    Private Sub btnGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGuardar.Click
        If Not TienePermisoDatosTecnicos() Then
            MessageBox.Show(Me, "No posee permisos para guardar datos técnicos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim idVal As Integer = 0
        If Not Integer.TryParse(txtIdDatoTecnico.Text.Trim(), idVal) OrElse idVal <= 0 Then
            MessageBox.Show(Me, "Presione 'Nuevo' o busque un dato técnico válido antes de guardar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtDescDatoTecnico.Text) Then
            MessageBox.Show(Me, "Debe ingresar la descripción del dato técnico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtDescDatoTecnico.Focus()
            Exit Sub
        End If

        Try
            Dim datos_tecnicos As New DatosTecnicos
            Dim respuesta As Integer = datos_tecnicos.BuscarIdDatoTecnico(idVal.ToString())
            Dim estado_dato_tecnico As Boolean = opcDatoActivado.Checked
            Dim cod_resp As Integer = 0
            Dim resp As String = ""

            If respuesta = 0 Then
                datos_tecnicos.IngDatoTecnico(idVal.ToString(), txtDescDatoTecnico.Text.Trim(), estado_dato_tecnico, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)
            Else
                datos_tecnicos.UpdDatoTecnico(idVal.ToString(), txtDescDatoTecnico.Text.Trim(), estado_dato_tecnico, Usuario.ObtenerSesionActualSegura(), cod_resp, resp)
            End If

            If cod_resp = 1 Then
                MessageBox.Show(Me, resp, "Datos Técnicos", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtIdDatoTecnico.ResetText()
                txtDescDatoTecnico.ResetText()
                opcDatoActivado.Checked = True
            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos (Guardar)", True, Me)
        End Try
    End Sub

    Private Sub btnBuscarDatos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarDatos.Click
        FrmBuscarDatosTecnicos.nombre_form = Me.Name
        FrmBuscarDatosTecnicos.ShowDialog(Me)
    End Sub
End Class
