Imports Microsoft.Data.SqlClient
Public Class frm_OT
    Dim utilitario As New Utilitarios
    Public id_nodo_ot_select As String
    Public nodo_anterior As String = ""
    Public nodo_anterior2 As String = ""
    Public DST_ARBOL As New DataSet
    Public DSPOT As New DataSet
    Public DSIOT As New DataSet
    Public DSOEXOT As New DataSet
    Public form_limpio As Boolean = False
    Public ot_cargada_actual As String = ""
    Private _cargandoOt As Boolean = False

    Private Function CeldaStr(ByVal row As DataGridViewRow, ByVal colIndex As Integer) As String
        If row Is Nothing OrElse colIndex < 0 OrElse colIndex >= row.Cells.Count Then Return ""
        Dim val = row.Cells(colIndex).Value
        If val Is Nothing OrElse IsDBNull(val) Then Return ""
        Return val.ToString().Trim()
    End Function

    Private Shared Function ValorComboStr(ByVal cmb As ComboBox) As String
        If cmb Is Nothing OrElse cmb.SelectedValue Is Nothing OrElse TypeOf cmb.SelectedValue Is DataRowView Then
            Return String.Empty
        End If
        Return cmb.SelectedValue.ToString()
    End Function

    Private Sub frm_OT_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            Dim nd As New Nodo
            Dim nodoRaiz As New TreeNode
            Dim Cargo As New Cargo
            Dim OT As New OT
            Dim falla As New ModoFalla
            Dim sintoma As New Sintoma

            Cargo.crgTipoInter(cmb_Tipo_Det)
            sintoma.crgCmbSintoma(cmbSintoma)
            nodoRaiz.Name = "1"
            nodoRaiz.Text = "Cambiaso Hnos. S.A.C."
            nd.CRG_NODO_HIJO(nodoRaiz)
            arbol3.BeginUpdate()
            arbol3.Nodes.Clear()
            arbol3.Nodes.Add(nodoRaiz)
            arbol3.EndUpdate()
            OT.CrgCmbDetencion(cmb_det)
            OT.autocompletar_personal(txtRecibidoPor, txtSolicitadoPor, txtCerradoPor)
            falla.crgTipoFalla(cmb_Tipo_trab)
            falla.crgModoFalla(cmbFalla)
            PanFechaCierreOt.Enabled = False
            cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(0))
            cmbEstadoOt.Enabled = False
            btn_guardar.Enabled = Usuario.PermisoGuardarOt
            btn_eliminar.Enabled = Usuario.PermisoEliminarOt
            ToolTip1.SetToolTip(btnAgrfilaOt, "Agregar fila en la pestaña actual")
            ToolTip1.SetToolTip(btnDelFilaOt, "Eliminar fila seleccionada en la pestaña actual")
            tipo_turno()
            Utilitarios.AplicarTemaModerno(Me)
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub GuardarGrillasHijasOt(ByVal otSvc As OT, ByVal esNuevo As Boolean)
        If grillaPersonalOt.RowCount > 0 Then
            For i = 0 To grillaPersonalOt.RowCount - 1
                If grillaPersonalOt.Rows(i).IsNewRow Then Continue For
                Dim rutPer As String = CeldaStr(grillaPersonalOt.Rows(i), 0)
                If Not String.IsNullOrEmpty(rutPer) Then
                    If esNuevo Then
                        otSvc.IngPersonalOt(rutPer, txtNot.Text, CeldaStr(grillaPersonalOt.Rows(i), 2))
                    Else
                        otSvc.UpdPersonalOt(txtNot.Text, rutPer, CeldaStr(grillaPersonalOt.Rows(i), 2))
                    End If
                End If
            Next
        End If

        If grillaInsumosOt.RowCount > 0 Then
            For i = 0 To grillaInsumosOt.RowCount - 1
                If grillaInsumosOt.Rows(i).IsNewRow Then Continue For
                Dim codIns As String = CeldaStr(grillaInsumosOt.Rows(i), 0)
                If Not String.IsNullOrEmpty(codIns) Then
                    If esNuevo Then
                        otSvc.IngInsumosOt(txtNot.Text, codIns, CeldaStr(grillaInsumosOt.Rows(i), 3), CeldaStr(grillaInsumosOt.Rows(i), 4))
                    Else
                        otSvc.UpdInsumosOt(txtNot.Text, codIns, CeldaStr(grillaInsumosOt.Rows(i), 3), CeldaStr(grillaInsumosOt.Rows(i), 4))
                    End If
                End If
            Next
        End If

        If grillaOtExternas.RowCount > 0 Then
            For i = 0 To grillaOtExternas.RowCount - 1
                If grillaOtExternas.Rows(i).IsNewRow Then Continue For
                Dim codExt As String = CeldaStr(grillaOtExternas.Rows(i), 0)
                If Not String.IsNullOrEmpty(codExt) Then
                    If esNuevo Then
                        otSvc.IngOtExterna(txtNot.Text, codExt, CeldaStr(grillaOtExternas.Rows(i), 1))
                    Else
                        otSvc.UpdOtExterna(txtNot.Text, codExt, CeldaStr(grillaOtExternas.Rows(i), 1))
                    End If
                End If
            Next
        End If
    End Sub

    Private Sub CargarGrillasHijasOt(ByVal otSvc As OT)
        Dim formato_grid As New FormatoGrillas

        If DSPOT.Tables.Count = 0 Then
            grillaPersonalOt.Columns.Clear()
            otSvc.CrgPersonalOt(txtNot.Text, DSPOT)
            If DSPOT.Tables.Count > 0 Then
                grillaPersonalOt.DataSource = DSPOT.Tables(0)
                formato_grid.grillasOT(grillaPersonalOt)
            End If
        End If

        If DSIOT.Tables.Count = 0 Then
            otSvc.CrgInsumosOt(txtNot.Text, DSIOT)
            If DSIOT.Tables.Count > 0 AndAlso DSIOT.Tables(0).Rows.Count > 0 Then
                Dim j As Integer = 0
                For i = 0 To DSIOT.Tables(0).Rows.Count - 1
                    grillaInsumosOt.Rows.Add()
                    grillaInsumosOt.Rows(j).Cells(0).Value = DSIOT.Tables(0).Rows(i).Item(0).ToString
                    grillaInsumosOt.Rows(j).Cells(1).Value = DSIOT.Tables(0).Rows(i).Item(1).ToString
                    grillaInsumosOt.Rows(j).Cells(2).Value = DSIOT.Tables(0).Rows(i).Item(2).ToString
                    grillaInsumosOt.Rows(j).Cells(3).Value = DSIOT.Tables(0).Rows(i).Item(3).ToString
                    grillaInsumosOt.Rows(j).Cells(4).Value = DSIOT.Tables(0).Rows(i).Item(4).ToString
                    grillaInsumosOt.Rows(j).Cells(5).Value = DSIOT.Tables(0).Rows(i).Item(5).ToString
                    j = j + 1
                Next
            End If
            formato_grid.grillasOT(grillaInsumosOt)
        End If

        If DSOEXOT.Tables.Count = 0 Then
            otSvc.CrgOtExterna(txtNot.Text, DSOEXOT)
            grillaOtExternas.Columns.Clear()
            If DSOEXOT.Tables.Count > 0 Then
                grillaOtExternas.DataSource = DSOEXOT.Tables(0)
                formato_grid.grillasOT(grillaOtExternas)
            End If
        End If
    End Sub

    Private Sub btn_guardar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar.Click
        If Not Usuario.PermisoGuardarOt Then
            MessageBox.Show(Me, "No posee permisos para ingresar o modificar órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim cod_resp As Integer = 0
        Dim resp As String = ""
        Dim existe_ot As String = ""
        Dim OT As New OT
        Dim respuesta As String = ""
        Dim resp_ot_abierta As String = ""
        Dim estado_ot As String = ""
        Dim mant_interna As Boolean = chkOtMpInterna.Checked

        If chkOtCierre.Checked Then
            respuesta = OT.validarOtCerrada
            If respuesta = "" Then
                existe_ot = OT.BuscarNumOt(txtNot.Text)
                If existe_ot = "" Then
                    If Not Usuario.PermisoIngresarOt Then
                        MessageBox.Show(Me, "No posee permisos para ingresar nuevas órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If cmbEstadoOt.Text = "CERRADA" Then
                        estado_ot = "cerrada"
                    ElseIf cmbEstadoOt.Text = "NULA" Then
                        estado_ot = "nula"
                    Else
                        MsgBox("Debe seleccionar el estado 'CERRADA' o 'NULA'. Si no desea cerrar la OT presione Limpiar.", MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If

                    OT.IngOtCerrada(txtNot.Text, id_nodo_ot_select, ValorComboStr(cmbSintoma), ValorComboStr(cmbFalla), dt_fecha_rec.Value, dt_hr_rec.Value, dt_fecha_ini.Value, dt_hr_ini.Value, dt_fecha_ter.Value, dt_hr_ter.Value, dt_fecha_cierre.Value, dt_hr_cierre.Value, txtDuracionOt.Text, ValorComboStr(cmb_Tipo_Det), cmb_det.Text, text_des_falla.Text, txtDescTrab.Text, txtSolicitadoPor.Text, txtRecibidoPor.Text, txtCerradoPor.Text, ValorComboStr(cmb_Tipo_trab), principal.lblUsuario.Text, estado_ot, mant_interna, cod_resp, resp)
                    If cod_resp = 1 Then
                        GuardarGrillasHijasOt(OT, True)
                        MsgBox(resp, MsgBoxStyle.Information, "Validación")
                        OT.LimpiarFrmOt()
                    ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                        MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                    End If
                Else
                    If Not Usuario.PermisoModificarOt Then
                        MessageBox.Show(Me, "No posee permisos para modificar órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    If cmbEstadoOt.Text = "CERRADA" Then
                        estado_ot = "cerrada"
                    ElseIf cmbEstadoOt.Text = "NULA" Then
                        If Not Usuario.PermisoAnularOt AndAlso Not Usuario.EsAdministrador Then
                            MessageBox.Show(Me, "No posee permisos para anular órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Exit Sub
                        End If
                        If MsgBox("¿Está seguro de anular la OT " & txtNot.Text.Trim() & "?", MsgBoxStyle.YesNo, "Anular Orden de Trabajo") = MsgBoxResult.Yes Then
                            estado_ot = "nula"
                        Else
                            Exit Sub
                        End If
                    Else
                        MsgBox("Opción inválida: debe seleccionar el estado 'CERRADA' o 'NULA'.", MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If

                    OT.UpdOtCerrada(txtNot.Text, id_nodo_ot_select, ValorComboStr(cmbSintoma), ValorComboStr(cmbFalla), dt_fecha_rec.Value, dt_hr_rec.Value, dt_fecha_ini.Value, dt_hr_ini.Value, dt_fecha_ter.Value, dt_hr_ter.Value, dt_fecha_cierre.Value, dt_hr_cierre.Value, txtDuracionOt.Text, ValorComboStr(cmb_Tipo_Det), cmb_det.Text, text_des_falla.Text, txtDescTrab.Text, txtSolicitadoPor.Text, txtRecibidoPor.Text, txtCerradoPor.Text, ValorComboStr(cmb_Tipo_trab), principal.lblUsuario.Text, estado_ot, mant_interna, cod_resp, resp)
                    If cod_resp = 1 Then
                        GuardarGrillasHijasOt(OT, False)
                        MsgBox(resp, MsgBoxStyle.Information, "Validación")
                        OT.LimpiarFrmOt()
                    ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                        MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                    End If
                End If
            ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(respuesta) Then
                MsgBox(respuesta, MsgBoxStyle.Exclamation, "Validación")
            End If
        Else
            resp_ot_abierta = OT.validarOtAbierta
            If resp_ot_abierta = "" Then
                existe_ot = OT.BuscarNumOt(txtNot.Text)
                If existe_ot = "" Then
                    If Not Usuario.PermisoIngresarOt Then
                        MessageBox.Show(Me, "No posee permisos para ingresar nuevas órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    OT.IngOtAbierta(txtNot.Text, id_nodo_ot_select, ValorComboStr(cmbSintoma), ValorComboStr(cmbFalla), dt_fecha_rec.Value, dt_hr_rec.Value, dt_fecha_ini.Value, dt_hr_ini.Value, ValorComboStr(cmb_Tipo_Det), cmb_det.Text, text_des_falla.Text, txtSolicitadoPor.Text, txtRecibidoPor.Text, ValorComboStr(cmb_Tipo_trab), principal.lblUsuario.Text, txtDescTrab.Text, mant_interna, cod_resp, resp)
                    If cod_resp = 1 Then
                        GuardarGrillasHijasOt(OT, True)
                        MsgBox(resp, MsgBoxStyle.Information, "Validación")
                        OT.LimpiarFrmOt()
                    ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                        MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                    End If
                Else
                    If Not Usuario.PermisoModificarOt Then
                        MessageBox.Show(Me, "No posee permisos para modificar órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If

                    OT.UpdOtAbierta(txtNot.Text, id_nodo_ot_select, ValorComboStr(cmbSintoma), ValorComboStr(cmbFalla), dt_fecha_rec.Value, dt_hr_rec.Value, dt_fecha_ini.Value, dt_hr_ini.Value, ValorComboStr(cmb_Tipo_Det), cmb_det.Text, text_des_falla.Text, txtSolicitadoPor.Text, txtRecibidoPor.Text, ValorComboStr(cmb_Tipo_trab), principal.lblUsuario.Text, mant_interna, txtDescTrab.Text, cod_resp, resp)
                    If cod_resp = 1 Then
                        GuardarGrillasHijasOt(OT, False)
                        MsgBox(resp, MsgBoxStyle.Information, "Validación")
                        OT.LimpiarFrmOt()
                    ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                        MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                    End If
                End If
            Else
                MsgBox(resp_ot_abierta, MsgBoxStyle.Exclamation, "Validación")
            End If
        End If
    End Sub

    Private Sub dt_hr_rec_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_hr_rec.ValueChanged
        tipo_turno()
        If _cargandoOt Then Exit Sub
        dt_hr_ini.Value = dt_hr_rec.Value
    End Sub

    Private Sub tipo_turno()
        Dim totalMinutos As Integer = dt_hr_rec.Value.Hour * 60 + dt_hr_rec.Value.Minute
        If totalMinutos >= 15 * 60 Then
            text_turno.Text = "TT"
        ElseIf totalMinutos >= 7 * 60 + 30 Then
            text_turno.Text = "TM"
        Else
            text_turno.Text = "TN"
        End If
    End Sub

    Private Sub CalcularDuracionOt()
        Dim f_inicio As DateTime = dt_fecha_ini.Value.Date.Add(New TimeSpan(dt_hr_ini.Value.Hour, dt_hr_ini.Value.Minute, 0))
        Dim f_termino As DateTime = dt_fecha_ter.Value.Date.Add(New TimeSpan(dt_hr_ter.Value.Hour, dt_hr_ter.Value.Minute, 0))
        txtDuracionOt.Text = FormatNumber(DateDiff(DateInterval.Minute, f_inicio, f_termino) / 60, 1)
    End Sub

    Private Sub text_not_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNot.KeyPress
        utilitario.solonumeros(e)
    End Sub

    Private Sub btn_limpiar_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_limpiar.Click
        Dim OT As New OT
        OT.LimpiarFrmOt()
    End Sub

    Private Sub btn_salir_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_salir.Click
        Me.Close()
    End Sub

    Private Sub arbol3_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles arbol3.AfterSelect
        If arbol3.SelectedNode Is Nothing Then Exit Sub
        id_nodo_ot_select = arbol3.SelectedNode.Name
        nodo_anterior2 = id_nodo_ot_select
        arbol3.SelectedNode.BackColor = Utilitarios.ColorSeleccion
    End Sub

    Private Sub txtBuscarNodo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBuscarNodo.KeyUp
        If e.KeyCode = Keys.Enter Then e.SuppressKeyPress = True
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol3, txtBuscarNodo, e, id_nodo_ot_select, nodo_anterior, 2)
    End Sub

    Private Sub txtBuscarNodo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBuscarNodo.TextChanged
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol3, txtBuscarNodo, Nothing, id_nodo_ot_select, nodo_anterior, 2)
    End Sub

    Private Sub chkOtCierre_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkOtCierre.CheckedChanged
        If chkOtCierre.Checked Then
            PanFechaCierreOt.Enabled = True
            Dim OT As New OT
            OT.autocompletar_personal(txtCerradoPor)
            cmbEstadoOt.Enabled = True
            If Not _cargandoOt AndAlso cmbEstadoOt.Items.Count > 1 Then
                cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(1))
            End If
        Else
            PanFechaCierreOt.Enabled = False
            If cmbEstadoOt.Items.Count > 0 Then
                cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(0))
            End If
            cmbEstadoOt.Enabled = False
        End If
    End Sub

    Private Sub dt_hr_ter_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_hr_ter.ValueChanged
        If _cargandoOt Then Exit Sub
        CalcularDuracionOt()
        dt_hr_cierre.Value = dt_hr_ter.Value
    End Sub

    Private Sub btnAgrfilaOt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAgrfilaOt.Click
        Try
            If TabOt.SelectedTab Is Nothing Then Exit Sub
            Select Case TabOt.SelectedTab.Text
                Case "Personal"
                    If DSPOT.Tables.Count > 0 Then
                        Dim fila As DataRow = DSPOT.Tables(0).NewRow()
                        DSPOT.Tables(0).Rows.Add(fila)
                    Else
                        grillaPersonalOt.Rows.Add()
                    End If

                Case "Insumos, Repuestos"
                    grillaInsumosOt.Rows.Add()

                Case "OT Externas"
                    If DSOEXOT.Tables.Count > 0 Then
                        Dim fila As DataRow = DSOEXOT.Tables(0).NewRow
                        DSOEXOT.Tables(0).Rows.Add(fila)
                    Else
                        grillaOtExternas.Rows.Add()
                    End If
            End Select
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Órdenes de Trabajo (Agregar Fila OT)", True, Me)
        End Try
    End Sub

    Private Sub grillaPersonalOt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grillaPersonalOt.KeyDown
        If grillaPersonalOt.CurrentCell IsNot Nothing AndAlso grillaPersonalOt.CurrentCell.ColumnIndex = 1 Then
            If e.KeyCode = Keys.Enter Then
                FrmBuscarPersonal.nombre_form = "frm_OT"
                FrmBuscarPersonal.Show()
            End If
        End If
    End Sub

    Public Function CargarOrdenTrabajoExistente(ByVal numOtTexto As String, Optional ByVal solicitarConfirmacion As Boolean = False) As Boolean
        Dim numOtActual As String = If(numOtTexto, String.Empty).Trim()
        If String.IsNullOrEmpty(numOtActual) Then
            ot_cargada_actual = ""
            Return False
        End If

        Dim numOtInt As Integer = 0
        If Not Utilitarios.TrySafeInt(numOtActual, numOtInt) OrElse numOtInt <= 0 Then
            Return False
        End If
        numOtActual = numOtInt.ToString()

        Try
            Dim OT As New OT
            Dim DST_OT As New DataSet
            Dim id_nodo As String = ""
            Dim fecha_inicio As DateTime

            If solicitarConfirmacion Then
                Dim resp_num_ot As String = OT.BuscarNumOt(numOtActual)
                If String.IsNullOrEmpty(resp_num_ot) Then
                    ot_cargada_actual = ""
                    Return False
                End If
                If MsgBox(resp_num_ot & Environment.NewLine & "¿Desea modificarla?", MsgBoxStyle.YesNo, "Validación") <> MsgBoxResult.Yes Then
                    ot_cargada_actual = numOtActual
                    Return False
                End If
            End If

            OT.CrgOrdenTrabajo(numOtActual, DST_OT)
            If DST_OT.Tables.Count = 0 OrElse DST_OT.Tables(0).Rows.Count = 0 Then
                If Not solicitarConfirmacion Then
                    MessageBox.Show(Me, String.Format("No se encontró información editable para la OT N° {0}.", numOtActual), "Orden de Trabajo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                Return False
            End If

            If DSIOT.Tables.Count > 0 Then DSIOT.Tables.Clear()
            If DSPOT.Tables.Count > 0 Then DSPOT.Tables.Clear()
            If DSOEXOT.Tables.Count > 0 Then DSOEXOT.Tables.Clear()

            OT.LimpiarFrmOt()

            fecha_inicio = DateTime.Today
            If Not IsDBNull(DST_OT.Tables(0).Rows(0).Item(8)) Then
                DateTime.TryParse(DST_OT.Tables(0).Rows(0).Item(8).ToString(), fecha_inicio)
            End If

            Dim rowOt As DataRow = DST_OT.Tables(0).Rows(0)
            Dim estadoOt As String = If(IsDBNull(rowOt.Item(17)), String.Empty, rowOt.Item(17).ToString().Trim().ToLowerInvariant())
            Dim esHistorico As Boolean = False

            _cargandoOt = True
            Try
                txtNot.Text = rowOt.Item(0).ToString()
                cmb_Tipo_Det.Text = rowOt.Item(5).ToString()
                cmbSintoma.Text = rowOt.Item(3).ToString()
                cmbFalla.Text = rowOt.Item(4).ToString()
                Utilitarios.AsignarFechaSegura(dt_fecha_rec, rowOt.Item(6), DateTime.Today)
                Utilitarios.AsignarFechaSegura(dt_hr_rec, rowOt.Item(7), DateTime.Now)
                Utilitarios.AsignarFechaSegura(dt_fecha_ini, rowOt.Item(8), DateTime.Today)
                Utilitarios.AsignarFechaSegura(dt_hr_ini, rowOt.Item(9), DateTime.Now)
                cmb_det.Text = rowOt.Item(14).ToString()
                text_des_falla.Text = rowOt.Item(15).ToString()
                cmb_Tipo_trab.Text = rowOt.Item(2).ToString()
                txtRecibidoPor.Text = rowOt.Item(19).ToString()
                txtSolicitadoPor.Text = rowOt.Item(20).ToString()
                chkOtMpInterna.Checked = (rowOt.Item(22).ToString().ToLower() = "true" OrElse rowOt.Item(22).ToString() = "1")
                txtDescTrab.Text = rowOt.Item(16).ToString()
                id_nodo = rowOt.Item(1).ToString()
                Nodo.SeleccionarNodoPorId(arbol3, id_nodo, id_nodo_ot_select)

                If estadoOt = "abierta" Then
                    cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(0))
                ElseIf estadoOt = "cerrada" OrElse estadoOt = "nula" Then
                    chkOtCierre.Checked = True
                    chkOtCierre.Enabled = (estadoOt = "nula")
                    cmbEstadoOt.Enabled = True

                    If fecha_inicio < New DateTime(2012, 1, 1) Then
                        esHistorico = True
                        MsgBox("La orden está en modo de solo lectura," & Environment.NewLine & "pertenece al histórico y no puede ser modificada.", MsgBoxStyle.Information, "Validación")
                    End If

                    cmbEstadoOt.Text = Convert.ToString(cmbEstadoOt.Items(If(estadoOt = "cerrada", 1, 2)))
                    Utilitarios.AsignarFechaSegura(dt_fecha_ter, rowOt.Item(10), dt_fecha_ini.Value)
                    Utilitarios.AsignarFechaSegura(dt_hr_ter, rowOt.Item(11), dt_hr_ini.Value)
                    txtDuracionOt.Text = rowOt.Item(18).ToString()
                    Utilitarios.AsignarFechaSegura(dt_fecha_cierre, rowOt.Item(12), dt_fecha_ter.Value)
                    Utilitarios.AsignarFechaSegura(dt_hr_cierre, rowOt.Item(13), dt_hr_ter.Value)
                    txtCerradoPor.Text = rowOt.Item(21).ToString()
                End If
            Finally
                _cargandoOt = False
            End Try

            btn_guardar.Enabled = (Not esHistorico) AndAlso Usuario.PermisoModificarOt
            btn_eliminar.Enabled = (Not esHistorico) AndAlso Usuario.PermisoEliminarOt

            CargarGrillasHijasOt(OT)
            ot_cargada_actual = txtNot.Text.Trim()
            If Not solicitarConfirmacion Then
                text_des_falla.Focus()
            End If
            Return True
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Cargar Orden de Trabajo", True, Me)
            Return False
        End Try
    End Function

    Private Sub txtNot_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtNot.LostFocus
        If principal.CambiandoAmbiente OrElse Not Me.Visible OrElse Me.Disposing Then Exit Sub
        If btn_salir.Focused OrElse btn_limpiar.Focused Then Exit Sub

        Dim numOtActual As String = txtNot.Text.Trim()
        If numOtActual = "" Then
            ot_cargada_actual = ""
            Exit Sub
        End If

        If String.Equals(numOtActual, ot_cargada_actual, StringComparison.OrdinalIgnoreCase) Then
            Exit Sub
        End If

        CargarOrdenTrabajoExistente(numOtActual, True)
    End Sub

    Private Sub grillaInsumosOt_DataError(ByVal sender As Object, ByVal e As DataGridViewDataErrorEventArgs) Handles grillaInsumosOt.DataError
        e.ThrowException = False
    End Sub

    Private Sub arbol3_BeforeSelect(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewCancelEventArgs) Handles arbol3.BeforeSelect
        Nodo.LimpiarResaltadoNodos(arbol3.Nodes)
    End Sub

    Private Sub btn_eliminar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_eliminar.Click
        If Not Usuario.PermisoEliminarOt Then
            MessageBox.Show(Me, "No posee permisos para eliminar órdenes de trabajo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If txtNot.Text = "" Then
            MsgBox("Debe ingresar un N° de OT antes de eliminar", MsgBoxStyle.Exclamation, "Validación")
        Else
            If MsgBox("¿Está seguro de que desea eliminar la orden N° " & txtNot.Text.Trim() & "?", MsgBoxStyle.YesNo, "Validación") = MsgBoxResult.Yes Then
                Dim ot As New OT
                Dim cod_resp As Integer = 0
                Dim resp As String = ""

                ot.DelOrdenTrabajo(txtNot.Text, principal.lblUsuario.Text, cod_resp, resp)

                If cod_resp = 1 Then
                    MsgBox(resp, MsgBoxStyle.Information, "Validación")
                    ot.LimpiarFrmOt()
                    Exit Sub
                ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                    MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                    Exit Sub
                End If
            End If
        End If

    End Sub

    Private Sub btnDelFilaOt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelFilaOt.Click
        Dim OT As New OT

        Try
            If TabOt.SelectedTab Is Nothing Then Exit Sub
            Select Case TabOt.SelectedTab.Text
                Case "Personal"
                    If DSPOT.Tables.Count > 0 Then
                        With grillaPersonalOt
                            If .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then Exit Sub
                            Dim rutPer As String = CeldaStr(.CurrentRow, 0)
                            If String.IsNullOrEmpty(rutPer) Then
                                .Rows.Remove(.CurrentRow)
                                Exit Sub
                            End If

                            If MsgBox("¿Está seguro que desea eliminar el personal: " & CeldaStr(.CurrentRow, 1) & "?", MsgBoxStyle.YesNo, "Validación") = MsgBoxResult.Yes Then
                                Dim cod_resp As Integer = 0
                                Dim resp As String = ""
                                OT.DelPersonalOt(txtNot.Text, rutPer, cod_resp, resp)

                                If cod_resp = 1 Then
                                    MsgBox(resp, MsgBoxStyle.Information, "Validación")
                                    .Rows.Remove(.CurrentRow)
                                    Exit Sub
                                ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                                    MsgBox(resp, MsgBoxStyle.Exclamation, "Validación")
                                    Exit Sub
                                End If
                            End If
                        End With
                    Else
                        With grillaPersonalOt
                            If .RowCount = 0 OrElse .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then
                                MsgBox("No hay una fila válida seleccionada para eliminar.", MsgBoxStyle.Exclamation, "Validación")
                                Exit Sub
                            End If
                            .Rows.Remove(.CurrentRow)
                        End With
                    End If

                Case "Insumos, Repuestos"
                    With grillaInsumosOt
                        If .RowCount = 0 OrElse .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then
                            MsgBox("No hay una fila válida seleccionada para eliminar.", MsgBoxStyle.Exclamation, "Validación")
                            Exit Sub
                        End If
                        Dim codIns As String = CeldaStr(.CurrentRow, 0)
                        If String.IsNullOrEmpty(codIns) OrElse String.IsNullOrEmpty(CeldaStr(.CurrentRow, 3)) OrElse String.IsNullOrEmpty(CeldaStr(.CurrentRow, 4)) Then
                            .Rows.Remove(.CurrentRow)
                            Exit Sub
                        Else
                            If MsgBox("¿Está seguro de eliminar el insumo seleccionado?", MsgBoxStyle.YesNo, "Validación") = MsgBoxResult.Yes Then
                                Dim cod_resp As Integer = 0
                                Dim resp As String = ""
                                OT.DelInsumoOt(txtNot.Text, codIns, cod_resp, resp)

                                If cod_resp = 1 Then
                                    MsgBox(resp, MsgBoxStyle.Information, "Validación")
                                    .Rows.Remove(.CurrentRow)
                                ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                                    MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                                End If
                            End If
                        End If
                    End With

                Case "OT Externas"
                    If DSOEXOT.Tables.Count > 0 Then
                        With grillaOtExternas
                            If .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then Exit Sub
                            Dim codExt As String = CeldaStr(.CurrentRow, 0)
                            If String.IsNullOrEmpty(codExt) Then
                                .Rows.Remove(.CurrentRow)
                                Exit Sub
                            End If

                            If MsgBox("¿Está seguro de eliminar la orden externa: " & codExt & "?", MsgBoxStyle.YesNo, "Validación") = MsgBoxResult.Yes Then
                                Dim cod_resp As Integer = 0
                                Dim resp As String = ""
                                OT.DelOtExterna(txtNot.Text, codExt, cod_resp, resp)
                                If cod_resp = 1 Then
                                    MsgBox(resp, MsgBoxStyle.Information, "Validación")
                                    .Rows.Remove(.CurrentRow)
                                ElseIf cod_resp <> -1 AndAlso Not String.IsNullOrWhiteSpace(resp) Then
                                    MsgBox(resp, MsgBoxStyle.Critical, "Validación")
                                End If
                            End If
                        End With
                    Else
                        With grillaOtExternas
                            If .RowCount = 0 OrElse .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then
                                MsgBox("No hay una fila válida seleccionada para eliminar.", MsgBoxStyle.Exclamation, "Validación")
                                Exit Sub
                            End If
                            .Rows.Remove(.CurrentRow)
                        End With
                    End If
            End Select
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Órdenes de Trabajo (Eliminar Fila OT)", True, Me)
        End Try

    End Sub

    Private Sub grillaInsumosOt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles grillaInsumosOt.KeyDown
        If e.KeyCode = Keys.Enter Then
            FrmBuscarInsumo.nombre_form = "OT"
            FrmBuscarInsumo.Show()
        End If
    End Sub

    Private Sub dt_fecha_rec_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_fecha_rec.ValueChanged
        If _cargandoOt Then Exit Sub
        dt_fecha_ini.Value = dt_fecha_rec.Value
    End Sub

    Private Sub dt_fecha_ini_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_fecha_ini.ValueChanged
        If Not _cargandoOt AndAlso chkOtCierre.Checked Then
            CalcularDuracionOt()
        End If
    End Sub

    Private Sub dt_hr_ini_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_hr_ini.ValueChanged
        If Not _cargandoOt AndAlso chkOtCierre.Checked Then
            CalcularDuracionOt()
        End If
    End Sub

    Private Sub dt_fecha_ter_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_fecha_ter.ValueChanged
        If _cargandoOt Then Exit Sub
        CalcularDuracionOt()
        dt_fecha_cierre.Value = dt_fecha_ter.Value
    End Sub

    Private Sub dt_fecha_cierre_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dt_fecha_cierre.ValueChanged
        If _cargandoOt Then Exit Sub
        CalcularDuracionOt()
    End Sub

    Private Sub btn_buscar_per_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_buscar_per.Click
        FrmBuscarPersonal.nombre_form = "frm_OT"
        FrmBuscarPersonal.Show()
    End Sub

    Private Sub arbol3_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles arbol3.Enter
        If form_limpio AndAlso arbol3.SelectedNode IsNot Nothing Then
            id_nodo_ot_select = arbol3.SelectedNode.Name
            nodo_anterior2 = id_nodo_ot_select
            arbol3.SelectedNode.BackColor = Utilitarios.ColorSeleccion
        End If
    End Sub

    Private Sub ValidarFormatoPersonalTextBox(ByVal tb As TextBox)
        If Me.Disposing OrElse tb Is Nothing Then Exit Sub
        Dim limpio As String = If(tb.Text, String.Empty).Replace(" "c, String.Empty).Replace("."c, String.Empty).Trim().ToUpperInvariant()
        If tb.Text <> limpio Then
            tb.Text = limpio
        End If
    End Sub

    Private Sub txtRecibidoPor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtRecibidoPor.KeyPress
        utilitario.ValidarPersonalOT(e)
    End Sub

    Private Sub txtRecibidoPor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtRecibidoPor.LostFocus
        ValidarFormatoPersonalTextBox(txtRecibidoPor)
    End Sub

    Private Sub txtSolicitadoPor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtSolicitadoPor.KeyPress
        utilitario.ValidarPersonalOT(e)
    End Sub

    Private Sub txtSolicitadoPor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSolicitadoPor.LostFocus
        ValidarFormatoPersonalTextBox(txtSolicitadoPor)
    End Sub

    Private Sub txtCerradoPor_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtCerradoPor.KeyPress
        utilitario.ValidarPersonalOT(e)
    End Sub

    Private Sub txtCerradoPor_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtCerradoPor.LostFocus
        ValidarFormatoPersonalTextBox(txtCerradoPor)
    End Sub
End Class
