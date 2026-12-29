Public Class FrmDatosTecnicosNodo
    Public id_nodo_select As String = String.Empty
    Public nodo_anterior As String = ""
    Public nodo_anterior2 As String = ""
    Public nivel As Integer = 0
    Public form_limpio As Boolean = False
    Public DST_DATOS_TECNICOS_NODO As New DataSet
    Public filtro_datos_tecnicos As New DataView
    Private ReadOnly _colaEliminaciones As New List(Of Tuple(Of Integer, Integer))()

    Public Sub LimpiarColaEliminaciones()
        _colaEliminaciones.Clear()
    End Sub

    Private Shared Function CeldaTextoSeguro(ByVal cell As DataGridViewCell) As String
        If cell Is Nothing OrElse cell.Value Is Nothing OrElse IsDBNull(cell.Value) Then Return String.Empty
        Return cell.Value.ToString().Trim()
    End Function

    Private Shared Function TienePermisoDatosTecnicosNodo() As Boolean
        Return Usuario.TienePermisoModulo(Usuario.PermisoItems)
    End Function

    Private Sub FrmDatosTecnicosNodo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not TienePermisoDatosTecnicosNodo() Then
            MessageBox.Show(Me, "No posee permisos para administrar datos técnicos por nodo.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Dim nodo As New Nodo
        Dim formato_grid As New FormatoGrillas
        Dim nodoRaiz As New TreeNode

        Try
            arbol9.BeginUpdate()
            nodoRaiz.Name = "1"
            nodoRaiz.Text = "Cambiaso Hnos. S.A.C."
            nodo.CRG_NODO_HIJO(nodoRaiz)
            arbol9.Nodes.Add(nodoRaiz)
            nivel = 3
            formato_grid.grillaDatosTecnicos(grillaDatosTecnicosNodo, nivel)
            If cmbGrupoDatoTecnico.Items.Count > 0 Then
                cmbGrupoDatoTecnico.SelectedIndex = 0
            End If
            grpFiltroDatosTecnicos.Enabled = False
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutDatosTecnicosNodo()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos por Nodo (Carga Inicial)", True, Me)
        Finally
            arbol9.EndUpdate()
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub FrmDatosTecnicosNodo_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        AjustarLayoutDatosTecnicosNodo()
    End Sub

    Private Sub FrmDatosTecnicosNodo_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Resize
        If Me.IsHandleCreated AndAlso Me.WindowState <> FormWindowState.Minimized Then
            AjustarLayoutDatosTecnicosNodo()
        End If
    End Sub

    Private Sub AjustarLayoutDatosTecnicosNodo()
        If txtBuscarArbol IsNot Nothing AndAlso arbol9 IsNot Nothing Then
            txtBuscarArbol.Width = arbol9.Width
            UiLayoutHelper.SepararVertical(txtBuscarArbol, arbol9, 6, True)
        End If

        Dim xDer As Integer = If(arbol9 IsNot Nothing, arbol9.Right + 14, 260)
        Dim wDer As Integer = Math.Max(660, Me.ClientSize.Width - xDer - 12)

        grpFiltroDatosTecnicos.Location = New Point(xDer, 26)
        grpFiltroDatosTecnicos.Width = Math.Max(grpFiltroDatosTecnicos.Width, Math.Min(wDer, cmbGrupoDatoTecnico.Right + 16))
        grpFiltroDatosTecnicos.Height = Math.Max(grpFiltroDatosTecnicos.Height, Math.Max(txtFiltroDescDatoTecnico.Bottom, cmbGrupoDatoTecnico.Bottom) + 12)
        UiLayoutHelper.AjustarTituloSobrePanel(Label1, grpFiltroDatosTecnicos, 2)

        UiLayoutHelper.ConfigurarBotonAccion(btnBuscarDatoTecnico, "Buscar", My.Resources.Resources.icono_buscar1, UiLayoutHelper.AltoBotonEstandar, ToolTip1, "Buscar datos técnicos")
        UiLayoutHelper.ConfigurarBotonAccion(btnGuardarDatos, "Guardar", My.Resources.Resources.guardar, UiLayoutHelper.AltoBotonEstandar, ToolTip3, "Guardar cambios")
        UiLayoutHelper.ConfigurarBotonAccion(btnLimpiarDatos, "Limpiar", My.Resources.Resources.clear, UiLayoutHelper.AltoBotonEstandar, ToolTip6, "Limpiar tabla")
        UiLayoutHelper.ConfigurarBotonAccion(btnExportarExcel, "XLSX", My.Resources.Resources.icono_excel1, UiLayoutHelper.AltoBotonEstandar, ToolTip7, "Exportar a Excel (.xlsx)")
        UiLayoutHelper.ConfigurarBotonAccion(btnExportarPdf, "PDF", My.Resources.Resources.icono_pdf, UiLayoutHelper.AltoBotonEstandar, ToolTip7, "Exportar a PDF Corporativo (A4)")
        UiLayoutHelper.ConfigurarBotonAccion(btnSalirDatos, "Salir", My.Resources.Resources.salir, UiLayoutHelper.AltoBotonEstandar, ToolTip2, "Cerrar ventana")

        Panel2.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        Panel2.Location = New Point(xDer, grpFiltroDatosTecnicos.Bottom + 24)
        UiLayoutHelper.DistribuirFilaBotones(Panel2, New Button() {btnBuscarDatoTecnico, btnGuardarDatos, btnLimpiarDatos, btnExportarExcel, btnExportarPdf, btnSalirDatos}, 8, 8, 8, UiLayoutHelper.AltoBotonEstandar, 10, 8, True)
        Panel2.Width = Math.Max(Panel2.Width, wDer)
        UiLayoutHelper.AjustarTituloSobrePanel(Label3, Panel2, 2)

        lblGrillaDatosTecnicos.Location = New Point(xDer, Panel2.Bottom + 10)
        grillaDatosTecnicosNodo.Location = New Point(xDer, lblGrillaDatosTecnicos.Bottom + 6)
        UiLayoutHelper.ConfigurarMicroBotonIcono(btnAgrDatosTecnicos, 28, 28, My.Resources.Resources.add, ToolTip5, "Agregar Datos Técnicos")
        UiLayoutHelper.ConfigurarMicroBotonIcono(btnEliminarDatoTecnico, 28, 28, My.Resources.Resources.eliminar, ToolTip4, "Eliminar Dato Técnico")
        Dim anchoGrilla As Integer = Math.Max(380, wDer - 38)
        grillaDatosTecnicosNodo.Size = New Size(anchoGrilla, Math.Max(140, arbol9.Bottom - grillaDatosTecnicosNodo.Top))
        btnAgrDatosTecnicos.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnEliminarDatoTecnico.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnAgrDatosTecnicos.Location = New Point(grillaDatosTecnicosNodo.Right + 8, grillaDatosTecnicosNodo.Top)
        btnEliminarDatoTecnico.Location = New Point(grillaDatosTecnicosNodo.Right + 8, btnAgrDatosTecnicos.Bottom + 6)
    End Sub

    Private Sub arbol9_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles arbol9.AfterSelect
        If arbol9.SelectedNode Is Nothing Then Exit Sub
        id_nodo_select = arbol9.SelectedNode.Name
        nodo_anterior2 = id_nodo_select
        nivel = arbol9.SelectedNode.Level
        arbol9.SelectedNode.BackColor = Utilitarios.ColorSeleccion
    End Sub

    Private Sub arbol9_BeforeSelect(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewCancelEventArgs) Handles arbol9.BeforeSelect
        Nodo.LimpiarResaltadoNodos(arbol9.Nodes)
    End Sub

    Private Sub arbol9_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles arbol9.Enter
        If form_limpio AndAlso arbol9.SelectedNode IsNot Nothing Then
            id_nodo_select = arbol9.SelectedNode.Name
            nodo_anterior2 = id_nodo_select
            arbol9.SelectedNode.BackColor = Utilitarios.ColorSeleccion
        End If
    End Sub

    Private Sub txtBuscarArbol_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBuscarArbol.KeyUp
        If e.KeyCode = Keys.Enter Then e.SuppressKeyPress = True
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol9, txtBuscarArbol, e, id_nodo_select, nodo_anterior, 2)
    End Sub

    Private Sub txtBuscarArbol_TextChanged(ByVal sender As Object, ByVal e As EventArgs) Handles txtBuscarArbol.TextChanged
        Dim nodo As New Nodo
        nodo.BuscarYSeleccionarNodoArbol(arbol9, txtBuscarArbol, Nothing, id_nodo_select, nodo_anterior, 2)
    End Sub

    Private Sub btnGuardarDatos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGuardarDatos.Click
        If Not TienePermisoDatosTecnicosNodo() Then
            MessageBox.Show(Me, "No posee permisos para guardar datos técnicos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If String.IsNullOrWhiteSpace(id_nodo_select) Then
            MessageBox.Show(Me, "Debe seleccionar un ítem del árbol antes de guardar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If grillaDatosTecnicosNodo.IsCurrentCellInEditMode Then
            grillaDatosTecnicosNodo.EndEdit()
        End If

        Dim datos_tecnicos As New DatosTecnicos
        Dim respValid As String = ""
        datos_tecnicos.ValidarIngDatosTecnicosNodo(respValid, Me)
        If Not String.IsNullOrEmpty(respValid) Then
            MessageBox.Show(Me, respValid, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        Try
            Dim cont_ing As Integer = 0
            Dim cont_upd As Integer = 0
            Dim cont_del As Integer = 0
            Dim codResp As Integer = 0
            Dim respLote As String = String.Empty
            Dim colValor As Integer = If(nivel >= 3, 4, If(nivel = 2, 5, 6))
            Dim itemsGuardar As New List(Of DatosTecnicos.LoteDatoTecnicoNodoItem)()

            If DST_DATOS_TECNICOS_NODO IsNot Nothing AndAlso DST_DATOS_TECNICOS_NODO.Tables.Count > 0 Then
                Dim dt As DataTable = DST_DATOS_TECNICOS_NODO.Tables(0)
                For i As Integer = 0 To dt.Rows.Count - 1
                    Dim dr As DataRow = dt.Rows(i)
                    If dr.RowState = DataRowState.Deleted Then Continue For
                    Dim idDtInt As Integer = 0
                    Dim idNdInt As Integer = 0
                    If Integer.TryParse(If(IsDBNull(dr(0)), String.Empty, dr(0).ToString().Trim()), idDtInt) AndAlso
                       Integer.TryParse(If(IsDBNull(dr(1)), String.Empty, dr(1).ToString().Trim()), idNdInt) AndAlso
                       idDtInt > 0 AndAlso idNdInt > 0 Then
                        Dim valObj As Object = If(dt.Columns.Count > colValor, dr(colValor), Nothing)
                        Dim valorDt As String = If(valObj Is Nothing OrElse IsDBNull(valObj), String.Empty, valObj.ToString().Trim())
                        itemsGuardar.Add(New DatosTecnicos.LoteDatoTecnicoNodoItem() With {.IdDatoTecnico = idDtInt, .IdNodo = idNdInt, .Valor = valorDt})
                    End If
                Next
            Else
                With grillaDatosTecnicosNodo
                    For i As Integer = 0 To .RowCount - 1
                        Dim row = .Rows(i)
                        If row.IsNewRow Then Continue For
                        Dim idDtInt As Integer = 0
                        Dim idNdInt As Integer = 0
                        If Integer.TryParse(CeldaTextoSeguro(row.Cells(0)), idDtInt) AndAlso
                           Integer.TryParse(CeldaTextoSeguro(row.Cells(1)), idNdInt) AndAlso
                           idDtInt > 0 AndAlso idNdInt > 0 Then
                            Dim valorDt As String = If(.Columns.Count > colValor, CeldaTextoSeguro(row.Cells(colValor)), String.Empty)
                            itemsGuardar.Add(New DatosTecnicos.LoteDatoTecnicoNodoItem() With {.IdDatoTecnico = idDtInt, .IdNodo = idNdInt, .Valor = valorDt})
                        End If
                    Next
                End With
            End If

            If itemsGuardar.Count = 0 AndAlso _colaEliminaciones.Count = 0 Then
                MessageBox.Show(Me, "No hay cambios para guardar en el nodo seleccionado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            datos_tecnicos.GuardarLoteDatosTecnicosNodo(itemsGuardar, _colaEliminaciones, Usuario.ObtenerSesionActualSegura(), cont_ing, cont_upd, cont_del, codResp, respLote)

            If codResp = 1 Then
                _colaEliminaciones.Clear()
                MessageBox.Show(Me, String.Format("Registros Ingresados: {0}{3}Registros Modificados: {1}{3}Registros Eliminados: {2}", cont_ing, cont_upd, cont_del, Environment.NewLine), "Confirmación", MessageBoxButtons.OK, MessageBoxIcon.Information)
                datos_tecnicos.LimpiarFrmDatosTecnicosNodo(Me)
            ElseIf codResp <> -1 AndAlso Not String.IsNullOrWhiteSpace(respLote) Then
                MessageBox.Show(Me, respLote, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos por Nodo (Guardar Datos)", True, Me)
        End Try
    End Sub

    Private Sub btnBuscarDatoTecnico_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarDatoTecnico.Click
        If String.IsNullOrWhiteSpace(id_nodo_select) OrElse arbol9.SelectedNode Is Nothing Then
            MessageBox.Show(Me, "Debe seleccionar un ítem del árbol antes de buscar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        Try
            Dim datos_tecnicos As New DatosTecnicos
            Dim formato_grid As New FormatoGrillas

            nivel = arbol9.SelectedNode.Level
            DST_DATOS_TECNICOS_NODO.Tables.Clear()
            datos_tecnicos.CrgDatosTecnicosNodo(id_nodo_select, nivel, DST_DATOS_TECNICOS_NODO)

            grillaDatosTecnicosNodo.SuspendLayout()
            Try
                grillaDatosTecnicosNodo.Columns.Clear()
                If DST_DATOS_TECNICOS_NODO.Tables.Count > 0 Then
                    filtro_datos_tecnicos = New DataView(DST_DATOS_TECNICOS_NODO.Tables(0))
                    grillaDatosTecnicosNodo.DataSource = filtro_datos_tecnicos
                    formato_grid.grillaDatosTecnicos(grillaDatosTecnicosNodo, nivel)
                    Utilitarios.AjustarColumnasGrilla(grillaDatosTecnicosNodo)
                    lblGrillaDatosTecnicos.Text = "Datos Técnicos Asociados a " & arbol9.SelectedNode.Text
                    grpFiltroDatosTecnicos.Enabled = True
                End If
            Finally
                grillaDatosTecnicosNodo.ResumeLayout(False)
            End Try
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos por Nodo (Buscar Dato Técnico)", True, Me)
        End Try
    End Sub

    Private Sub btnSalirDatos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalirDatos.Click
        Me.Close()
    End Sub

    Private Sub btnLimpiarDatos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLimpiarDatos.Click
        Dim datos_tecnicos As New DatosTecnicos
        datos_tecnicos.LimpiarFrmDatosTecnicosNodo(Me)
    End Sub

    Private Sub btnAgrDatosTecnicos_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAgrDatosTecnicos.Click
        If String.IsNullOrWhiteSpace(id_nodo_select) OrElse arbol9.SelectedNode Is Nothing Then
            MessageBox.Show(Me, "Seleccione un nodo del árbol y presione Buscar antes de agregar datos técnicos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        FrmBuscarDatosTecnicos.nombre_form = Me.Name
        FrmBuscarDatosTecnicos.ShowDialog(Me)
    End Sub

    Private Sub btnEliminarDatoTecnico_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnEliminarDatoTecnico.Click
        If Not TienePermisoDatosTecnicosNodo() Then
            MessageBox.Show(Me, "No posee permisos para eliminar datos técnicos.", "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        With grillaDatosTecnicosNodo
            If .CurrentRow Is Nothing OrElse .CurrentRow.IsNewRow Then
                MessageBox.Show(Me, "Debe seleccionar una fila válida antes de eliminar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
            Dim colDescIdx As Integer = If(nivel >= 3, 3, If(nivel = 2, 4, 5))
            Dim descCol As String = If(.Columns.Count > colDescIdx, CeldaTextoSeguro(.CurrentRow.Cells(colDescIdx)), String.Empty)
            If MessageBox.Show(Me, "¿Está seguro de eliminar el dato técnico '" & descCol & "'?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) = DialogResult.Yes Then
                Try
                    Dim id_dato_tecnico As Integer = 0
                    Dim id_nodo As Integer = 0
                    Integer.TryParse(CeldaTextoSeguro(.CurrentRow.Cells(0)), id_dato_tecnico)
                    Integer.TryParse(CeldaTextoSeguro(.CurrentRow.Cells(1)), id_nodo)

                    If id_dato_tecnico > 0 AndAlso id_nodo > 0 Then
                        _colaEliminaciones.Add(Tuple.Create(id_dato_tecnico, id_nodo))
                    End If
                    .Rows.Remove(.CurrentRow)
                Catch ex As Exception
                    RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos por Nodo (Eliminar Dato Técnico)", True, Me)
                End Try
            End If
        End With
    End Sub

    Private Sub AplicarFiltrosDatosTecnicos()
        If filtro_datos_tecnicos Is Nothing OrElse filtro_datos_tecnicos.Table Is Nothing Then Exit Sub
        Dim colDescIdx As Integer = If(nivel >= 3, 3, If(nivel = 2, 4, 5))
        Dim colGrupoIdx As Integer = If(nivel >= 3, 5, If(nivel = 2, 6, 7))
        If grillaDatosTecnicosNodo.Columns.Count <= Math.Max(colDescIdx, colGrupoIdx) Then Exit Sub

        Dim partes As New List(Of String)()
        Dim qDesc As String = Utilitarios.EscaparLike(txtFiltroDescDatoTecnico.Text.Trim())
        If Not String.IsNullOrEmpty(qDesc) Then
            partes.Add("[" & grillaDatosTecnicosNodo.Columns(colDescIdx).Name & "] LIKE '%" & qDesc & "%'")
        End If
        Dim qGrupo As String = Utilitarios.EscaparLike(cmbGrupoDatoTecnico.Text.Trim())
        If Not String.IsNullOrEmpty(qGrupo) AndAlso Not qGrupo.Equals("Todos", StringComparison.OrdinalIgnoreCase) Then
            partes.Add("[" & grillaDatosTecnicosNodo.Columns(colGrupoIdx).Name & "] LIKE '%" & qGrupo & "%'")
        End If

        filtro_datos_tecnicos.RowFilter = String.Join(" AND ", partes)
        grillaDatosTecnicosNodo.DataSource = filtro_datos_tecnicos
        Utilitarios.AjustarColumnasGrilla(grillaDatosTecnicosNodo)
    End Sub

    Private Sub txtFiltroDescDatoTecnico_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtFiltroDescDatoTecnico.TextChanged
        Try
            AplicarFiltrosDatosTecnicos()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos por Nodo (Filtro Descripción Dato Técnico)", True, Me)
        End Try
    End Sub

    Private Sub btnExportarExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExportarExcel.Click
        If grillaDatosTecnicosNodo.RowCount = 0 Then
            MessageBox.Show(Me, "Debe buscar datos técnicos antes de exportar a Excel.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim informes As New Informes
        Try
            Dim equipoTxt As String = If(arbol9.SelectedNode IsNot Nothing, arbol9.SelectedNode.Text, String.Empty)
            informes.expInfDatosTecnicos(grillaDatosTecnicosNodo, String.Empty, equipoTxt)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos por Nodo (Exportar Excel)", True, Me)
        End Try
    End Sub

    Private Sub btnExportarPdf_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExportarPdf.Click
        If grillaDatosTecnicosNodo.RowCount = 0 Then
            MessageBox.Show(Me, "Debe buscar datos técnicos antes de exportar a PDF.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim rutaPdf As String = Utilitarios.SolicitarRutaGuardadoPdf("Datos_Tecnicos")
        If String.IsNullOrEmpty(rutaPdf) Then Exit Sub
        Dim informes As New Informes
        Try
            Dim equipoTxt As String = If(arbol9.SelectedNode IsNot Nothing, arbol9.SelectedNode.Text, String.Empty)
            informes.expInfDatosTecnicosPDF(grillaDatosTecnicosNodo, rutaPdf, equipoTxt)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos por Nodo (Exportar PDF)", True, Me)
        End Try
    End Sub

    Private Sub cmbGrupoDatoTecnico_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbGrupoDatoTecnico.SelectedIndexChanged
        Try
            AplicarFiltrosDatosTecnicos()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Datos Técnicos por Nodo (Combo Grupo Dato Técnico)", True, Me)
        End Try
    End Sub

    Private Sub FrmDatosTecnicosNodo_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles Me.FormClosed
        If filtro_datos_tecnicos IsNot Nothing Then
            filtro_datos_tecnicos.Dispose()
        End If
        If DST_DATOS_TECNICOS_NODO IsNot Nothing Then
            DST_DATOS_TECNICOS_NODO.Dispose()
        End If
    End Sub
End Class
