Option Strict Off
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' Visor modal unificado de detalle (drill-down) para cada KPI y tabla del Dashboard Estadístico.
''' Permite buscar, inspeccionar registros originales, abrir/editar OTs con clic derecho y exportar a XLSX o PDF.
''' </summary>
Public Class FrmDrillDownDashboard
    Inherits Form

    Private _titulo As String
    Private _subtitulo As String
    Private _dtOrigen As DataTable
    Private _dvVista As DataView
    Private _kpisResumen As IList(Of KeyValuePair(Of String, String))

    Private _pnlTop As Panel
    Private _lblTitulo As Label
    Private _lblSubtitulo As Label
    Private _txtFiltro As TextBox
    Private _lblFiltro As Label
    Private _btnXlsx As Button
    Private _btnPdf As Button
    Private _btnCerrar As Button
    Private _grilla As DataGridView
    Private _lblConteo As Label

    Public Sub New()
        Me.New("Detalle de Indicador", String.Empty, New DataTable())
    End Sub

    Public Sub New(ByVal titulo As String,
                   ByVal subtitulo As String,
                   ByVal dtOrigen As DataTable,
                   Optional ByVal kpisResumen As IList(Of KeyValuePair(Of String, String)) = Nothing)
        _titulo = If(titulo, "Detalle de Indicador")
        _subtitulo = If(subtitulo, String.Empty)
        _dtOrigen = If(dtOrigen, New DataTable())
        _kpisResumen = kpisResumen
        InicializarComponentes()
    End Sub

    Private Sub InicializarComponentes()
        Me.Text = _titulo & " — Detalle Verificable"
        Me.Size = New Size(1060, 640)
        Me.MinimumSize = New Size(820, 480)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Utilitarios.ColorFondoForm
        Me.KeyPreview = True
        Me.ShowIcon = False

        _pnlTop = New Panel() With {
            .Dock = DockStyle.Top,
            .Height = 82,
            .BackColor = Utilitarios.ColorFondoPanel,
            .Padding = New Padding(12, 8, 12, 8)
        }

        _lblTitulo = New Label() With {
            .Text = _titulo,
            .Font = New Font("Segoe UI", 12.0F, FontStyle.Bold),
            .ForeColor = Utilitarios.ColorDeepNavy,
            .Location = New Point(12, 8),
            .AutoSize = True
        }

        _lblSubtitulo = New Label() With {
            .Text = _subtitulo,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Regular),
            .ForeColor = Utilitarios.ColorPrimario,
            .Location = New Point(14, 30),
            .Size = New Size(640, 18),
            .AutoEllipsis = True,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }

        _lblFiltro = New Label() With {
            .Text = "Buscar:",
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Utilitarios.ColorTextoPrincipal,
            .Location = New Point(12, 54),
            .AutoSize = True
        }

        _txtFiltro = New TextBox() With {
            .Location = New Point(70, 51),
            .Size = New Size(320, 23),
            .Font = New Font("Segoe UI", 9.0F)
        }
        AddHandler _txtFiltro.TextChanged, AddressOf txtFiltro_TextChanged

        _btnXlsx = New Button() With {
            .Name = "btnDrillXlsx",
            .Text = "Exportar XLSX",
            .Size = New Size(134, 34),
            .Location = New Point(672, 22),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Image = New Bitmap(My.Resources.Resources.icono_excel1, New Size(16, 16)),
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        AddHandler _btnXlsx.Click, AddressOf btnXlsx_Click

        _btnPdf = New Button() With {
            .Name = "btnDrillPdf",
            .Text = "Exportar PDF",
            .Size = New Size(126, 34),
            .Location = New Point(812, 22),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Image = New Bitmap(My.Resources.Resources.icono_pdf, New Size(16, 16)),
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        AddHandler _btnPdf.Click, AddressOf btnPdf_Click

        _btnCerrar = New Button() With {
            .Name = "btnDrillCerrar",
            .Text = "Cerrar",
            .Size = New Size(96, 34),
            .Location = New Point(944, 22),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Image = New Bitmap(My.Resources.Resources.salir, New Size(16, 16)),
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .UseVisualStyleBackColor = True
        }
        AddHandler _btnCerrar.Click, Sub(s, e) Me.Close()

        _pnlTop.Controls.AddRange(New Control() {
            _lblTitulo, _lblSubtitulo, _lblFiltro, _txtFiltro, _btnXlsx, _btnPdf, _btnCerrar
        })

        _grilla = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        }

        _lblConteo = New Label() With {
            .Dock = DockStyle.Bottom,
            .Height = 26,
            .BackColor = Utilitarios.ColorFondoPanel,
            .ForeColor = Utilitarios.ColorDeepNavy,
            .Font = New Font("Segoe UI", 8.75F, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(12, 0, 12, 0)
        }

        Me.Controls.Add(_grilla)
        Me.Controls.Add(_pnlTop)
        Me.Controls.Add(_lblConteo)
        AddHandler Me.Load, AddressOf FrmDrillDownDashboard_Load
        AddHandler Me.KeyDown, AddressOf FrmDrillDownDashboard_KeyDown
        AddHandler Me.FormClosed, AddressOf FrmDrillDownDashboard_FormClosed
    End Sub

    Private Sub FrmDrillDownDashboard_Load(ByVal sender As Object, ByVal e As EventArgs)
        If Not Usuario.AutorizarModulo(Usuario.PermisoInformes OrElse Usuario.PermisoResumenOt OrElse Usuario.PermisoIngresarOt OrElse Usuario.PermisoModificarOt, _titulo, Me) Then
            Me.Close()
            Exit Sub
        End If
        _dvVista = New DataView(_dtOrigen)
        _grilla.DataSource = _dvVista
        FormatoGrillas.AplicarEstiloModerno(_grilla)
        Utilitarios.AplicarFormatoFechasEnGrilla(_grilla)
        Utilitarios.AjustarColumnasGrilla(_grilla)

        If _dtOrigen.Columns.Contains("N° OT") OrElse _dtOrigen.Columns.Contains("num_ot") Then
            OT.ConfigurarMenuContextualOt(_grilla, Me, True)
        End If

        ActualizarConteo()
        Utilitarios.AplicarTemaModerno(Me)
    End Sub

    Private Sub FrmDrillDownDashboard_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then Me.Close()
    End Sub

    Private Sub FrmDrillDownDashboard_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs)
        If _dvVista IsNot Nothing Then
            _dvVista.Dispose()
            _dvVista = Nothing
        End If
    End Sub

    Private Sub txtFiltro_TextChanged(ByVal sender As Object, ByVal e As EventArgs)
        If _dvVista Is Nothing Then Exit Sub
        Dim q As String = Utilitarios.EscaparLike(_txtFiltro.Text.Trim())
        If String.IsNullOrEmpty(q) Then
            _dvVista.RowFilter = String.Empty
        Else
            Dim partes As New List(Of String)()
            For Each dc As DataColumn In _dtOrigen.Columns
                partes.Add(String.Format("CONVERT([{0}], 'System.String') LIKE '%{1}%'", dc.ColumnName.Replace("]", "]]"), q))
            Next
            _dvVista.RowFilter = String.Join(" OR ", partes)
        End If
        ActualizarConteo()
    End Sub

    Private Sub ActualizarConteo()
        Dim visibles As Integer = If(_dvVista IsNot Nothing, _dvVista.Count, 0)
        Dim msg As String = String.Format("Registros mostrados: {0:N0} de {1:N0}", visibles, _dtOrigen.Rows.Count)
        If _dtOrigen.Columns.Contains("N° OT") Then
            msg &= "   |   Doble clic o clic derecho en fila para Visualizar / Editar OT."
        End If
        _lblConteo.Text = msg
    End Sub

    Private Sub btnXlsx_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _grilla.RowCount = 0 Then Exit Sub
        Utilitarios.ExportarGrillaAExcelNativo(_grilla, "Detalle_" & _titulo, _titulo, _subtitulo)
    End Sub

    Private Sub btnPdf_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _grilla.RowCount = 0 Then Exit Sub
        Dim rutaPdf As String = Utilitarios.SolicitarRutaGuardadoPdf("Detalle_" & _titulo)
        If String.IsNullOrEmpty(rutaPdf) Then Exit Sub
        If ExportadorPdfCorporativo.ExportarGrillaAPdfCorporativo(_grilla, rutaPdf, _titulo, _subtitulo, True, _kpisResumen) Then
            If MessageBox.Show(Me, "Archivo PDF generado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                Utilitarios.AbrirDocumento(rutaPdf)
            End If
        Else
            MessageBox.Show(Me, "No fue posible generar el documento PDF.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
End Class
