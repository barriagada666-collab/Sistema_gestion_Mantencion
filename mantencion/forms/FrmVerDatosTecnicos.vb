Public Class FrmVerDatosTecnicos
    Public DST_DATOS_TECNICOS As New DataSet
    Public id_nodo As String = String.Empty
    Public nivel As Integer = 3

    Private Sub FrmVerDatosTecnicos_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoInformes OrElse Usuario.PermisoNodos OrElse Usuario.PermisoItems, "Datos Técnicos del Equipo", Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.SuspendLayout()
        Dim datos_tecnicos As New DatosTecnicos
        Dim formato_grid As New FormatoGrillas

        Try
            grillaDatosTecnicosAsoc.SuspendLayout()
            DST_DATOS_TECNICOS.Tables.Clear()
            If Not String.IsNullOrWhiteSpace(id_nodo) Then
                datos_tecnicos.CrgDatosTecnicosNodo(id_nodo, nivel, DST_DATOS_TECNICOS)
                If DST_DATOS_TECNICOS.Tables.Count > 0 Then
                    grillaDatosTecnicosAsoc.DataSource = DST_DATOS_TECNICOS.Tables(0)
                    formato_grid.grillaDatosTecnicos(grillaDatosTecnicosAsoc, nivel)
                    Utilitarios.AjustarColumnasGrilla(grillaDatosTecnicosAsoc)
                End If
            End If
            Utilitarios.AplicarTemaModerno(Me)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Ver Datos Técnicos", True, Me)
        Finally
            grillaDatosTecnicosAsoc.ResumeLayout(False)
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmVerDatosTecnicos_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub btnExportarExcelVer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportarExcelVer.Click
        If grillaDatosTecnicosAsoc.RowCount = 0 Then
            MessageBox.Show(Me, "No hay datos técnicos visibles para exportar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Utilitarios.ExportarGrillaAExcelNativo(grillaDatosTecnicosAsoc, "Datos_Tecnicos_Equipo", "FICHA DE DATOS TÉCNICOS DE ACTIVOS", Me.Text)
    End Sub

    Private Sub btnExportarPdfVer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnExportarPdfVer.Click
        If grillaDatosTecnicosAsoc.RowCount = 0 Then
            MessageBox.Show(Me, "No hay datos técnicos visibles para exportar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim rutaPdf As String = Utilitarios.SolicitarRutaGuardadoPdf("Datos_Tecnicos_Equipo")
        If String.IsNullOrEmpty(rutaPdf) Then Exit Sub
        If ExportadorPdfCorporativo.ExportarGrillaAPdfCorporativo(grillaDatosTecnicosAsoc, rutaPdf, "FICHA DE DATOS TÉCNICOS DE ACTIVOS", Me.Text, True) Then
            If MessageBox.Show(Me, "Archivo PDF generado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                Utilitarios.AbrirDocumento(rutaPdf)
            End If
        Else
            MessageBox.Show(Me, "No fue posible generar el archivo PDF.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnCerrarVer_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCerrarVer.Click
        Me.Close()
    End Sub
End Class
