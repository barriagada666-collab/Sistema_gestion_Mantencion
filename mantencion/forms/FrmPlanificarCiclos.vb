Public Class FrmPlanificarCiclos

    Private Sub FrmPlanificarCiclos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            fecha_inicio_ult_ciclo.Value = FrmMp.FechaIniCiclo.Value.Date.Add(New TimeSpan(FrmMp.HrInicioCiclo.Value.Hour, FrmMp.HrInicioCiclo.Value.Minute, 0))
            fecha_fin_ult_ciclo.Value = FrmMp.fechaFinCicloMp.Value.Date.Add(New TimeSpan(FrmMp.HrFinCiclo.Value.Hour, FrmMp.HrFinCiclo.Value.Minute, 0))
            txtUltimoCiclo.Text = FrmMp.txtIdCiclo.Text
            txtFrecuenciaPlan.Text = FrmMp.txtFrecuenciaMp.Text
            txtDuracionPlan.Text = FrmMp.txtDuracionCiclo.Text
            If cmbNumCiclos.Items.Count > 0 Then cmbNumCiclos.SelectedIndex = 0

            Dim formato As New FormatoGrillas()
            FormatoGrillas.AplicarEstiloModerno(grillaVistaPrevia)
            grillaVistaPrevia.ReadOnly = True
            grillaVistaPrevia.AllowUserToAddRows = False
            grillaVistaPrevia.RowHeadersVisible = False
            Me.CancelButton = btnCancelar
            Utilitarios.AplicarTemaModerno(Me)
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub btnCrearVistaPrevia_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCrearVistaPrevia.Click
        Try
            Dim num_ciclos As Integer = 0
            Dim ciclo As Integer = 0
            Dim frecuenciaHoras As Double = 0.0R
            Dim duracionHoras As Double = 0.0R
            Dim cont_ciclos As Integer = 1

            If Not Utilitarios.TrySafeInt(cmbNumCiclos.Text, num_ciclos) OrElse num_ciclos <= 0 OrElse
               Not Utilitarios.TrySafeInt(txtUltimoCiclo.Text, ciclo) OrElse
               Not Utilitarios.TrySafeDouble(txtFrecuenciaPlan.Text, frecuenciaHoras) OrElse frecuenciaHoras <= 0.0R OrElse
               Not Utilitarios.TrySafeDouble(txtDuracionPlan.Text, duracionHoras) OrElse duracionHoras < 0.0R Then
                MsgBox("Verifique los valores numéricos de planificación (frecuencia > 0 y duración >= 0).", MsgBoxStyle.Exclamation, "Validación")
                Exit Sub
            End If

            grillaVistaPrevia.Rows.Clear()

            Dim cursorTiempo As DateTime = fecha_fin_ult_ciclo.Value
            If cursorTiempo < fecha_inicio_ult_ciclo.Value Then
                cursorTiempo = fecha_inicio_ult_ciclo.Value
            End If

            While cont_ciclos <= num_ciclos
                Dim dtIniCompleta As DateTime = cursorTiempo.AddHours(frecuenciaHoras)
                Dim dtFinCompleta As DateTime = dtIniCompleta.AddHours(duracionHoras)
                ciclo += 1
                With grillaVistaPrevia
                    .Rows.Add()
                    .Rows(.RowCount - 1).Cells(0).Value = ciclo
                    .Rows(.RowCount - 1).Cells(1).Value = dtIniCompleta.ToString("dd-MM-yyyy HH:mm")
                    .Rows(.RowCount - 1).Cells(2).Value = dtFinCompleta.ToString("dd-MM-yyyy HH:mm")
                    .Rows(.RowCount - 1).Cells(3).Value = duracionHoras.ToString("0.0")
                End With
                cursorTiempo = dtFinCompleta
                cont_ciclos += 1
            End While

            Utilitarios.AjustarColumnasGrilla(grillaVistaPrevia)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Planificar Ciclos (Vista Previa)", True, Me)
        End Try
    End Sub

    Private Sub btnCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCancelar.Click
        Me.Close()
    End Sub

    Private Sub btnCrearCiclos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnCrearCiclos.Click
        If Not Usuario.PermisoIngMp AndAlso Not Usuario.PermisoGuardarMp AndAlso Not Usuario.EsAdministrador Then
            MsgBox("No tiene permisos para crear ciclos de mantención preventiva.", MsgBoxStyle.Exclamation, "Seguridad")
            Exit Sub
        End If

        If grillaVistaPrevia.RowCount = 0 Then
            MsgBox("Debe generar primero la vista previa de ciclos.", MsgBoxStyle.Exclamation, "Validación")
            Exit Sub
        End If

        If FrmMp.grillaTareasCicloMp.RowCount = 0 Then
            MsgBox("No se pueden crear los ciclos sin tareas " & Chr(13) & "Vuelva a desplegar el último ciclo y agregue tareas", MsgBoxStyle.Exclamation, "Validación")
            Exit Sub
        End If

        Dim mant_preventiva As New MantPreventiva
        Dim dt_ini As DateTime
        Dim dt_fin As DateTime
        Dim cod_resp As Integer = 0
        Dim resp As String = ""
        Dim cultura As Globalization.CultureInfo = Globalization.CultureInfo.InvariantCulture

        Try
            Dim listaCiclos As New List(Of MantPreventiva.MpCicloPlanItem)()
            With grillaVistaPrevia
                For i = 0 To .RowCount - 1
                    If .Rows(i).IsNewRow Then Continue For
                    Dim sIni As String = If(.Rows(i).Cells(1).Value Is Nothing, String.Empty, .Rows(i).Cells(1).Value.ToString())
                    Dim sFin As String = If(.Rows(i).Cells(2).Value Is Nothing, String.Empty, .Rows(i).Cells(2).Value.ToString())
                    If Not DateTime.TryParseExact(sIni, "dd-MM-yyyy HH:mm", cultura, Globalization.DateTimeStyles.None, dt_ini) AndAlso
                       Not DateTime.TryParse(sIni, dt_ini) Then
                        MsgBox("Fecha de inicio inválida en fila " & (i + 1), MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If
                    If Not DateTime.TryParseExact(sFin, "dd-MM-yyyy HH:mm", cultura, Globalization.DateTimeStyles.None, dt_fin) AndAlso
                       Not DateTime.TryParse(sFin, dt_fin) Then
                        MsgBox("Fecha de término inválida en fila " & (i + 1), MsgBoxStyle.Exclamation, "Validación")
                        Exit Sub
                    End If

                    listaCiclos.Add(New MantPreventiva.MpCicloPlanItem() With {
                        .IdCiclo = If(grillaVistaPrevia.Rows(i).Cells(0).Value Is Nothing, "0", grillaVistaPrevia.Rows(i).Cells(0).Value.ToString()),
                        .FechaIni = dt_ini,
                        .FechaFin = dt_fin,
                        .Duracion = If(grillaVistaPrevia.Rows(i).Cells(3).Value Is Nothing, "0", grillaVistaPrevia.Rows(i).Cells(3).Value.ToString())
                    })
                Next
            End With

            Dim listaTareas As New List(Of MantPreventiva.MpTareaItem)()
            For j = 0 To FrmMp.grillaTareasCicloMp.Rows.Count - 1
                Dim tRow As DataGridViewRow = FrmMp.grillaTareasCicloMp.Rows(j)
                If tRow.IsNewRow Then Continue For
                Dim idTareaTxt As String = Utilitarios.CeldaTexto(tRow, 1)
                Dim idNodoTxt As String = Utilitarios.CeldaTexto(tRow, 2)
                If Not String.IsNullOrEmpty(idTareaTxt) AndAlso Not String.IsNullOrEmpty(idNodoTxt) Then
                    listaTareas.Add(New MantPreventiva.MpTareaItem() With {.IdTarea = idTareaTxt, .IdNodo = idNodoTxt})
                End If
            Next

            mant_preventiva.PlanificarCiclosCompleto(FrmMp.txtIdMant.Text, principal.lblUsuario.Text, listaCiclos, listaTareas, cod_resp, resp)

            If cod_resp = 1 Then
                MsgBox(If(String.IsNullOrWhiteSpace(resp), "Ciclos planificados correctamente.", resp), MsgBoxStyle.Information, "Validación")
                mant_preventiva.LimpiarFrmMp()
                Me.Close()
            ElseIf cod_resp <> -1 Then
                MsgBox(If(String.IsNullOrWhiteSpace(resp), "No fue posible crear todos los ciclos planificados.", resp), MsgBoxStyle.Critical, "Error")
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Planificar Ciclos (Crear Ciclos)", True, Me)
        End Try
    End Sub
End Class
