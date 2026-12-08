Public Class FrmDetalleOTDia
    Public personal As String = ""
    Public fecha_inicio As DateTime = DateTime.Today.AddDays(-30)
    Public fecha_termino As DateTime = DateTime.Today
    Public opcion As Integer = 0
    Public tipo_falla As String = ""
    Public turno As String = ""
    Public fecha As DateTime = Now
    Public estado As String = ""
    Public nodo_padre As String = ""
    Private Sub FrmDetalleOTDia_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim OT As New OT
        Dim formato_grid As New FormatoGrillas

        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.SuspendLayout()
        Using DST_OT_DIA As New DataSet()
            Try
                Me.Cursor = Cursors.WaitCursor
                grillaOtDetalleDia.SuspendLayout()
                Utilitarios.AplicarTemaModerno(Me)
                OT.ConfigurarMenuContextualOt(grillaOtDetalleDia, Me, True)
                If opcion > 0 Then
                    OT.CrgDetalleResumenOt(personal, fecha_inicio, fecha_termino, opcion, tipo_falla, turno, fecha, estado, nodo_padre, DST_OT_DIA)
                End If
                If DST_OT_DIA.Tables.Count > 0 Then
                    Dim dtDia As DataTable = DST_OT_DIA.Tables(0)
                    DST_OT_DIA.Tables.Remove(dtDia)
                    grillaOtDetalleDia.DataSource = dtDia
                    formato_grid.grillasOT(grillaOtDetalleDia)
                    Utilitarios.AjustarColumnasGrilla(grillaOtDetalleDia)
                End If
                Label1.Text = "OT Recibidas En : " & fecha.ToString("dd-MM-yyyy")
            Catch ex As Exception
                RegistroErrores.MostrarYRegistrar(ex, "Detalle OT por Día", True, Me)
            Finally
                grillaOtDetalleDia.ResumeLayout(False)
                Me.Cursor = Cursors.Default
                Me.ResumeLayout(True)
            End Try
        End Using
    End Sub

    Private Sub FrmDetalleOTDia_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class