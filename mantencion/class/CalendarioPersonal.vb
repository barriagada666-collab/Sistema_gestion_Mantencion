Public Class CalendarioPersonal
    Public Sub agregarPersonalCalendario(ByVal personal As String, ByVal fecha_desde_turno As DateTime, ByVal fecha_hasta_turno As DateTime, ByVal turno As String)
        Dim fIni As DateTime = fecha_desde_turno.Date
        Dim fFin As DateTime = fecha_hasta_turno.Date
        If fIni > fFin Then Exit Sub

        ' Comparación tolerante a mayúsculas/espacios (los turnos provienen del catálogo en BD)
        Dim turnoNorm As String = If(turno, String.Empty).Trim()
        Dim esNoche As Boolean = String.Equals(turnoNorm, "Noche", StringComparison.OrdinalIgnoreCase)
        Dim esManana As Boolean = String.Equals(turnoNorm, "Mañana", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(turnoNorm, "Manana", StringComparison.OrdinalIgnoreCase)
        Dim esTarde As Boolean = String.Equals(turnoNorm, "Tarde", StringComparison.OrdinalIgnoreCase)

        With FrmCalendarioTurno
            If .grillaPersonalTurno.Columns.Count < 4 OrElse .grillaCalendarioTurno.ColumnCount = 0 Then Exit Sub

            Dim idxPers As Integer = .grillaPersonalTurno.Rows.Add()
            .grillaPersonalTurno.Rows(idxPers).Cells(0).Value = personal
            .grillaPersonalTurno.Rows(idxPers).Cells(1).Value = fIni.ToString("dd-MM-yyyy")
            .grillaPersonalTurno.Rows(idxPers).Cells(2).Value = fFin.ToString("dd-MM-yyyy")
            .grillaPersonalTurno.Rows(idxPers).Cells(3).Value = turno

            Dim idxCal As Integer = .grillaCalendarioTurno.Rows.Add()

            With .grillaCalendarioTurno
                For i As Integer = 0 To .ColumnCount - 1
                    Dim fechaCol As DateTime
                    If DateTime.TryParseExact(.Columns(i).Name, "yyyyMMdd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fechaCol) Then
                        If fechaCol.Date >= fIni AndAlso fechaCol.Date <= fFin Then
                            If esNoche Then
                                .Rows(idxCal).Cells(i).Style.BackColor = Utilitarios.ColorTurnoNocheFondo
                                .Rows(idxCal).Cells(i).Style.ForeColor = Utilitarios.ColorTurnoNocheTexto
                                .Rows(idxCal).Cells(i).Value = "N"
                            ElseIf esManana Then
                                .Rows(idxCal).Cells(i).Style.BackColor = Utilitarios.ColorTurnoMananaFondo
                                .Rows(idxCal).Cells(i).Style.ForeColor = Utilitarios.ColorTurnoMananaTexto
                                .Rows(idxCal).Cells(i).Value = "M"
                            ElseIf esTarde Then
                                .Rows(idxCal).Cells(i).Style.BackColor = Utilitarios.ColorTurnoTardeFondo
                                .Rows(idxCal).Cells(i).Style.ForeColor = Utilitarios.ColorTurnoTardeTexto
                                .Rows(idxCal).Cells(i).Value = "T"
                            End If
                        End If
                    End If
                Next
            End With
        End With
    End Sub

    Public Sub limpiarProgramacionTurno()
        With FrmCalendarioTurno
            .txtPersonalTurno.ResetText()
            Utilitarios.InicializarRangoPorDefecto(.fecha_desde, .fecha_hasta)
            If .cmbTurno.Items.Count > 0 Then
                .cmbTurno.SelectedIndex = 0
            End If
        End With
    End Sub
End Class
