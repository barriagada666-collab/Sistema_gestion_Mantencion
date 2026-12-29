Public Class FrmBuscarPlanta
    Private _txtFiltro As TextBox
    Private _vista As DataView

    Public Sub New()
        InitializeComponent()
        Me.MinimumSize = New Size(520, 380)
        Me.ClientSize = New Size(540, 400)
        Dim pnlFiltro As New Panel() With {.Dock = DockStyle.Top, .Height = 42, .Width = Me.ClientSize.Width, .Padding = New Padding(10, 8, 10, 6)}
        Dim lbl As New Label() With {.Text = "Filtrar:", .AutoSize = True, .Location = New Point(12, 12)}
        _txtFiltro = New TextBox() With {.Name = "txtFiltroBuscarPlanta", .Location = New Point(64, 9), .Width = Math.Max(160, Me.ClientSize.Width - 78), .PlaceholderText = "Código, nombre o estado de planta..."}
        AddHandler _txtFiltro.TextChanged, AddressOf AplicarFiltro
        AddHandler pnlFiltro.SizeChanged, Sub()
                                              If _txtFiltro IsNot Nothing AndAlso Not _txtFiltro.IsDisposed Then
                                                  _txtFiltro.Width = Math.Max(160, pnlFiltro.ClientSize.Width - _txtFiltro.Left - 14)
                                              End If
                                          End Sub
        pnlFiltro.Controls.AddRange(New Control() {lbl, _txtFiltro})
        grillaPlanta.Dock = DockStyle.Fill
        grillaPlanta.ReadOnly = True
        grillaPlanta.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grillaPlanta.MultiSelect = False
        grillaPlanta.RowHeadersVisible = False
        Me.Controls.Add(pnlFiltro)
        pnlFiltro.SendToBack()
        grillaPlanta.BringToFront()
    End Sub

    Private Sub AplicarFiltro(ByVal sender As Object, ByVal e As EventArgs)
        If _vista Is Nothing OrElse _vista.Table Is Nothing Then Exit Sub
        Dim q As String = Utilitarios.EscaparLike(_txtFiltro.Text.Trim())
        If String.IsNullOrEmpty(q) Then
            _vista.RowFilter = String.Empty
        Else
            Dim c0 As String = _vista.Table.Columns(0).ColumnName
            Dim c1 As String = If(_vista.Table.Columns.Count > 1, _vista.Table.Columns(1).ColumnName, c0)
            _vista.RowFilter = String.Format("CONVERT([{0}], 'System.String') LIKE '%{2}%' OR [{1}] LIKE '%{2}%'", c0, c1, q)
        End If
    End Sub

    Private Sub FrmBuscarPlanta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoItems OrElse Usuario.PermisoPersonal OrElse Usuario.PermisoNodos, "Buscar Planta", Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.SuspendLayout()
        Try
            Using DS As New DataSet()
                Dim planta As New Planta
                planta.CrgGrillaPlanta(DS)
                If DS.Tables.Count > 0 Then
                    _vista = New DataView(DS.Tables(0).Copy())
                    grillaPlanta.DataSource = _vista
                    If grillaPlanta.Columns.Contains("Activo") Then
                        grillaPlanta.Columns("Activo").Visible = False
                    End If
                    Utilitarios.AjustarColumnasGrilla(grillaPlanta)
                End If
            End Using
            Utilitarios.AplicarTemaModerno(Me)
            If _txtFiltro IsNot Nothing Then _txtFiltro.Focus()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar Planta", True, Me)
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub grillaPlanta_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaPlanta.CellDoubleClick
        If e.RowIndex < 0 OrElse grillaPlanta.Rows(e.RowIndex).IsNewRow OrElse grillaPlanta.ColumnCount < 2 Then Exit Sub
        Try
            Dim row = grillaPlanta.Rows(e.RowIndex)
            FrmPlantas.txtCodPlanta.Text = Convert.ToString(row.Cells(0).Value).Trim()
            FrmPlantas.txtNomPlanta.Text = Convert.ToString(row.Cells(1).Value).Trim()
            If grillaPlanta.Columns.Contains("Activo") AndAlso row.Cells("Activo").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("Activo").Value) Then
                FrmPlantas.SincronizarEstadoSeleccionado(Convert.ToBoolean(row.Cells("Activo").Value))
            Else
                FrmPlantas.SincronizarEstadoSeleccionado(True)
            End If
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar Planta (Grilla Planta)", True, Me)
        End Try
    End Sub

    Private Sub FrmBuscarPlanta_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub grillaPlanta_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles grillaPlanta.KeyDown
        If e.KeyCode = Keys.Enter AndAlso grillaPlanta.CurrentRow IsNot Nothing Then
            e.Handled = True
            e.SuppressKeyPress = True
            grillaPlanta_CellDoubleClick(grillaPlanta, New DataGridViewCellEventArgs(0, grillaPlanta.CurrentRow.Index))
        End If
    End Sub
End Class
