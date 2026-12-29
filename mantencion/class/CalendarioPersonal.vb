Public Class CalendarioPersonal
    Private Shared ReadOnly EstiloNoche As New DataGridViewCellStyle() With {.BackColor = Utilitarios.ColorTurnoNocheFondo, .ForeColor = Utilitarios.ColorTurnoNocheTexto}
    Private Shared ReadOnly EstiloManana As New DataGridViewCellStyle() With {.BackColor = Utilitarios.ColorTurnoMananaFondo, .ForeColor = Utilitarios.ColorTurnoMananaTexto}
    Private Shared ReadOnly EstiloTarde As New DataGridViewCellStyle() With {.BackColor = Utilitarios.ColorTurnoTardeFondo, .ForeColor = Utilitarios.ColorTurnoTardeTexto}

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

            Dim minCal As DateTime = DateTime.MaxValue
            Dim maxCal As DateTime = DateTime.MinValue
            For i As Integer = 0 To .grillaCalendarioTurno.ColumnCount - 1
                Dim fCol As DateTime
                If DateTime.TryParseExact(.grillaCalendarioTurno.Columns(i).Name, "yyyyMMdd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fCol) Then
                    If fCol.Date < minCal Then minCal = fCol.Date
                    If fCol.Date > maxCal Then maxCal = fCol.Date
                End If
            Next
            If minCal <= maxCal AndAlso (fFin < minCal OrElse fIni > maxCal) Then
                MessageBox.Show("El rango seleccionado (" & fIni.ToString("dd-MM-yyyy") & " a " & fFin.ToString("dd-MM-yyyy") & ") no se superpone con ninguna columna del calendario generado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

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
                                .Rows(idxCal).Cells(i).Style = EstiloNoche
                                .Rows(idxCal).Cells(i).Value = "N"
                            ElseIf esManana Then
                                .Rows(idxCal).Cells(i).Style = EstiloManana
                                .Rows(idxCal).Cells(i).Value = "M"
                            ElseIf esTarde Then
                                .Rows(idxCal).Cells(i).Style = EstiloTarde
                                .Rows(idxCal).Cells(i).Value = "T"
                            End If
                        End If
                    End If
                Next
            End With
        End With
    End Sub

    Public Shared Sub GuardarAsignacionesEnBd(ByVal grillaAsignaciones As DataGridView, ByVal sesion As String, ByRef registrosGuardados As Integer, Optional ByRef persistidoEnBd As Boolean = True)
        registrosGuardados = 0
        persistidoEnBd = False
        If grillaAsignaciones Is Nothing OrElse grillaAsignaciones.RowCount = 0 Then Exit Sub
        If Not Usuario.UsuarioAutenticado OrElse (Not Usuario.EsAdministrador AndAlso Not Usuario.PermisoPersonal) Then
            Throw New UnauthorizedAccessException("No posee permisos para guardar turnos de personal.")
        End If

        Dim sesionLimpia As String = If(String.IsNullOrWhiteSpace(sesion), "SISTEMA", sesion.Trim())
        Using cnx As New Microsoft.Data.SqlClient.SqlConnection()
            Dim conexion As New Conexion()
            conexion.Conectar(cnx)
            Using cmdChk As New Microsoft.Data.SqlClient.SqlCommand("SELECT OBJECT_ID('dbo.calendario_asignaciones_turno','U')", cnx)
                If IsDBNull(cmdChk.ExecuteScalar()) Then
                    ' Base de datos en esquema heredado sin tabla calendario_asignaciones_turno: conservar compatibilidad sin modificar la BD
                    Exit Sub
                End If
            End Using
            persistidoEnBd = True

            Using tx = cnx.BeginTransaction()
                Try
                    For Each row As DataGridViewRow In grillaAsignaciones.Rows
                        If row.IsNewRow Then Continue For
                        Dim nombre As String = Convert.ToString(row.Cells(0).Value).Trim()
                        Dim fIni As DateTime = Utilitarios.ObtenerFechaSegura(row.Cells(1).Value).Date
                        Dim fFin As DateTime = Utilitarios.ObtenerFechaSegura(row.Cells(2).Value, fIni).Date
                        Dim turnoNom As String = Convert.ToString(row.Cells(3).Value).Trim()
                        If String.IsNullOrEmpty(nombre) OrElse String.IsNullOrEmpty(turnoNom) Then Continue For

                        Dim sql As String =
                            "IF NOT EXISTS (SELECT 1 FROM dbo.calendario_asignaciones_turno WHERE UPPER(LTRIM(RTRIM(nombre_personal))) = UPPER(@nom) AND fecha_desde = @fd AND fecha_hasta = @fh AND UPPER(LTRIM(RTRIM(turno))) = UPPER(@turno) AND activo = 1) " &
                            "BEGIN " &
                            "  DECLARE @rutEnc VARCHAR(20) = (SELECT TOP 1 LTRIM(RTRIM(rut)) FROM dbo.personal WHERE UPPER(LTRIM(RTRIM(CONCAT(nombres,' ',ap_paterno,' ',ap_materno)))) = UPPER(@nom) OR UPPER(LTRIM(RTRIM(alias))) = UPPER(@nom)); " &
                            "  INSERT INTO dbo.calendario_asignaciones_turno (rut, nombre_personal, fecha_desde, fecha_hasta, turno, usuario_registro, activo) " &
                            "  VALUES (@rutEnc, @nom, @fd, @fh, @turno, @usr, 1); " &
                            "END"
                        Using cmd As New Microsoft.Data.SqlClient.SqlCommand(sql, cnx, tx)
                            cmd.Parameters.AddWithValue("@nom", nombre)
                            Utilitarios.AgregarParametroFecha(cmd, "@fd", fIni)
                            Utilitarios.AgregarParametroFecha(cmd, "@fh", fFin)
                            cmd.Parameters.AddWithValue("@turno", turnoNom)
                            cmd.Parameters.AddWithValue("@usr", sesionLimpia)
                            cmd.ExecuteNonQuery()
                        End Using
                        registrosGuardados += 1
                    Next
                    tx.Commit()
                Catch
                    Try
                        tx.Rollback()
                    Catch
                    End Try
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Public Shared Function CargarAsignacionesDesdeBd(ByVal fechaDesde As DateTime, ByVal fechaHasta As DateTime) As DataTable
        Dim dt As New DataTable()
        Using cnx As New Microsoft.Data.SqlClient.SqlConnection()
            Dim conexion As New Conexion()
            conexion.Conectar(cnx)
            Using cmdChk As New Microsoft.Data.SqlClient.SqlCommand("SELECT OBJECT_ID('dbo.calendario_asignaciones_turno','U')", cnx)
                If IsDBNull(cmdChk.ExecuteScalar()) Then Return dt
            End Using
            Dim sql As String =
                "SELECT idasignacion, nombre_personal, fecha_desde, fecha_hasta, turno " &
                "FROM dbo.calendario_asignaciones_turno " &
                "WHERE activo = 1 AND fecha_hasta >= @fd AND fecha_desde <= @fh " &
                "ORDER BY fecha_desde, nombre_personal;"
            Using da As New Microsoft.Data.SqlClient.SqlDataAdapter(sql, cnx)
                Utilitarios.AgregarParametroFecha(da.SelectCommand, "@fd", fechaDesde.Date)
                Utilitarios.AgregarParametroFecha(da.SelectCommand, "@fh", fechaHasta.Date)
                da.Fill(dt)
            End Using
        End Using
        Return dt
    End Function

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
