Public Class FrmBuscarMp
    Private _dsPrecargado As DataSet
    Private _ownerMp As FrmMp

    Public Sub InicializarResultados(ByVal dsPrecargado As DataSet, Optional ByVal ownerMp As FrmMp = Nothing)
        _dsPrecargado = dsPrecargado
        _ownerMp = ownerMp
    End Sub

    Private Sub FrmBuscarMp_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoIngMp OrElse Usuario.PermisoGuardarMp OrElse Usuario.PermisoInformes, "Buscar Mantención Preventiva", Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.SuspendLayout()
        Try
            Dim DS As DataSet = _dsPrecargado
            If DS Is Nothing Then
                DS = New DataSet
                Dim mant_prev As New MantPreventiva
                Dim targetMp As FrmMp = If(_ownerMp, FrmMp)
                Dim idNodoBusq As String = If(targetMp Is Nothing OrElse String.IsNullOrWhiteSpace(targetMp.id_nodo_select), "1", targetMp.id_nodo_select)
                Dim tipoMpBusq As String = If(targetMp Is Nothing OrElse String.IsNullOrWhiteSpace(targetMp.cmbTipoMp.Text), "Todos", targetMp.cmbTipoMp.Text)
                mant_prev.CrgMpNodo(idNodoBusq, tipoMpBusq, DS)
            End If

            If DS.Tables.Count > 0 Then
                grillaBuscarMp.DataSource = DS.Tables(0)
                Dim grillas As New FormatoGrillas
                grillas.grillasMp(grillaBuscarMp)
                Utilitarios.AjustarColumnasGrilla(grillaBuscarMp)
            End If
            Utilitarios.AplicarTemaModerno(Me)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar Mantención Preventiva", True, Me)
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub SeleccionarMpFila(ByVal rowIndex As Integer)
        If rowIndex < 0 OrElse rowIndex >= grillaBuscarMp.RowCount OrElse grillaBuscarMp.Rows(rowIndex).IsNewRow Then Exit Sub
        Try
            Dim row As DataGridViewRow = grillaBuscarMp.Rows(rowIndex)
            Dim valCell = Function(idx As Integer) As String
                              If idx < 0 OrElse idx >= row.Cells.Count OrElse row.Cells(idx).Value Is Nothing OrElse IsDBNull(row.Cells(idx).Value) Then
                                  Return String.Empty
                              End If
                              Return row.Cells(idx).Value.ToString()
                          End Function
            Dim idMpSel As String = valCell(0).Trim()
            Dim targetMp As FrmMp = If(_ownerMp, FrmMp)
            Dim idNodoPrev As String = targetMp.id_nodo_select
            Dim mp As New MantPreventiva
            mp.LimpiarFrmMp()

            Dim idNodoReal As String = mp.ObtenerIdNodoMp(idMpSel)
            If String.IsNullOrWhiteSpace(idNodoReal) Then
                idNodoReal = If(String.IsNullOrWhiteSpace(idNodoPrev), "1", idNodoPrev)
            End If

            With targetMp
                .txtIdMant.Text = idMpSel
                .txtFrecuenciaMp.Text = valCell(1)
                .txtTiempoAviso.Text = valCell(2)
                .cmbEstadoMp.Text = valCell(3)
                .cmbTipoMp.Text = valCell(5)
                .txtObsMant.Text = valCell(6)
                .id_nodo_padre = idNodoReal
                .id_nodo_select = idNodoReal
                If .arbol1.Nodes.Count > 0 Then
                    Nodo.SeleccionarNodoPorId(.arbol1, idNodoReal, .id_nodo_select)
                End If
            End With
            Me.Close()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar Mantención Preventiva (Grilla Buscar MP)", True, Me)
        End Try
    End Sub

    Private Sub grillaBuscarMp_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaBuscarMp.CellDoubleClick
        SeleccionarMpFila(e.RowIndex)
    End Sub

    Private Sub grillaBuscarMp_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles grillaBuscarMp.KeyDown
        If e.KeyCode = Keys.Enter AndAlso grillaBuscarMp.CurrentRow IsNot Nothing Then
            e.Handled = True
            e.SuppressKeyPress = True
            SeleccionarMpFila(grillaBuscarMp.CurrentRow.Index)
        End If
    End Sub

    Private Sub FrmBuscarMp_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class