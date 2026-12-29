Public Class FrmCalendarioTurno
    Private _toolTipTurnos As ToolTip
    Private _btnCargarBd As Button
    Private _btnQuitarFila As Button
    Private _btnExportarPdf As Button

    Public Sub New()
        InitializeComponent()
        Label6.Location = New Point(622, 114)
        grpOperaciones.Location = New Point(616, 134)
        grpOperaciones.Size = New Size(394, 64)
        _btnCargarBd = New Button() With {
            .Name = "btn_cargar_turnos_bd",
            .Text = "Cargar BD",
            .Size = New Size(96, 29),
            .Location = New Point(120, 18),
            .Image = My.Resources.Resources._16__Find_,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        _btnQuitarFila = New Button() With {
            .Name = "btn_quitar_turno",
            .Text = "Quitar Fila",
            .Size = New Size(96, 29),
            .Location = New Point(222, 18),
            .Image = My.Resources.Resources._16__Delete_,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        _btnExportarPdf = New Button() With {
            .Name = "btn_exportar_pdf_turnos",
            .Text = "PDF",
            .Size = New Size(64, 29),
            .Location = New Point(324, 18),
            .Image = My.Resources.Resources.icono_pdf,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        AddHandler _btnCargarBd.Click, AddressOf btnCargarBd_Click
        AddHandler _btnQuitarFila.Click, AddressOf btnQuitarFila_Click
        AddHandler _btnExportarPdf.Click, AddressOf btnExportarPdf_Click
        grpOperaciones.Controls.AddRange(New Control() {_btnCargarBd, _btnQuitarFila, _btnExportarPdf})
    End Sub

    Private Sub btn_salir_turnos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_salir_turnos.Click
        Me.Close()
    End Sub

    Private Sub FrmCalendarioTurno_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.TienePermisoModulo(Usuario.PermisoPersonal) Then
            MessageBox.Show(Me, "No posee permisos para acceder al calendario de turnos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Dim OT As New OT
        Dim utilitario As New Utilitarios

        Try
            Utilitarios.AplicarTemaModerno(Me)
            grillaPersonalTurno.AllowUserToAddRows = False
            For Each col As DataGridViewColumn In grillaPersonalTurno.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next
            Utilitarios.InicializarRangoPorDefecto(fecha_desde_cal, fecha_hasta_cal)
            Utilitarios.InicializarRangoPorDefecto(fecha_desde, fecha_hasta)
            grpTurnosPersonal.Enabled = False
            grpOperaciones.Enabled = True
            btn_guardar_turno.Enabled = False
            btn_limpiar.Enabled = False
            btn_salir_turnos.Enabled = True
            _toolTipTurnos = New ToolTip()
            _toolTipTurnos.SetToolTip(btn_agregar_personal, "Agregar asignación de turno al calendario")
            _toolTipTurnos.SetToolTip(btn_guardar_turno, "Guardar programación de turnos en base de datos y exportar")
            _toolTipTurnos.SetToolTip(btn_limpiar, "Limpiar calendario y asignaciones")
            _toolTipTurnos.SetToolTip(btn_salir_turnos, "Cerrar ventana de calendario de turnos")
            _toolTipTurnos.SetToolTip(_btnCargarBd, "Cargar programación guardada desde base de datos")
            _toolTipTurnos.SetToolTip(_btnQuitarFila, "Quitar fila de asignación seleccionada")
            OT.autocompletar_personal(txtPersonalTurno)
            utilitario.crgComboTurnos(cmbTurno)
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmCalendarioTurno_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _toolTipTurnos IsNot Nothing Then
            _toolTipTurnos.Dispose()
            _toolTipTurnos = Nothing
        End If
    End Sub

    Private Sub btn_crear_fechas_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_crear_fechas.Click
        Dim fecha_inicio As DateTime = fecha_desde_cal.Value.Date
        Dim fecha_fin As DateTime = fecha_hasta_cal.Value.Date
        Dim formato_grid As New FormatoGrillas

        If fecha_inicio > fecha_fin Then
            MessageBox.Show(Me, "La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If (fecha_fin - fecha_inicio).TotalDays > 93 Then
            MessageBox.Show(Me, "El rango máximo permitido para el calendario de turnos es de 93 días.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        Try
            grillaCalendarioTurno.SuspendLayout()
            If grillaCalendarioTurno.ColumnCount > 0 Then
                grillaCalendarioTurno.Columns.Clear()
            End If

            Dim fecha As DateTime = fecha_inicio
            While fecha <= fecha_fin
                grillaCalendarioTurno.Columns.Add(fecha.ToString("yyyyMMdd"), fecha.ToString("dd-MM-yy"))
                fecha = fecha.AddDays(1)
            End While
            formato_grid.grillaCalendario(grillaCalendarioTurno)
            For Each col As DataGridViewColumn In grillaCalendarioTurno.Columns
                col.SortMode = DataGridViewColumnSortMode.NotSortable
            Next
            Dim tieneFechas As Boolean = (grillaCalendarioTurno.ColumnCount > 0)
            grpTurnosPersonal.Enabled = tieneFechas
            grpOperaciones.Enabled = True
            btn_guardar_turno.Enabled = tieneFechas
            btn_limpiar.Enabled = tieneFechas
            btn_salir_turnos.Enabled = True
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Calendario de Turnos (Crear Fechas)", True, Me)
        Finally
            grillaCalendarioTurno.ResumeLayout(True)
        End Try
    End Sub

    Private Sub btn_limpiar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_limpiar.Click
        Try
            If grillaCalendarioTurno.ColumnCount > 0 Then
                grillaCalendarioTurno.Columns.Clear()
            End If

            If grillaPersonalTurno.RowCount > 0 Then
                grillaPersonalTurno.Rows.Clear()
            End If

            grpTurnosPersonal.Enabled = False
            grpOperaciones.Enabled = True
            btn_guardar_turno.Enabled = False
            btn_limpiar.Enabled = False
            btn_salir_turnos.Enabled = True
            Utilitarios.InicializarRangoPorDefecto(fecha_desde_cal, fecha_hasta_cal)
            Utilitarios.InicializarRangoPorDefecto(fecha_desde, fecha_hasta)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Calendario de Turnos (Limpiar)", True, Me)
        End Try
    End Sub

    Private Sub btn_agregar_personal_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_agregar_personal.Click
        If grillaCalendarioTurno.ColumnCount = 0 Then
            MessageBox.Show(Me, "Primero genere las fechas del calendario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(txtPersonalTurno.Text) OrElse String.IsNullOrWhiteSpace(cmbTurno.Text) Then
            MessageBox.Show(Me, "Debe ingresar el técnico y seleccionar el turno.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            txtPersonalTurno.Focus()
            Exit Sub
        End If
        If fecha_desde.Value.Date > fecha_hasta.Value.Date Then
            MessageBox.Show(Me, "La fecha 'Desde' del turno no puede ser mayor que la fecha 'Hasta'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        Dim calendario_personal As New CalendarioPersonal
        Try
            calendario_personal.agregarPersonalCalendario(txtPersonalTurno.Text.Trim(), fecha_desde.Value, fecha_hasta.Value, cmbTurno.Text)
            calendario_personal.limpiarProgramacionTurno()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Calendario de Turnos (Agregar Personal)", True, Me)
        End Try
    End Sub

    Private Sub btnCargarBd_Click(ByVal sender As Object, ByVal e As EventArgs)
        If grillaCalendarioTurno.ColumnCount = 0 Then
            btn_crear_fechas_Click(sender, e)
            If grillaCalendarioTurno.ColumnCount = 0 Then Exit Sub
        End If
        Try
            Dim dt As DataTable = CalendarioPersonal.CargarAsignacionesDesdeBd(fecha_desde_cal.Value, fecha_hasta_cal.Value)
            grillaPersonalTurno.Rows.Clear()
            grillaCalendarioTurno.Rows.Clear()
            If dt.Rows.Count = 0 Then
                MessageBox.Show(Me, "No existen turnos guardados en base de datos para el rango seleccionado.", "Turnos", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            Dim cal As New CalendarioPersonal()
            For Each r As DataRow In dt.Rows
                cal.agregarPersonalCalendario(Convert.ToString(r("nombre_personal")),
                                              Utilitarios.ObtenerFechaSegura(r("fecha_desde")),
                                              Utilitarios.ObtenerFechaSegura(r("fecha_hasta")),
                                              Convert.ToString(r("turno")))
            Next
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Calendario de Turnos (Cargar BD)", True, Me)
        End Try
    End Sub

    Private Sub btnQuitarFila_Click(ByVal sender As Object, ByVal e As EventArgs)
        If grillaPersonalTurno.CurrentRow Is Nothing OrElse grillaPersonalTurno.CurrentRow.IsNewRow Then Exit Sub
        Dim idx As Integer = grillaPersonalTurno.CurrentRow.Index
        grillaPersonalTurno.Rows.RemoveAt(idx)
        If idx < grillaCalendarioTurno.Rows.Count Then
            grillaCalendarioTurno.Rows.RemoveAt(idx)
        End If
    End Sub

    Private Sub btn_guardar_turno_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_guardar_turno.Click
        If grillaPersonalTurno.RowCount = 0 OrElse grillaCalendarioTurno.ColumnCount = 0 Then
            MessageBox.Show(Me, "Debe agregar al menos una asignación de turno antes de exportar o guardar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Try
            Dim guardados As Integer = 0
            Dim persistidoEnBd As Boolean = True
            CalendarioPersonal.GuardarAsignacionesEnBd(grillaPersonalTurno, Usuario.ObtenerSesionActualSegura(), guardados, persistidoEnBd)
            Dim hojas As New List(Of KeyValuePair(Of String, DataGridView)) From {
                New KeyValuePair(Of String, DataGridView)("Asignaciones", grillaPersonalTurno),
                New KeyValuePair(Of String, DataGridView)("Calendario", grillaCalendarioTurno)
            }
            Utilitarios.ExportarGrillasAExcelNativo(hojas, "Calendario_Turnos", "PROGRAMACIÓN DE TURNOS DE PERSONAL",
                                                    String.Format("Período calendario: {0} al {1}", fecha_desde_cal.Value.ToString("dd-MM-yyyy"), fecha_hasta_cal.Value.ToString("dd-MM-yyyy")))
            If persistidoEnBd Then
                MessageBox.Show(Me, String.Format("Se guardaron {0} asignación(es) en base de datos.", guardados), "Turnos Guardados", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show(Me, "Programación exportada a Excel correctamente. La persistencia en base de datos requiere la tabla 'dbo.calendario_asignaciones_turno' en el servidor.", "Turnos Exportados", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Calendario de Turnos (Guardar)", True, Me)
        End Try
    End Sub

    Private Sub btnExportarPdf_Click(ByVal sender As Object, ByVal e As EventArgs)
        If grillaPersonalTurno.RowCount = 0 AndAlso grillaCalendarioTurno.RowCount = 0 Then
            MessageBox.Show(Me, "Debe programar turnos antes de exportar a PDF.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim rutaPdf As String = Utilitarios.SolicitarRutaGuardadoPdf("Calendario_Turnos")
        If String.IsNullOrEmpty(rutaPdf) Then Exit Sub
        Try
            Dim secciones As New List(Of KeyValuePair(Of String, DataGridView))()
            If grillaPersonalTurno.RowCount > 0 Then
                secciones.Add(New KeyValuePair(Of String, DataGridView)("Asignaciones de Turno por Personal", grillaPersonalTurno))
            End If
            If grillaCalendarioTurno.RowCount > 0 Then
                secciones.Add(New KeyValuePair(Of String, DataGridView)("Calendario Diario de Turnos", grillaCalendarioTurno))
            End If
            Dim subtitulo As String = String.Format("Período: {0} al {1}   |   Asignaciones: {2:N0}",
                                                    fecha_desde_cal.Value.ToString("dd-MM-yyyy"),
                                                    fecha_hasta_cal.Value.ToString("dd-MM-yyyy"),
                                                    grillaPersonalTurno.RowCount)
            If ExportadorPdfCorporativo.ExportarSeccionesAPdfCorporativo(secciones, rutaPdf, "PROGRAMACIÓN DE TURNOS DE PERSONAL", subtitulo, True) Then
                If MessageBox.Show(Me, "Archivo PDF generado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                    Utilitarios.AbrirDocumento(rutaPdf)
                End If
            Else
                MessageBox.Show(Me, "No fue posible generar el documento PDF del calendario.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Calendario de Turnos (Exportar PDF)", True, Me)
        End Try
    End Sub
End Class
