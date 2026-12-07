Public Class FrmDetalleOTPorTecnico
    Public personal As String = ""
    Public fecha_inicio As DateTime = DateTime.Today.AddDays(-30)
    Public fecha_termino As DateTime = DateTime.Today
    Public opcion As Integer = 0
    Public tipo_falla As String = ""
    Public turno As String = ""
    Public fecha As DateTime = Now
    Public estado As String = ""
    Public nodo_padre As String = ""
    Private Sub FrmDetalleOTPorTecnico_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim OT As New OT
        Dim formato_grid As New FormatoGrillas
        Dim DST_OT_TECNICOS As New DataSet

        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.SuspendLayout()
        Try
            Me.Cursor = Cursors.WaitCursor
            grillaDetalleOtTecnicos.SuspendLayout()
            Utilitarios.AplicarTemaModerno(Me)
            OT.ConfigurarMenuContextualOt(grillaDetalleOtTecnicos, Me, True)
            If opcion > 0 Then
                OT.CrgDetalleResumenOt(personal, fecha_inicio, fecha_termino, opcion, tipo_falla, turno, fecha, estado, nodo_padre, DST_OT_TECNICOS)
            End If
            If DST_OT_TECNICOS.Tables.Count > 0 Then
                grillaDetalleOtTecnicos.DataSource = DST_OT_TECNICOS.Tables(0)
                formato_grid.grillasOT(grillaDetalleOtTecnicos)
                Utilitarios.AjustarColumnasGrilla(grillaDetalleOtTecnicos)
            End If
            Label1.Text = "OT Ejecutadas de " & personal
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Detalle OT por Técnico", True, Me)
        Finally
            grillaDetalleOtTecnicos.ResumeLayout(False)
            Me.Cursor = Cursors.Default
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmDetalleOTPorTecnico_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class