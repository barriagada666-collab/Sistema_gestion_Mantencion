Public Class FrmAdminNodos
    Public nivel_nodo_padre As Integer = 0
    Public id_nodo_padre As String = ""
    Public id_nodo_select As String = ""
    Public nodo_anterior As String = ""
    Public nodo_anterior2 As String = ""
    Public ds_arbol As DataSet
    Public form_limpio As Boolean = False
    Private _grpImpacto As GroupBox
    Private _lblImpactoTexto As Label
    Private _btnEliminarNodo As Button
    Private _btnCambiarEstadoNodo As Button

    Public Sub New()
        InitializeComponent()
        InicializarPanelImpacto()
    End Sub

    Private Sub InicializarPanelImpacto()
        _grpImpacto = New GroupBox() With {
            .Name = "grpImpactoNodo",
            .Text = "Impacto, Trazabilidad y Ciclo de Vida del Nodo",
            .Location = New Point(257, 382),
            .Size = New Size(618, 260),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = Color.FromArgb(229, 235, 235)
        }
        _lblImpactoTexto = New Label() With {
            .Name = "lblImpactoNodoResumen",
            .Location = New Point(12, 24),
            .Size = New Size(594, 175),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
            .Text = "Seleccione un equipo o componente del árbol para visualizar sus dependencias e impacto operacional (subnodos, OT, pautas preventivas, datos técnicos y componentes).",
            .ForeColor = Utilitarios.ColorDeepNavy
        }
        _btnCambiarEstadoNodo = New Button() With {
            .Name = "btnCambiarEstadoNodo",
            .Text = "Activar / Desactivar",
            .Size = New Size(176, 30),
            .Location = New Point(12, 214),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left,
            .Image = My.Resources.Resources.icono_escritura_2,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        _btnEliminarNodo = New Button() With {
            .Name = "btnEliminarNodo",
            .Text = "Eliminar Nodo",
            .Size = New Size(148, 30),
            .Location = New Point(198, 214),
            .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left,
            .Image = My.Resources.Resources._16__Delete_,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        AddHandler _btnCambiarEstadoNodo.Click, AddressOf btnCambiarEstadoNodo_Click
        AddHandler _btnEliminarNodo.Click, AddressOf btnEliminarNodo_Click
        _grpImpacto.Controls.AddRange(New Control() {_lblImpactoTexto, _btnCambiarEstadoNodo, _btnEliminarNodo})
        Me.Controls.Add(_grpImpacto)
    End Sub

    Private Sub AjustarLayoutNodos()
        If txtBuscarNodoNd IsNot Nothing AndAlso arbol4 IsNot Nothing Then
            txtBuscarNodoNd.Width = arbol4.Width
            UiLayoutHelper.SepararVertical(txtBuscarNodoNd, arbol4, 6, True)
        End If

        Dim xDer As Integer = If(arbol4 IsNot Nothing, arbol4.Right + 14, 260)
        Dim wDer As Integer = Math.Max(660, Me.ClientSize.Width - xDer - 12)

        GrpNodoPadre.Left = xDer
        GrpNodoPadre.Width = wDer
        UiLayoutHelper.ConfigurarBotonAccion(btnDatosTecnicos, "Ver Datos Técnicos", My.Resources.Resources._16__Find_, UiLayoutHelper.AltoBotonEstandar)
        UiLayoutHelper.ConfigurarBotonAccion(btnNuevoNodo, "Nuevo Nodo", My.Resources.Resources.add, UiLayoutHelper.AltoBotonEstandar)
        btnNuevoNodo.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        btnNuevoNodo.Left = Math.Max(chkModPadre.Right + 12, GrpNodoPadre.ClientSize.Width - btnNuevoNodo.Width - 10)
        btnNuevoNodo.Top = Math.Max(btnDatosTecnicos.Top, GrpNodoPadre.ClientSize.Height - btnNuevoNodo.Height - 10)
        btnDatosTecnicos.Top = btnNuevoNodo.Top
        chkModPadre.Left = Math.Max(btnDatosTecnicos.Right + 12, btnNuevoNodo.Left - chkModPadre.Width - 14)

        GrpInfoNuevoNodo.Left = xDer
        GrpInfoNuevoNodo.Width = wDer
        UiLayoutHelper.SepararVertical(GrpNodoPadre, GrpInfoNuevoNodo, 10, False)

        UiLayoutHelper.ConfigurarBotonAccion(btnGuardar, "Guardar", My.Resources.Resources.guardar, UiLayoutHelper.AltoBotonEstandar, ToolTip1, "Guardar cambios del nodo")
        UiLayoutHelper.ConfigurarBotonAccion(btnLimpiarNodo, "Limpiar", My.Resources.Resources.clear, UiLayoutHelper.AltoBotonEstandar, ToolTip2, "Limpiar campos de nodos")
        UiLayoutHelper.ConfigurarBotonAccion(btnSalirNodos, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, ToolTip3, "Cerrar Administración de Nodos")
        GrpOperNodos.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        UiLayoutHelper.DistribuirFilaBotones(GrpOperNodos, New Button() {btnGuardar, btnLimpiarNodo, btnSalirNodos}, 10, 22, 8, UiLayoutHelper.AltoBotonEstandar, 12, 10, True)

        Dim topInferior As Integer = GrpInfoNuevoNodo.Bottom + 10
        GrpOperNodos.Top = topInferior
        GrpOperNodos.Left = xDer + wDer - GrpOperNodos.Width

        If _grpImpacto IsNot Nothing Then
            _grpImpacto.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            _grpImpacto.Location = New Point(xDer, topInferior)
            _grpImpacto.Width = Math.Max(340, GrpOperNodos.Left - xDer - 12)
            _grpImpacto.Height = Math.Max(140, arbol4.Bottom - topInferior)

            UiLayoutHelper.ConfigurarBotonAccion(_btnCambiarEstadoNodo, "Activar / Desactivar", My.Resources.Resources.icono_escritura_2, UiLayoutHelper.AltoBotonEstandar)
            UiLayoutHelper.ConfigurarBotonAccion(_btnEliminarNodo, "Eliminar Nodo", My.Resources.Resources._16__Delete_, UiLayoutHelper.AltoBotonEstandar)
            Dim yBtns As Integer = Math.Max(100, _grpImpacto.ClientSize.Height - UiLayoutHelper.AltoBotonEstandar - 12)
            _lblImpactoTexto.Size = New Size(Math.Max(200, _grpImpacto.ClientSize.Width - 24), Math.Max(60, yBtns - 32))
            UiLayoutHelper.DistribuirFilaBotones(_grpImpacto, New Button() {_btnCambiarEstadoNodo, _btnEliminarNodo}, 12, yBtns, 8, UiLayoutHelper.AltoBotonEstandar, 12, 10, False)
        End If
    End Sub

    Private Sub ActualizarResumenImpactoActual()
        If _lblImpactoTexto Is Nothing Then Exit Sub
        Dim idInt As Integer = 0
        If Not Integer.TryParse(If(id_nodo_select, String.Empty).Trim(), idInt) OrElse idInt <= 0 Then
            _lblImpactoTexto.Text = "Seleccione un equipo o componente del árbol para visualizar sus dependencias."
            Exit Sub
        End If
        If idInt = 1 Then
            _lblImpactoTexto.Text = "Nodo raíz institucional: Cambiaso Hnos. S.A.C." & Environment.NewLine &
                                    "Protegido contra modificación o eliminación. Seleccione una planta, sección o máquina."
            If _btnEliminarNodo IsNot Nothing Then _btnEliminarNodo.Enabled = False
            If _btnCambiarEstadoNodo IsNot Nothing Then _btnCambiarEstadoNodo.Enabled = False
            Exit Sub
        End If
        Dim nd As New Nodo()
        Dim imp = nd.ObtenerResumenImpactoNodo(idInt)
        _lblImpactoTexto.Text = String.Format(
            "Resumen de dependencias del nodo {0} ({1}):{2}" &
            "• Subnodos hijos directos: {3:N0}{2}" &
            "• Órdenes de Trabajo (activas + históricas): {4:N0}{2}" &
            "• Pautas de Mantención Preventiva: {5:N0}{2}" &
            "• Datos Técnicos: {6:N0} | Tareas Nodo: {7:N0} | Componentes: {8:N0} | Pedidos: {9:N0}",
            idInt, txtDescNodoSel.Text.Trim(), Environment.NewLine,
            imp.Subnodos, imp.Ots, imp.Preventivas, imp.DatosTecnicos, imp.Tareas, imp.Componentes, imp.Pedidos)
        If _btnEliminarNodo IsNot Nothing Then _btnEliminarNodo.Enabled = (imp.TotalDependencias = 0)
        If _btnCambiarEstadoNodo IsNot Nothing Then _btnCambiarEstadoNodo.Enabled = True
    End Sub

    Private Shared Function FilaABooleanSeguro(ByVal val As Object) As Boolean
        If val Is Nothing OrElse IsDBNull(val) Then Return False
        Dim b As Boolean = False
        If Boolean.TryParse(val.ToString().Trim(), b) Then Return b
        Return val.ToString().Trim() = "1"
    End Function

    Private Sub PoblarDetalleNodoDesdeFila(ByVal fila As DataRow)
        If fila Is Nothing Then Exit Sub
        txtCodRmes.Text = If(IsDBNull(fila.Item("cod_rmes")), String.Empty, fila.Item("cod_rmes").ToString())
        If FilaABooleanSeguro(fila.Item("estado_nodo")) Then
            opcActivado.Checked = True
        Else
            opcDesactivado.Checked = True
        End If
        Utilitarios.AsignarFechaSegura(fecha_instalacion2, fila.Item("fecha_instalacion"), DateTime.Today)
        txtPrioridad2.Text = If(IsDBNull(fila.Item("prioridad")), "0", fila.Item("prioridad").ToString())
        txtCodSap2.Text = If(IsDBNull(fila.Item("codigo_sap")), String.Empty, fila.Item("codigo_sap").ToString())
        cmbGrupoNodo2.Text = If(IsDBNull(fila.Item("grupo")), String.Empty, fila.Item("grupo").ToString())

        If FilaABooleanSeguro(fila.Item("aplica_mantencion")) Then
            opcAplicaMantSi2.Checked = True
        Else
            opcAplicaMantNo2.Checked = True
        End If
    End Sub

    Private Shared Function TienePermisoNodos() As Boolean
        Return Usuario.TienePermisoModulo(Usuario.PermisoNodos)
    End Function

    Private Sub RecargarArbolYDatos(Optional ByVal idSeleccionar As String = "")
        Dim nd As New Nodo
        Dim nodoRaiz As New TreeNode
        If ds_arbol IsNot Nothing Then
            ds_arbol.Dispose()
            ds_arbol = Nothing
        End If
        ds_arbol = nd.CRG_NODOS_DST()
        If ds_arbol IsNot Nothing AndAlso ds_arbol.Tables.Count > 0 AndAlso ds_arbol.Tables(0).Columns.Contains("idnodo") Then
            ds_arbol.Tables(0).PrimaryKey = New DataColumn() {ds_arbol.Tables(0).Columns("idnodo")}
        End If
        arbol4.BeginUpdate()
        Try
            arbol4.Nodes.Clear()
            nodoRaiz.Name = "1"
            nodoRaiz.Text = "Cambiaso Hnos. S.A.C."
            nd.CRG_NODO_HIJO_TODOS(nodoRaiz)
            arbol4.Nodes.Add(nodoRaiz)
            If Not String.IsNullOrWhiteSpace(idSeleccionar) Then
                Nodo.SeleccionarNodoPorId(arbol4, idSeleccionar, id_nodo_select)
            End If
        Finally
            arbol4.EndUpdate()
        End Try
    End Sub

    Private Shared Function EsNodoDescendienteOIgual(ByVal nodoOrigen As TreeNode, ByVal idPosibleDestino As String) As Boolean
        If nodoOrigen Is Nothing Then Return False
        If String.Equals(nodoOrigen.Name, idPosibleDestino, StringComparison.OrdinalIgnoreCase) Then Return True
        For Each hijo As TreeNode In nodoOrigen.Nodes
            If EsNodoDescendienteOIgual(hijo, idPosibleDestino) Then Return True
        Next
        Return False
    End Function

    Private Sub FrmAdminNodos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not TienePermisoNodos() Then
            MessageBox.Show(Me, "No posee permisos para administrar nodos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            GrpInfoNuevoNodo.Enabled = False
            chkModPadre.Enabled = False
            RecargarArbolYDatos()
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutNodos()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Administración de Nodos (Carga Inicial)", True, Me)
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmAdminNodos_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutNodos()
    End Sub

    Private Sub FrmAdminNodos_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutNodos()
        End If
    End Sub

    Private Sub btnNuevoNodo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnNuevoNodo.Click
        If Not TienePermisoNodos() Then
            MessageBox.Show(Me, "No posee permisos para crear nodos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtIDNodoSel.Text) Then
            MessageBox.Show(Me, "Debe seleccionar un nodo padre para crear un nuevo nodo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            arbol4.Focus()
        Else
            If chkModPadre.Checked Then
                chkModPadre.Checked = False
            End If
            If Not GrpInfoNuevoNodo.Enabled Then
                GrpInfoNuevoNodo.Enabled = True
                If cmbGrupoNodo.Items.Count > 0 Then cmbGrupoNodo.SelectedIndex = 0
            End If

            Dim NODO As New Nodo
            txtIDNuevoNodo.Text = NODO.NUEVO_ID_NODO.ToString()
            GrpNodoPadre.Enabled = False
        End If
    End Sub

    Private Sub arbol4_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles arbol4.AfterSelect
        If arbol4.SelectedNode Is Nothing Then
            chkModPadre.Enabled = False
            Exit Sub
        End If
        chkModPadre.Enabled = (arbol4.SelectedNode.Name <> "1")
        If arbol4.SelectedNode.Name = "1" Then
            id_nodo_padre = "0"
        ElseIf arbol4.SelectedNode.Parent IsNot Nothing Then
            id_nodo_padre = arbol4.SelectedNode.Parent.Name
        End If
        id_nodo_select = arbol4.SelectedNode.Name
        nodo_anterior2 = id_nodo_select
        arbol4.SelectedNode.BackColor = Utilitarios.ColorSeleccion

        txtIDNodoSel.Text = arbol4.SelectedNode.Name
        txtDescNodoSel.Text = arbol4.SelectedNode.Text
        nivel_nodo_padre = arbol4.SelectedNode.Level

        If ds_arbol IsNot Nothing AndAlso ds_arbol.Tables.Count > 0 AndAlso ds_arbol.Tables(0).PrimaryKey IsNot Nothing AndAlso ds_arbol.Tables(0).PrimaryKey.Length > 0 Then
            Dim pkType As Type = ds_arbol.Tables(0).PrimaryKey(0).DataType
            Dim claveBuscada As Object = txtIDNodoSel.Text
            If pkType Is GetType(Integer) Then
                Dim idInt As Integer = 0
                If Integer.TryParse(txtIDNodoSel.Text.Trim(), idInt) Then claveBuscada = idInt
            End If
            Dim fila As DataRow = ds_arbol.Tables(0).Rows.Find(claveBuscada)
            PoblarDetalleNodoDesdeFila(fila)
        End If
        ActualizarResumenImpactoActual()
    End Sub

    Private Sub btnSalirNodos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalirNodos.Click
        Me.Close()
    End Sub

    Private Sub btnGuardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGuardar.Click
        If Not TienePermisoNodos() Then
            MessageBox.Show(Me, "No posee permisos para crear o modificar nodos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Try
            Dim nodo As New Nodo
            Dim cod_resp As Integer = 0
            Dim resp As String = ""

            If GrpInfoNuevoNodo.Enabled AndAlso Not chkModPadre.Checked Then
                Dim resp_ing_nodo As String = nodo.ValidarIngresoNodo()
                If String.IsNullOrEmpty(resp_ing_nodo) Then
                    Dim existe_nodo As String = nodo.BuscarNodo(txtIDNuevoNodo.Text.Trim())
                    If String.IsNullOrEmpty(existe_nodo) Then
                        Dim idCreado As String = txtIDNuevoNodo.Text.Trim()
                        Dim estado_nodo As Boolean = opcNuevoNodoAct.Checked
                        Dim aplica_mant As Boolean = opcAplicaMantSi.Checked
                        nodo.IngNodo(idCreado, txtIDNodoSel.Text.Trim(), txtDescNuevoNodo.Text.Trim(), (nivel_nodo_padre + 1).ToString(), estado_nodo, txtCodRmesNodoNuevo.Text.Trim(), Usuario.ObtenerSesionActualSegura(), fecha_instalacion.Value, txtPrioridad.Text.Trim(), txtCodSap.Text.Trim(), aplica_mant, cmbGrupoNodo.Text, cod_resp, resp)

                        If cod_resp = 1 Then
                            FrmResumenes.InvalidarCacheJerarquia()
                            RecargarArbolYDatos(idCreado)
                            MessageBox.Show(Me, resp, "Nodos", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            nodo.LimpiarFormNodos()
                        ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If
                    Else
                        MessageBox.Show(Me, "El ID de nodo ya existe en el sistema: " & existe_nodo, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Else
                    MessageBox.Show(Me, resp_ing_nodo, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            ElseIf chkModPadre.Checked Then
                If String.IsNullOrWhiteSpace(txtIDNuevoNodo.Text) OrElse String.IsNullOrWhiteSpace(txtIDNodoSel.Text) OrElse String.IsNullOrWhiteSpace(txtDescNuevoNodo.Text) Then
                    MessageBox.Show(Me, "Debe seleccionar el nuevo nodo padre en el árbol antes de guardar el traslado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If
                Dim idMovido As String = txtIDNuevoNodo.Text.Trim()
                Dim idNuevoPadre As String = txtIDNodoSel.Text.Trim()
                Dim nodoMovido As TreeNode = Nodo.MaterializarNodoPorId(arbol4, idMovido, 2)
                If Nodo.EsDescendienteOIgualEnCache(idMovido, idNuevoPadre, 2) OrElse EsNodoDescendienteOIgual(nodoMovido, idNuevoPadre) Then
                    MessageBox.Show(Me, "No puede mover un nodo dentro de sí mismo ni dentro de uno de sus descendientes.", "Validación de Jerarquía", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                Dim estado_nodo As Boolean = opcNuevoNodoAct.Checked
                Dim aplica_mant As Boolean = opcAplicaMantSi.Checked
                nodo.UpdNodo(idMovido, idNuevoPadre, txtDescNuevoNodo.Text.Trim(), (nivel_nodo_padre + 1).ToString(), estado_nodo, txtCodRmesNodoNuevo.Text.Trim(), Usuario.ObtenerSesionActualSegura(), fecha_instalacion.Value, txtPrioridad.Text.Trim(), txtCodSap.Text.Trim(), aplica_mant, cmbGrupoNodo.Text, cod_resp, resp)

                If cod_resp = 1 Then
                    FrmResumenes.InvalidarCacheJerarquia()
                    RecargarArbolYDatos(idMovido)
                    MessageBox.Show(Me, resp, "Nodos", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    nodo.LimpiarFormNodos()
                ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                    MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Else
                Dim resp_act_nodo As String = nodo.ValidarActualizacionNodo()
                If String.IsNullOrEmpty(resp_act_nodo) Then
                    Dim idEdit As String = txtIDNodoSel.Text.Trim()
                    Dim estado_nodo As Boolean = opcActivado.Checked
                    Dim aplica_mant As Boolean = opcAplicaMantSi2.Checked
                    nodo.UpdNodo(idEdit, id_nodo_padre, txtDescNodoSel.Text.Trim(), nivel_nodo_padre.ToString(), estado_nodo, txtCodRmes.Text.Trim(), Usuario.ObtenerSesionActualSegura(), fecha_instalacion2.Value, txtPrioridad2.Text.Trim(), txtCodSap2.Text.Trim(), aplica_mant, cmbGrupoNodo2.Text, cod_resp, resp)

                    If cod_resp = 1 Then
                        FrmResumenes.InvalidarCacheJerarquia()
                        RecargarArbolYDatos(idEdit)
                        MessageBox.Show(Me, resp, "Nodos", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        nodo.LimpiarFormNodos()
                    ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                        MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Else
                    MessageBox.Show(Me, resp_act_nodo, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Administración de Nodos (Guardar)", True, Me)
        End Try
    End Sub

    Private Sub btnLimpiarNodo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiarNodo.Click
        Dim nodo As New Nodo
        nodo.LimpiarFormNodos()
    End Sub

    Private Sub chkModPadre_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkModPadre.CheckedChanged
        If chkModPadre.Checked Then
            If Not String.IsNullOrWhiteSpace(txtIDNodoSel.Text) AndAlso Not String.IsNullOrWhiteSpace(txtDescNodoSel.Text) Then
                txtIDNuevoNodo.Text = txtIDNodoSel.Text
                txtIDNodoSel.ResetText()
                txtDescNuevoNodo.Text = txtDescNodoSel.Text
                txtDescNodoSel.ResetText()
                txtCodRmesNodoNuevo.Text = txtCodRmes.Text
                txtCodRmes.ResetText()
                fecha_instalacion.Value = fecha_instalacion2.Value
                txtPrioridad.Text = txtPrioridad2.Text
                txtPrioridad2.ResetText()
                txtCodSap.Text = txtCodSap2.Text
                txtCodSap2.ResetText()
                cmbGrupoNodo.Text = cmbGrupoNodo2.Text
                GrpInfoNuevoNodo.Enabled = False
                If opcActivado.Checked Then opcNuevoNodoAct.Checked = True Else opcNuevoNodoDesac.Checked = True
                If opcAplicaMantSi2.Checked Then opcAplicaMantSi.Checked = True Else opcAplicaMantNo.Checked = True
            End If
        ElseIf Not String.IsNullOrWhiteSpace(txtIDNuevoNodo.Text) Then
            txtIDNodoSel.Text = txtIDNuevoNodo.Text
            txtIDNuevoNodo.ResetText()
            txtDescNodoSel.Text = txtDescNuevoNodo.Text
            txtDescNuevoNodo.ResetText()
            txtCodRmes.Text = txtCodRmesNodoNuevo.Text
            txtCodRmesNodoNuevo.ResetText()
            fecha_instalacion2.Value = fecha_instalacion.Value
            txtPrioridad2.Text = txtPrioridad.Text
            txtPrioridad.ResetText()
            txtCodSap2.Text = txtCodSap.Text
            txtCodSap.ResetText()
            cmbGrupoNodo2.Text = cmbGrupoNodo.Text
            If opcNuevoNodoAct.Checked Then opcActivado.Checked = True Else opcDesactivado.Checked = True
            If opcAplicaMantSi.Checked Then opcAplicaMantSi2.Checked = True Else opcAplicaMantNo2.Checked = True
        End If
    End Sub

    Private Sub arbol4_BeforeSelect(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewCancelEventArgs) Handles arbol4.BeforeSelect
        Nodo.LimpiarResaltadoNodos(arbol4.Nodes)
    End Sub

    Private Sub arbol4_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles arbol4.Enter
        Try
            If form_limpio Then
                Dim nd As New Nodo
                If ds_arbol IsNot Nothing Then
                    ds_arbol.Dispose()
                    ds_arbol = Nothing
                End If
                ds_arbol = nd.CRG_NODOS_DST()
                If arbol4.SelectedNode IsNot Nothing Then
                    If arbol4.SelectedNode.Name = "1" Then
                        id_nodo_padre = "0"
                    ElseIf arbol4.SelectedNode.Parent IsNot Nothing Then
                        id_nodo_padre = arbol4.SelectedNode.Parent.Name
                    End If
                    id_nodo_select = arbol4.SelectedNode.Name
                    nodo_anterior2 = id_nodo_select
                    arbol4.SelectedNode.BackColor = Utilitarios.ColorSeleccion

                    txtIDNodoSel.Text = arbol4.SelectedNode.Name
                    txtDescNodoSel.Text = arbol4.SelectedNode.Text
                    nivel_nodo_padre = arbol4.SelectedNode.Level

                    If ds_arbol IsNot Nothing AndAlso ds_arbol.Tables.Count > 0 AndAlso ds_arbol.Tables(0).Columns.Contains("idnodo") Then
                        Dim columna_clave(0) As DataColumn
                        columna_clave(0) = ds_arbol.Tables(0).Columns("idnodo")
                        ds_arbol.Tables(0).PrimaryKey = columna_clave
                        Dim pkType As Type = ds_arbol.Tables(0).PrimaryKey(0).DataType
                        Dim claveBuscada As Object = txtIDNodoSel.Text
                        If pkType Is GetType(Integer) Then
                            Dim idInt As Integer = 0
                            If Integer.TryParse(txtIDNodoSel.Text.Trim(), idInt) Then claveBuscada = idInt
                        End If
                        Dim fila As DataRow = ds_arbol.Tables(0).Rows.Find(claveBuscada)
                        PoblarDetalleNodoDesdeFila(fila)
                    End If
                    ActualizarResumenImpactoActual()
                End If
                form_limpio = False
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Administración de Nodos (Refrescar Selección)", True, Me)
        End Try
    End Sub

    Private Sub txtBuscarNodoNd_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBuscarNodoNd.KeyUp
        If e.KeyCode = Keys.Enter Then e.SuppressKeyPress = True
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol4, txtBuscarNodoNd, e, id_nodo_select, nodo_anterior, 1)
    End Sub

    Private Sub txtBuscarNodoNd_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBuscarNodoNd.TextChanged
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol4, txtBuscarNodoNd, Nothing, id_nodo_select, nodo_anterior, 1)
    End Sub

    Private Sub txtPrioridad_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtPrioridad.KeyPress, txtPrioridad2.KeyPress
        Dim utilitario As New Utilitarios
        utilitario.solonumeros(e)
    End Sub

    Private Sub btnDatosTecnicos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDatosTecnicos.Click
        If String.IsNullOrWhiteSpace(id_nodo_select) OrElse arbol4.SelectedNode Is Nothing Then
            MessageBox.Show(Me, "Debe seleccionar un ítem del árbol antes de ver los datos técnicos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Using dlg As New FrmVerDatosTecnicos()
                dlg.id_nodo = id_nodo_select
                dlg.nivel = arbol4.SelectedNode.Level
                dlg.Text = "Datos Técnicos - " & arbol4.SelectedNode.Text
                dlg.ShowDialog(Me)
            End Using
        End If
    End Sub

    Private Sub btnCambiarEstadoNodo_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not TienePermisoNodos() Then
            MessageBox.Show(Me, "No posee permisos para cambiar el estado de nodos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim idInt As Integer = 0
        If Not Integer.TryParse(If(txtIDNodoSel.Text, String.Empty).Trim(), idInt) OrElse idInt <= 1 Then
            MessageBox.Show(Me, "Seleccione un equipo o componente válido (distinto de raíz).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim nuevoEstado As Boolean = Not opcActivado.Checked
        Dim nd As New Nodo()
        If Not nuevoEstado Then
            Dim imp = nd.ObtenerResumenImpactoNodo(idInt)
            If imp.TotalDependencias > 0 AndAlso
               MessageBox.Show(Me, String.Format("El nodo '{0}' tiene {1:N0} dependencias ({2} subnodos, {3} OT, {4} MP).{5}¿Desea desactivarlo de todos modos? (No se eliminará ningún registro histórico.)", txtDescNodoSel.Text.Trim(), imp.TotalDependencias, imp.Subnodos, imp.Ots, imp.Preventivas, Environment.NewLine), "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                Exit Sub
            End If
        End If
        Dim cod As Integer = 0
        Dim resp As String = String.Empty
        nd.UpdNodo(idInt.ToString(), id_nodo_padre, txtDescNodoSel.Text.Trim(), nivel_nodo_padre.ToString(), nuevoEstado, txtCodRmes.Text.Trim(), Usuario.ObtenerSesionActualSegura(), fecha_instalacion2.Value, txtPrioridad2.Text.Trim(), txtCodSap2.Text.Trim(), opcAplicaMantSi2.Checked, cmbGrupoNodo2.Text, cod, resp)
        If cod = 1 Then
            FrmResumenes.InvalidarCacheJerarquia()
            RecargarArbolYDatos(idInt.ToString())
            ActualizarResumenImpactoActual()
            MessageBox.Show(Me, If(nuevoEstado, "Nodo activado correctamente.", "Nodo desactivado correctamente."), "Nodos", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ElseIf cod <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnEliminarNodo_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not TienePermisoNodos() Then
            MessageBox.Show(Me, "No posee permisos para eliminar nodos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim idInt As Integer = 0
        If Not Integer.TryParse(If(txtIDNodoSel.Text, String.Empty).Trim(), idInt) OrElse idInt <= 1 Then
            MessageBox.Show(Me, "Seleccione un nodo hoja sin dependencias para eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If MessageBox.Show(Me, String.Format("¿Está seguro de eliminar el nodo '{0}' (ID {1})? Solo se permiten eliminar nodos sin historial ni subnodos.", txtDescNodoSel.Text.Trim(), idInt), "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Exit Sub
        End If
        Dim nd As New Nodo()
        Dim cod As Integer = 0
        Dim resp As String = String.Empty
        nd.DelNodo(idInt.ToString(), Usuario.ObtenerSesionActualSegura(), cod, resp)
        If cod = 1 Then
            FrmResumenes.InvalidarCacheJerarquia()
            RecargarArbolYDatos("1")
            nd.LimpiarFormNodos()
            MessageBox.Show(Me, resp, "Nodos", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ElseIf cod <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
            MessageBox.Show(Me, resp, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub FrmAdminNodos_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles Me.FormClosed
        If ds_arbol IsNot Nothing Then
            ds_arbol.Dispose()
            ds_arbol = Nothing
        End If
    End Sub
End Class
