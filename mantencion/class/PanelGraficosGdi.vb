Option Strict Off
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Windows.Forms

''' <summary>
''' Motor ligero de gráficos vectoriales GDI+ limpios (sin efectos 3D ni sobrecarga visual)
''' para el Dashboard Estadístico:
''' 1. OT por Estado | 2. Evolución Mensual | 3. Detenciones por Máquina
''' 4. Cumplimiento Preventivo | 5. OT por Sección | 6. Principales Causas de Falla
''' </summary>
Public Class PanelGraficosGdi
    Inherits UserControl

    Public Enum TipoGrafico
        BarrasHorizontales = 0
        ColumnasEvolucion = 1
        DonutSimple = 2
    End Enum

    Public Class SerieItem
        Public Property Etiqueta As String = String.Empty
        Public Property Valor As Double = 0.0
        Public Property ValorSecundario As Double = 0.0
        Public Property ColorSerie As Color = Color.FromArgb(2, 94, 135)
    End Class

    Private _titulo As String = "Gráfico"
    Private _subtitulo As String = String.Empty
    Private _tipo As TipoGrafico = TipoGrafico.BarrasHorizontales
    Private _sufijoValor As String = String.Empty
    Private _items As List(Of SerieItem) = New List(Of SerieItem)()
    Private _rectsHot As New List(Of KeyValuePair(Of RectangleF, SerieItem))()
    Private _tooltip As ToolTip

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
        BorderStyle = BorderStyle.FixedSingle
        MinimumSize = New Size(180, 140)
        _tooltip = New ToolTip()
    End Sub

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Titulo As String
        Get
            Return _titulo
        End Get
        Set(ByVal value As String)
            _titulo = If(value, String.Empty)
            Invalidate()
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Subtitulo As String
        Get
            Return _subtitulo
        End Get
        Set(ByVal value As String)
            _subtitulo = If(value, String.Empty)
            Invalidate()
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Tipo As TipoGrafico
        Get
            Return _tipo
        End Get
        Set(ByVal value As TipoGrafico)
            _tipo = value
            Invalidate()
        End Set
    End Property

    <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property SufijoValor As String
        Get
            Return _sufijoValor
        End Get
        Set(ByVal value As String)
            _sufijoValor = If(value, String.Empty)
            Invalidate()
        End Set
    End Property

    Public Sub CargarDesdeTabla(ByVal dt As DataTable,
                                ByVal colEtiqueta As Integer,
                                ByVal colValor As Integer,
                                ByVal tituloGrafico As String,
                                ByVal tipoGrafico As TipoGrafico,
                                Optional ByVal maxElementos As Integer = 8,
                                Optional ByVal sufijo As String = "",
                                Optional ByVal ignorarFilaTotal As Boolean = True,
                                Optional ByVal palette As Color() = Nothing)
        _titulo = tituloGrafico
        _tipo = tipoGrafico
        _sufijoValor = sufijo
        Dim nuevos As New List(Of SerieItem)()

        Dim coloresDefault As Color() = If(palette, New Color() {
            Utilitarios.ColorPrimario,
            Utilitarios.ColorSecundario,
            Color.FromArgb(22, 163, 74),
            Color.FromArgb(217, 119, 6),
            Color.FromArgb(220, 38, 38),
            Color.FromArgb(71, 85, 105),
            Color.FromArgb(14, 116, 144),
            Color.FromArgb(100, 116, 139)
        })

        If dt IsNot Nothing AndAlso dt.Columns.Count > Math.Max(colEtiqueta, colValor) Then
            Dim idxColor As Integer = 0
            For Each dr As DataRow In dt.Rows
                Dim lbl As String = Convert.ToString(dr(colEtiqueta)).Trim()
                If String.IsNullOrEmpty(lbl) Then lbl = "(Sin dato)"
                If ignorarFilaTotal AndAlso lbl.StartsWith("Total", StringComparison.OrdinalIgnoreCase) Then Continue For

                Dim val As Double = Utilitarios.SafeDouble(dr(colValor), 0.0)
                Dim colBar As Color = coloresDefault(idxColor Mod coloresDefault.Length)
                Dim low As String = lbl.ToLowerInvariant()
                If low.Contains("termin") OrElse low.Contains("cumpl") Then
                    colBar = Color.FromArgb(22, 163, 74)
                ElseIf low.Contains("vencid") OrElse low.Contains("atras") OrElse low.Contains("anul") Then
                    colBar = Color.FromArgb(220, 38, 38)
                ElseIf low.Contains("pend") Then
                    colBar = Color.FromArgb(217, 119, 6)
                ElseIf low.Contains("ejec") Then
                    colBar = Utilitarios.ColorSecundario
                End If

                nuevos.Add(New SerieItem With {
                    .Etiqueta = lbl,
                    .Valor = Math.Max(0.0, val),
                    .ColorSerie = colBar
                })
                idxColor += 1
                If nuevos.Count >= maxElementos Then Exit For
            Next
        End If

        _items = nuevos
        Invalidate()
    End Sub

    Public Sub CargarItemsDirectos(ByVal items As IList(Of SerieItem), ByVal tituloGrafico As String, ByVal tipoGrafico As TipoGrafico, Optional ByVal sufijo As String = "")
        _titulo = tituloGrafico
        _tipo = tipoGrafico
        _sufijoValor = sufijo
        _items = If(items IsNot Nothing, New List(Of SerieItem)(items), New List(Of SerieItem)())
        Invalidate()
    End Sub

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso _tooltip IsNot Nothing Then
            _tooltip.Dispose()
            _tooltip = Nothing
        End If
        MyBase.Dispose(disposing)
    End Sub

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
        _rectsHot.Clear()

        Dim area As Rectangle = ClientRectangle
        Using fTit As New Font("Segoe UI", 9.5F, FontStyle.Bold),
              fSub As New Font("Segoe UI", 7.8F, FontStyle.Regular),
              fLbl As New Font("Segoe UI", 8.0F, FontStyle.Regular),
              fVal As New Font("Segoe UI", 8.0F, FontStyle.Bold),
              brDeep As New SolidBrush(Utilitarios.ColorDeepNavy),
              brSec As New SolidBrush(Utilitarios.ColorSecundario),
              brText As New SolidBrush(Utilitarios.ColorTextoPrincipal),
              brMuted As New SolidBrush(Utilitarios.ColorTextoAtenuado),
              penGrid As New Pen(Color.FromArgb(226, 234, 236), 1.0F)

            ' Cabecera discreta superior
            Using brHead As New SolidBrush(Utilitarios.ColorFondoPanel)
                g.FillRectangle(brHead, 0, 0, area.Width, 30)
            End Using
            g.DrawLine(penGrid, 0, 30, area.Width, 30)
            g.DrawString(_titulo, fTit, brDeep, New RectangleF(10, 6, area.Width - 20, 20))

            If _items Is Nothing OrElse _items.Count = 0 Then
                Dim sfEmpty As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                g.DrawString("Sin datos en el período seleccionado", fLbl, brMuted, New RectangleF(10, 34, area.Width - 20, area.Height - 40), sfEmpty)
                Exit Sub
            End If

            Dim plotRect As New RectangleF(10, 36, Math.Max(40, area.Width - 20), Math.Max(40, area.Height - 44))
            Select Case _tipo
                Case TipoGrafico.DonutSimple
                    DibujarDonut(g, plotRect, fLbl, fVal, brDeep, brMuted)
                Case TipoGrafico.ColumnasEvolucion
                    DibujarColumnasEvolucion(g, plotRect, fLbl, fVal, penGrid, brText, brDeep)
                Case Else
                    DibujarBarrasHorizontales(g, plotRect, fLbl, fVal, penGrid, brText, brDeep)
            End Select
        End Using
    End Sub

    Private Sub DibujarDonut(ByVal g As Graphics, ByVal rect As RectangleF, ByVal fLbl As Font, ByVal fVal As Font, ByVal brDeep As Brush, ByVal brMuted As Brush)
        Dim total As Double = 0.0
        For Each it In _items
            total += it.Valor
        Next
        If total <= 0.0 Then
            Dim sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            g.DrawString("Sin registros (Total = 0)", fLbl, brMuted, rect, sf)
            Exit Sub
        End If

        Dim dia As Single = Math.Max(48.0F, Math.Min(rect.Height - 10.0F, rect.Width * 0.44F))
        Dim donutRect As New RectangleF(rect.Left + 8.0F, rect.Top + (rect.Height - dia) / 2.0F, dia, dia)
        Dim angIni As Single = -90.0F

        For Each it In _items
            If it.Valor <= 0.0 Then Continue For
            Dim sweep As Single = CSng((it.Valor / total) * 360.0)
            If sweep < 1.0F Then sweep = 1.0F
            Using br As New SolidBrush(it.ColorSerie)
                g.FillPie(br, donutRect, angIni, sweep)
            End Using
            angIni += sweep
        Next

        ' Hueco blanco central (Donut plano moderno)
        Dim innerSize As Single = dia * 0.56F
        Dim innerRect As New RectangleF(donutRect.Left + (dia - innerSize) / 2.0F, donutRect.Top + (dia - innerSize) / 2.0F, innerSize, innerSize)
        g.FillEllipse(Brushes.White, innerRect)
        Dim sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        g.DrawString(total.ToString("N0") & Environment.NewLine & "OTs", fVal, brDeep, innerRect, sfCenter)

        ' Leyenda compacta a la derecha
        Dim legX As Single = donutRect.Right + 14.0F
        Dim legW As Single = Math.Max(60.0F, rect.Right - legX - 4.0F)
        Dim rowH As Single = Math.Min(24.0F, Math.Max(16.0F, (rect.Height - 8.0F) / Math.Max(1, _items.Count)))
        Dim legY As Single = rect.Top + Math.Max(4.0F, (rect.Height - (_items.Count * rowH)) / 2.0F)
        For Each it In _items
            Using br As New SolidBrush(it.ColorSerie)
                g.FillRectangle(br, legX, legY + 3.0F, 10.0F, 10.0F)
            End Using
            Dim pct As Double = Math.Round((it.Valor / total) * 100.0, 1)
            Dim txt As String = String.Format("{0}: {1} ({2:0.0}%)", AcortarTexto(it.Etiqueta, 14), FormatearVal(it.Valor), pct)
            g.DrawString(txt, fLbl, brDeep, New RectangleF(legX + 14.0F, legY, legW - 14.0F, rowH))
            _rectsHot.Add(New KeyValuePair(Of RectangleF, SerieItem)(New RectangleF(legX, legY, legW, rowH), it))
            legY += rowH
        Next
    End Sub

    Private Sub DibujarBarrasHorizontales(ByVal g As Graphics, ByVal rect As RectangleF, ByVal fLbl As Font, ByVal fVal As Font, ByVal penGrid As Pen, ByVal brText As Brush, ByVal brDeep As Brush)
        Dim maxVal As Double = 0.0
        For Each it In _items
            If it.Valor > maxVal Then maxVal = it.Valor
        Next
        If maxVal <= 0.0 Then maxVal = 1.0

        Dim lblW As Single = Math.Min(138.0F, rect.Width * 0.42F)
        Dim valW As Single = 56.0F
        Dim barMaxW As Single = Math.Max(30.0F, rect.Width - lblW - valW - 12.0F)
        Dim n As Integer = _items.Count
        Dim rowH As Single = Math.Min(28.0F, Math.Max(17.0F, rect.Height / Math.Max(1, n)))
        Dim barH As Single = Math.Max(9.0F, rowH * 0.56F)
        Dim curY As Single = rect.Top + 2.0F

        Dim sfRight As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center, .FormatFlags = StringFormatFlags.NoWrap}
        Dim sfLeft As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center, .Trimming = StringTrimming.EllipsisCharacter, .FormatFlags = StringFormatFlags.NoWrap}

        For Each it In _items
            Dim rLbl As New RectangleF(rect.Left, curY, lblW - 4.0F, rowH)
            g.DrawString(it.Etiqueta, fLbl, brText, rLbl, sfLeft)

            Dim wBar As Single = Math.Max(2.0F, CSng((it.Valor / maxVal) * barMaxW))
            Dim yBar As Single = curY + (rowH - barH) / 2.0F
            Dim rBar As New RectangleF(rect.Left + lblW, yBar, wBar, barH)

            Using brBg As New SolidBrush(Utilitarios.ColorFondoPanel)
                g.FillRectangle(brBg, rect.Left + lblW, yBar, barMaxW, barH)
            End Using
            Using brBar As New SolidBrush(it.ColorSerie)
                g.FillRectangle(brBar, rBar)
            End Using

            Dim rVal As New RectangleF(rect.Left + lblW + barMaxW + 4.0F, curY, valW, rowH)
            g.DrawString(FormatearVal(it.Valor) & _sufijoValor, fVal, brDeep, rVal, sfRight)

            _rectsHot.Add(New KeyValuePair(Of RectangleF, SerieItem)(New RectangleF(rect.Left, curY, rect.Width, rowH), it))
            curY += rowH
        Next
    End Sub

    Private Sub DibujarColumnasEvolucion(ByVal g As Graphics, ByVal rect As RectangleF, ByVal fLbl As Font, ByVal fVal As Font, ByVal penGrid As Pen, ByVal brText As Brush, ByVal brDeep As Brush)
        Dim maxVal As Double = 0.0
        For Each it In _items
            If it.Valor > maxVal Then maxVal = it.Valor
        Next
        If maxVal <= 0.0 Then maxVal = 1.0

        Dim chartTop As Single = rect.Top + 16.0F
        Dim chartBot As Single = rect.Bottom - 22.0F
        Dim chartH As Single = Math.Max(24.0F, chartBot - chartTop)
        Dim chartLeft As Single = rect.Left + 8.0F
        Dim chartW As Single = Math.Max(40.0F, rect.Width - 16.0F)

        For stepIdx As Integer = 0 To 2
            Dim yG As Single = chartTop + (chartH * stepIdx / 2.0F)
            g.DrawLine(penGrid, chartLeft, yG, chartLeft + chartW, yG)
        Next

        Dim n As Integer = _items.Count
        Dim slotW As Single = chartW / Math.Max(1, n)
        Dim colW As Single = Math.Max(10.0F, Math.Min(36.0F, slotW * 0.6F))
        Dim sfC As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}

        Dim puntos As New List(Of PointF)(n)
        For i As Integer = 0 To n - 1
            Dim it = _items(i)
            Dim xCenter As Single = chartLeft + (i + 0.5F) * slotW
            Dim hCol As Single = Math.Max(2.0F, CSng((it.Valor / maxVal) * chartH))
            Dim yTop As Single = chartBot - hCol
            Dim rCol As New RectangleF(xCenter - colW / 2.0F, yTop, colW, hCol)

            Using brCol As New SolidBrush(Color.FromArgb(200, Utilitarios.ColorPrimario))
                g.FillRectangle(brCol, rCol)
            End Using
            puntos.Add(New PointF(xCenter, yTop))

            g.DrawString(FormatearVal(it.Valor), fVal, brDeep, New RectangleF(xCenter - slotW / 2.0F, Math.Max(rect.Top, yTop - 15.0F), slotW, 14.0F), sfC)
            Dim lblShort As String = If(it.Etiqueta.Length > 7, it.Etiqueta.Substring(it.Etiqueta.Length - 5), it.Etiqueta)
            g.DrawString(lblShort, fLbl, brText, New RectangleF(xCenter - slotW / 2.0F, chartBot + 3.0F, slotW, 18.0F), sfC)

            _rectsHot.Add(New KeyValuePair(Of RectangleF, SerieItem)(rCol, it))
        Next

        If puntos.Count >= 2 Then
            Using penTrend As New Pen(Utilitarios.ColorSecundario, 1.8F)
                g.DrawLines(penTrend, puntos.ToArray())
            End Using
            For Each pt In puntos
                g.FillEllipse(Brushes.White, pt.X - 3.0F, pt.Y - 3.0F, 6.0F, 6.0F)
                Using penDot As New Pen(Utilitarios.ColorDeepNavy, 1.5F)
                    g.DrawEllipse(penDot, pt.X - 3.0F, pt.Y - 3.0F, 6.0F, 6.0F)
                End Using
            Next
        End If
    End Sub

    Protected Overrides Sub OnMouseMove(ByVal e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        If _tooltip Is Nothing Then Exit Sub
        For Each kv In _rectsHot
            If kv.Key.Contains(e.Location) Then
                Dim msg As String = String.Format("{0}: {1}{2}", kv.Value.Etiqueta, FormatearVal(kv.Value.Valor), _sufijoValor)
                If _tooltip.GetToolTip(Me) <> msg Then
                    _tooltip.SetToolTip(Me, msg)
                End If
                Exit Sub
            End If
        Next
    End Sub

    Private Shared Function FormatearVal(ByVal v As Double) As String
        If Math.Abs(v - Math.Round(v)) < 0.001 Then Return v.ToString("N0")
        Return v.ToString("N1")
    End Function

    Private Shared Function AcortarTexto(ByVal s As String, ByVal maxLen As Integer) As String
        If String.IsNullOrEmpty(s) OrElse s.Length <= maxLen Then Return s
        Return s.Substring(0, maxLen - 1) & "…"
    End Function
End Class
