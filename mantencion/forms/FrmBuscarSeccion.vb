Public Class FrmBuscarSeccion
    Private _txtFiltro As TextBox
    Private _vista As DataView

    Public Sub New()
        InitializeComponent()
        Me.MinimumSize = New Size(560, 400)
        Me.ClientSize = New Size(580, 420)
        Dim pnlFiltro As New Panel() With {.Dock = DockStyle.Top, .Height = 42, .Width = Me.ClientSize.Width, .Padding = New Padding(10, 8, 10, 6)}
        Dim lbl As New Label() With {.Text = "Filtrar:", .AutoSize = True, .Location = New Point(12, 12)}
        _txtFiltro = New TextBox() With {.Name = "txtFiltroBuscarSeccion", .Location = New Point(64, 9), .Width = Math.Max(160, Me.ClientSize.Width - 78), .PlaceholderText = "Código, sección o planta..."}
        AddHandler _txtFiltro.TextChanged, Sub() AplicarFiltro()
        AddHandler pnlFiltro.SizeChanged, Sub()
                                              If _txtFiltro IsNot Nothing AndAlso Not _txtFiltro.IsDisposed Then
                                                  _txtFiltro.Width = Math.Max(160, pnlFiltro.ClientSize.Width - _txtFiltro.Left - 14)
                                              End If
                                          End Sub
        pnlFiltro.Controls.AddRange(New Control() {lbl, _txtFiltro})
        grilla_buscar_seccion.Dock = DockStyle.Fill
        grilla_buscar_seccion.ReadOnly = True
        grilla_buscar_seccion.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grilla_buscar_seccion.MultiSelect = False
        grilla_buscar_seccion.RowHeadersVisible = False
        Me.Controls.Add(pnlFiltro)
        pnlFiltro.SendToBack()
        grilla_buscar_seccion.BringToFront()
    End Sub

    Private Sub AplicarFiltro()
        If _vista Is Nothing OrElse _vista.Table Is Nothing Then Exit Sub
        Dim q As String = Utilitarios.EscaparLike(_txtFiltro.Text.Trim())
        If String.IsNullOrEmpty(q) Then
            _vista.RowFilter = String.Empty
        Else
            Dim parts As New List(Of String)() From {
                "CONVERT([Código], 'System.String') LIKE '%" & q & "%'",
                "[Descripción] LIKE '%" & q & "%'"
            }
            If _vista.Table.Columns.Contains("Planta") Then
                parts.Add("[Planta] LIKE '%" & q & "%'")
            End If
            _vista.RowFilter = String.Join(" OR ", parts)
        End If
    End Sub

    Private Sub FrmBuscarSeccion_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoItems OrElse Usuario.PermisoPersonal OrElse Usuario.PermisoNodos, "Buscar Sección", Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.SuspendLayout()
        Dim seccion As New Seccion

        Try
            grilla_buscar_seccion.SuspendLayout()
            Using DST As New DataSet()
                seccion.crgSeccion(DST)
                If DST.Tables.Count > 0 Then
                    _vista = New DataView(DST.Tables(0).Copy())
                    grilla_buscar_seccion.DataSource = _vista
                    For Each hiddenCol In New String() {"IdCentro", "Activo"}
                        If grilla_buscar_seccion.Columns.Contains(hiddenCol) Then grilla_buscar_seccion.Columns(hiddenCol).Visible = False
                    Next
                    Utilitarios.AjustarColumnasGrilla(grilla_buscar_seccion)
                End If
            End Using
            Utilitarios.AplicarTemaModerno(Me)
            If _txtFiltro IsNot Nothing Then _txtFiltro.Focus()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar Sección", True, Me)
        Finally
            grilla_buscar_seccion.ResumeLayout(False)
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub grilla_buscar_seccion_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grilla_buscar_seccion.CellDoubleClick
        If e.RowIndex < 0 OrElse grilla_buscar_seccion.Rows(e.RowIndex).IsNewRow OrElse grilla_buscar_seccion.ColumnCount < 2 Then Exit Sub
        Try
            Dim row As DataGridViewRow = grilla_buscar_seccion.Rows(e.RowIndex)
            With FrmSeccion
                .txtCodSeccion.Text = Convert.ToString(row.Cells(0).Value).Trim()
                .txtDescSeccion.Text = Convert.ToString(row.Cells(1).Value).Trim()
                Dim idC As Integer = If(grilla_buscar_seccion.Columns.Contains("IdCentro"), Utilitarios.SafeInt(row.Cells("IdCentro").Value, 0), 0)
                Dim act As Boolean = If(grilla_buscar_seccion.Columns.Contains("Activo") AndAlso Not IsDBNull(row.Cells("Activo").Value), Convert.ToBoolean(row.Cells("Activo").Value), True)
                .SincronizarSeleccionDetalle(idC, act)
            End With
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Buscar Sección", True, Me)
        End Try
    End Sub

    Private Sub FrmBuscarSeccion_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub grilla_buscar_seccion_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles grilla_buscar_seccion.KeyDown
        If e.KeyCode = Keys.Enter AndAlso grilla_buscar_seccion.CurrentRow IsNot Nothing Then
            e.Handled = True
            e.SuppressKeyPress = True
            grilla_buscar_seccion_CellDoubleClick(grilla_buscar_seccion, New DataGridViewCellEventArgs(0, grilla_buscar_seccion.CurrentRow.Index))
        End If
    End Sub
End Class
