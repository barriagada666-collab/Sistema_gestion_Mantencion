Public Class FrmDetalleOt
    Public num_ot As String
    Public itemMaquinaTexto As String = ""

    Private Function FormatearFechaHora(ByVal fechaObj As Object, ByVal horaObj As Object, Optional ByVal fallback As String = "Sin Fecha") As String
        If fechaObj Is Nothing OrElse IsDBNull(fechaObj) Then Return fallback
        Dim fDate As DateTime
        If TypeOf fechaObj Is DateTime Then
            fDate = DirectCast(fechaObj, DateTime)
        Else
            Dim fStr As String = fechaObj.ToString().Trim()
            If String.IsNullOrEmpty(fStr) OrElse Not Utilitarios.TryParseFechaExactaSeguro(fStr, fDate) Then Return fallback
        End If

        Dim hSpan As TimeSpan
        If Utilitarios.TryParseHoraSegura(horaObj, hSpan) Then
            Return fDate.ToString("dd-MM-yyyy", Globalization.CultureInfo.InvariantCulture) & " " & New DateTime(2000, 1, 1).Add(hSpan).ToString("HH:mm", Globalization.CultureInfo.InvariantCulture)
        End If
        Return fDate.ToString("dd-MM-yyyy", Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Sub FrmDetalleOt_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.SuspendLayout()
        Dim OT As New OT
        Dim formato As New FormatoGrillas()
        Utilitarios.AplicarTemaModerno(Me)
        If _toolTipDetalle Is Nothing Then
            _toolTipDetalle = New ToolTip()
        End If
        _toolTipDetalle.SetToolTip(btnEditarOt, "Abrir y modificar esta orden de trabajo")
        _toolTipDetalle.SetToolTip(btnCerrar, "Cerrar ventana de detalle (Esc)")

        Using DST_ORDEN_TRABAJO As New DataSet(),
              DST_PERSONAL_OT As New DataSet(),
              DST_INSUMOS_OT As New DataSet(),
              DST_OT_EXTERNA As New DataSet()
            Try
                grillaPersonalDetalleOt.SuspendLayout()
                grillaInsumosOt.SuspendLayout()
                GrillaOtExternasDetalle.SuspendLayout()

                If Not String.IsNullOrWhiteSpace(num_ot) Then
                    num_ot = num_ot.Trim()
                    OT.CrgOrdenTrabajo(num_ot, DST_ORDEN_TRABAJO)
                ElseIf FrmInfOT.grillaInfOt.CurrentRow IsNot Nothing AndAlso Not FrmInfOT.grillaInfOt.CurrentRow.IsNewRow Then
                    With FrmInfOT.grillaInfOt
                        Dim otCellVal As Object = .Rows(.CurrentRow.Index).Cells(0).Value
                        Dim otBuscada As String = If(otCellVal Is Nothing OrElse IsDBNull(otCellVal), String.Empty, otCellVal.ToString().Trim())
                        If Not String.IsNullOrEmpty(otBuscada) Then
                            num_ot = otBuscada
                            OT.CrgOrdenTrabajo(otBuscada, DST_ORDEN_TRABAJO)
                        End If
                    End With
                End If

                If DST_ORDEN_TRABAJO.Tables.Count > 0 AndAlso DST_ORDEN_TRABAJO.Tables(0).Rows.Count > 0 Then
                    Dim row0 As DataRow = DST_ORDEN_TRABAJO.Tables(0).Rows(0)
                    lblNumOt.Text = If(IsDBNull(row0("num_ot")), "", row0("num_ot").ToString())
                    lblFechaRecepcion.Text = FormatearFechaHora(row0("fecha_recepcion"), row0("hora_recepcion"))
                    lblFechaInicio.Text = FormatearFechaHora(row0("fecha_inicio_ot"), row0("hora_inicio_ot"))
                    lblDetencion.Text = If(IsDBNull(row0("detencion")), "", row0("detencion").ToString())
                    lblTipoDet.Text = If(IsDBNull(row0("desc_intervencion")), "", row0("desc_intervencion").ToString())
                    lblTipoFalla.Text = If(IsDBNull(row0("desc_tipo_falla")), "", row0("desc_tipo_falla").ToString())
                    lblSintomaFalla.Text = If(IsDBNull(row0("desc_sintoma")), "", row0("desc_sintoma").ToString())
                    lblRecibidoPor.Text = If(IsDBNull(row0("per_recepcion")), "", row0("per_recepcion").ToString())
                    lblSolicitadoPor.Text = If(IsDBNull(row0("per_solicita")), "", row0("per_solicita").ToString())
                    lblDescBreve.Text = If(IsDBNull(row0("desc_breve")), "", row0("desc_breve").ToString())
                    lblEstadoOt.Text = If(IsDBNull(row0("estado")), "", row0("estado").ToString())

                    lblFechaTermino.Text = FormatearFechaHora(row0("fecha_fin_ot"), row0("hora_fin_ot"), "Sin Fecha")
                    lblFechaCierre.Text = FormatearFechaHora(row0("fecha_entrega"), row0("hora_entrega"), "Sin Fecha")

                    lblDuracion.Text = If(IsDBNull(row0("tiempo_detencion")), "", row0("tiempo_detencion").ToString())
                    lblCerradoPor.Text = If(IsDBNull(row0("per_cierre")), "", row0("per_cierre").ToString())
                    lblFalla.Text = If(IsDBNull(row0("desc_modo_falla")), "", row0("desc_modo_falla").ToString())
                    lblDescTecnica.Text = If(IsDBNull(row0("desc_tecnica")), "", row0("desc_tecnica").ToString())

                    OT.CrgPersonalOt(num_ot, DST_PERSONAL_OT)
                    OT.CrgInsumosOt(num_ot, DST_INSUMOS_OT)
                    OT.CrgOtExterna(num_ot, DST_OT_EXTERNA)

                    If DST_PERSONAL_OT.Tables.Count > 0 Then
                        Dim dtPer As DataTable = DST_PERSONAL_OT.Tables(0)
                        DST_PERSONAL_OT.Tables.Remove(dtPer)
                        grillaPersonalDetalleOt.DataSource = dtPer
                    End If
                    If DST_INSUMOS_OT.Tables.Count > 0 Then
                        Dim dtIns As DataTable = DST_INSUMOS_OT.Tables(0)
                        DST_INSUMOS_OT.Tables.Remove(dtIns)
                        grillaInsumosOt.DataSource = dtIns
                    End If
                    If DST_OT_EXTERNA.Tables.Count > 0 Then
                        Dim dtExt As DataTable = DST_OT_EXTERNA.Tables(0)
                        DST_OT_EXTERNA.Tables.Remove(dtExt)
                        GrillaOtExternasDetalle.DataSource = dtExt
                    End If

                    formato.grillasOT(grillaPersonalDetalleOt)
                    formato.grillasOT(grillaInsumosOt)
                    formato.grillasOT(GrillaOtExternasDetalle)
                    Utilitarios.AjustarColumnasGrilla(grillaPersonalDetalleOt)
                    Utilitarios.AjustarColumnasGrilla(grillaInsumosOt)
                    Utilitarios.AjustarColumnasGrilla(GrillaOtExternasDetalle)

                    If Not String.IsNullOrWhiteSpace(itemMaquinaTexto) Then
                        lblItem.Text = itemMaquinaTexto.Trim()
                    ElseIf FrmInfOT.grillaInfOt.CurrentRow IsNot Nothing AndAlso FrmInfOT.grillaInfOt.Columns.Count >= 3 Then
                        Dim c1 = FrmInfOT.grillaInfOt.Rows(FrmInfOT.grillaInfOt.CurrentRow.Index).Cells(1).Value
                        Dim c2 = FrmInfOT.grillaInfOt.Rows(FrmInfOT.grillaInfOt.CurrentRow.Index).Cells(2).Value
                        lblItem.Text = If(c1 Is Nothing OrElse IsDBNull(c1), "", c1.ToString()) & "/" & If(c2 Is Nothing OrElse IsDBNull(c2), "", c2.ToString())
                    Else
                        lblItem.Text = ""
                    End If
                Else
                    lblNumOt.Text = If(num_ot, "")
                    lblItem.Text = If(itemMaquinaTexto, "").Trim()
                End If

                Dim tieneOtCargada As Boolean = (DST_ORDEN_TRABAJO.Tables.Count > 0 AndAlso DST_ORDEN_TRABAJO.Tables(0).Rows.Count > 0)
                btnEditarOt.Enabled = tieneOtCargada AndAlso Usuario.UsuarioAutenticado AndAlso Usuario.PermisoModificarOt
            Catch ex As Exception
                RegistroErrores.MostrarYRegistrar(ex, "Detalle de OT", True, Me)
            Finally
                GrillaOtExternasDetalle.ResumeLayout(False)
                grillaInsumosOt.ResumeLayout(False)
                grillaPersonalDetalleOt.ResumeLayout(False)
                Me.ResumeLayout(True)
            End Try
        End Using
    End Sub

    Private _toolTipDetalle As ToolTip

    Private Sub FrmDetalleOt_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _toolTipDetalle IsNot Nothing Then
            _toolTipDetalle.Dispose()
            _toolTipDetalle = Nothing
        End If
    End Sub

    Private Sub btnEditarOt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEditarOt.Click
        OT.AbrirOtParaEdicion(Me, lblNumOt.Text)
    End Sub

    Private Sub btnCerrar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub

    Private Sub FrmDetalleOt_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class