Option Strict Off
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports ClosedXML.Excel

''' <summary>
''' Generador corporativo unificado de libros Excel genuinos (.XLSX / OpenXML) mediante ClosedXML,
''' 100% libre de dependencias COM de Microsoft Office.
''' Implementa logotipo Cambiaso Hnos. S.A.C., tablas estructuradas con autofiltro, paneles congelados,
''' fórmulas nativas verificadas (SUM/COUNTA/AVERAGE), fechas ISO tipadas y configuración de impresión A4.
''' </summary>
Public NotInheritable Class ExportadorXlsxCorporativo

    Private Sub New()
    End Sub

    Public Class HojaXlsxSpec
        Public Property NombreHoja As String = "Informe"
        Public Property TituloSeccion As String = String.Empty
        Public Property Tabla As DataTable
        Public Property Grilla As DataGridView
        Public Property FechaDesde As DateTime? = Nothing
        Public Property FechaHasta As DateTime? = Nothing
        Public Property IncluirFilaTotales As Boolean = True
        Public Property TamanoFuente As Double = 10.0
        Public Property EsCalendarioTurnos As Boolean = False
    End Class

    Private Shared ReadOnly _azulPrimario As XLColor = XLColor.FromArgb(2, 94, 135)
    Private Shared ReadOnly _azulSecundario As XLColor = XLColor.FromArgb(1, 145, 179)
    Private Shared ReadOnly _azulOscuro As XLColor = XLColor.FromArgb(15, 45, 68)
    Private Shared ReadOnly _filaAlterna As XLColor = XLColor.FromArgb(234, 243, 245)
    Private Shared ReadOnly _fondoHeader As XLColor = XLColor.FromArgb(242, 246, 246)
    Private Shared ReadOnly _fondoTotal As XLColor = XLColor.FromArgb(221, 231, 232)
    Private Shared ReadOnly _bordeSuave As XLColor = XLColor.FromArgb(160, 197, 207)

    Private Shared Function NormalizarRutaXlsx(ByVal ruta As String) As String
        If String.IsNullOrWhiteSpace(ruta) Then Return String.Empty
        Dim ext As String = Path.GetExtension(ruta)
        If Not String.Equals(ext, ".xlsx", StringComparison.OrdinalIgnoreCase) Then
            Return Path.ChangeExtension(ruta, ".xlsx")
        End If
        Return ruta
    End Function

    Friend Shared Function SanitizarNombreHoja(ByVal nombre As String, ByVal usados As HashSet(Of String)) As String
        Dim limpio As String = If(String.IsNullOrWhiteSpace(nombre), "Hoja", nombre)
        For Each bad As Char In New Char() {"\"c, "/"c, "?"c, "*"c, "["c, "]"c, ":"c}
            limpio = limpio.Replace(bad, " "c)
        Next
        limpio = limpio.Trim()
        If String.IsNullOrEmpty(limpio) Then limpio = "Hoja"
        If limpio.Length > 31 Then limpio = limpio.Substring(0, 31).Trim()
        Dim candidato As String = limpio
        Dim idx As Integer = 2
        While usados.Contains(candidato)
            Dim sufijo As String = "_" & idx.ToString()
            Dim baseLen As Integer = Math.Max(1, Math.Min(31 - sufijo.Length, limpio.Length))
            candidato = limpio.Substring(0, baseLen).Trim() & sufijo
            idx += 1
        End While
        usados.Add(candidato)
        Return candidato
    End Function

    Private Shared Function GuardarLibroAtomico(ByVal wb As XLWorkbook, ByVal rutaDestino As String) As Boolean
        If wb Is Nothing OrElse String.IsNullOrWhiteSpace(rutaDestino) Then Return False
        Dim rutaFinal As String = NormalizarRutaXlsx(rutaDestino)
        Dim dirDestino As String = Path.GetDirectoryName(rutaFinal)
        If Not String.IsNullOrWhiteSpace(dirDestino) AndAlso Not Directory.Exists(dirDestino) Then
            Directory.CreateDirectory(dirDestino)
        End If
        Dim rutaTemp As String = Path.Combine(
            If(String.IsNullOrWhiteSpace(dirDestino), Path.GetTempPath(), dirDestino),
            Path.GetFileNameWithoutExtension(rutaFinal) & ".~tmp_" & Guid.NewGuid().ToString("N").Substring(0, 8) & ".xlsx")
        Try
            wb.SaveAs(rutaTemp)
            File.Move(rutaTemp, rutaFinal, True)
            Return File.Exists(rutaFinal) AndAlso New FileInfo(rutaFinal).Length > 0
        Finally
            Try
                If File.Exists(rutaTemp) Then File.Delete(rutaTemp)
            Catch
            End Try
        End Try
    End Function

    Private Shared Function ObtenerUsuarioTexto() As String
        Dim u As String = Usuario.NombreUsuarioActual
        If String.IsNullOrWhiteSpace(u) Then u = Environment.UserName
        If String.IsNullOrWhiteSpace(u) Then u = "Sistema"
        Return u.Trim()
    End Function

    Friend Shared Sub AgregarCabeceraCorporativa(ByVal ws As IXLWorksheet,
                                                ByVal titulo As String,
                                                ByVal subtitulo As String,
                                                ByVal totalCols As Integer,
                                                Optional ByVal fuente As String = "Segoe UI",
                                                Optional ByVal filasCabecera As Integer = 5)
        Dim colsBanner As Integer = Math.Max(4, totalCols)
        Dim colTextoIni As Integer = If(colsBanner >= 4, 3, 2)

        Dim logoBytes As Byte() = ExportadorPdfCorporativo.ObtenerLogoPngBytes()
        If logoBytes IsNot Nothing AndAlso logoBytes.Length > 0 Then
            Using ms As New MemoryStream(logoBytes, False)
                Using bmpTmp As New Bitmap(ms)
                    Dim maxH As Double = 42.0
                    Dim ratio As Double = If(bmpTmp.Height > 0, bmpTmp.Width / CDbl(bmpTmp.Height), 2.6)
                    Dim wPx As Integer = Math.Max(42, Math.Min(140, CInt(Math.Round(maxH * ratio))))
                    ms.Position = 0
                    Dim pic = ws.AddPicture(ms)
                    pic.MoveTo(ws.Cell(1, 1), New Point(4, 4))
                    pic.WithSize(wPx, CInt(maxH))
                End Using
            End Using
        End If

        For r As Integer = 1 To 4
            Dim rngBg = ws.Range(r, 1, r, colsBanner)
            rngBg.Style.Fill.BackgroundColor = _fondoHeader
            rngBg.Style.Font.FontName = fuente
        Next

        ws.Cell(1, colTextoIni).Value = "CAMBIASO HNOS. S.A.C. — DEPARTAMENTO DE MANTENCIÓN INDUSTRIAL"
        ws.Range(1, colTextoIni, 1, colsBanner).Merge()
        With ws.Cell(1, colTextoIni).Style
            .Font.Bold = True
            .Font.FontSize = 11
            .Font.FontColor = _azulPrimario
            .Alignment.Vertical = XLAlignmentVerticalValues.Center
        End With

        ws.Cell(2, colTextoIni).Value = If(titulo, "INFORME DE MANTENCIÓN")
        ws.Range(2, colTextoIni, 2, colsBanner).Merge()
        With ws.Cell(2, colTextoIni).Style
            .Font.Bold = True
            .Font.FontSize = 13
            .Font.FontColor = _azulOscuro
            .Alignment.Vertical = XLAlignmentVerticalValues.Center
        End With

        Dim metaPeriodo As String = If(String.IsNullOrWhiteSpace(subtitulo), "Reporte corporativo de gestión", subtitulo.Trim())
        ws.Cell(3, colTextoIni).Value = metaPeriodo
        ws.Range(3, colTextoIni, 3, colsBanner).Merge()
        With ws.Cell(3, colTextoIni).Style
            .Font.Italic = True
            .Font.FontSize = 9.5
            .Font.FontColor = XLColor.FromArgb(71, 85, 105)
            .Alignment.Vertical = XLAlignmentVerticalValues.Center
        End With

        ws.Cell(4, colTextoIni).Value = String.Format("Generado el: {0}   |   Usuario: {1}   |   Formato: XLSX / A4",
                                                      DateTime.Now.ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture),
                                                      ObtenerUsuarioTexto())
        ws.Range(4, colTextoIni, 4, colsBanner).Merge()
        With ws.Cell(4, colTextoIni).Style
            .Font.FontSize = 9
            .Font.FontColor = XLColor.FromArgb(71, 85, 105)
            .Alignment.Vertical = XLAlignmentVerticalValues.Center
        End With

        ws.Range(4, 1, 4, colsBanner).Style.Border.BottomBorder = XLBorderStyleValues.Medium
        ws.Range(4, 1, 4, colsBanner).Style.Border.BottomBorderColor = _azulPrimario

        ws.Row(1).Height = 20
        ws.Row(2).Height = 22
        ws.Row(3).Height = 18
        ws.Row(4).Height = 18
        If filasCabecera >= 5 Then ws.Row(5).Height = 8
    End Sub

    Friend Shared Sub ConfigurarImpresionA4(ByVal ws As IXLWorksheet,
                                            ByVal ultimaCol As Integer,
                                            ByVal ultimaFila As Integer,
                                            ByVal filaRepetirFin As Integer,
                                            Optional ByVal horizontal As Boolean = True,
                                            Optional ByVal colsRepetirFin As Integer = 0)
        Dim letraFin As String = Utilitarios.ObtenerLetraColumnaExcel(Math.Max(1, ultimaCol))
        ws.PageSetup.PaperSize = XLPaperSize.A4Paper
        ws.PageSetup.PageOrientation = If(horizontal, XLPageOrientation.Landscape, XLPageOrientation.Portrait)
        ws.PageSetup.Margins.Top = 0.4
        ws.PageSetup.Margins.Bottom = 0.4
        ws.PageSetup.Margins.Left = 0.25
        ws.PageSetup.Margins.Right = 0.25
        ws.PageSetup.Margins.Header = 0.2
        ws.PageSetup.Margins.Footer = 0.2
        ws.PageSetup.FitToPages(1, 0)
        If filaRepetirFin >= 1 Then
            ws.PageSetup.SetRowsToRepeatAtTop(1, filaRepetirFin)
        End If
        If colsRepetirFin >= 1 Then
            ws.PageSetup.SetColumnsToRepeatAtLeft(1, colsRepetirFin)
        End If
        ws.PageSetup.PrintAreas.Clear()
        ws.PageSetup.PrintAreas.Add("A1:" & letraFin & Math.Max(1, ultimaFila).ToString())
        ws.PageSetup.Footer.Left.AddText("Cambiaso Hnos. S.A.C. — Departamento de Mantención")
        ws.PageSetup.Footer.Right.AddText(XLHFPredefinedText.PageNumber)
        ws.PageSetup.Footer.Right.AddText(" de ")
        ws.PageSetup.Footer.Right.AddText(XLHFPredefinedText.NumberOfPages)
    End Sub

    Friend Shared Function EscribirCeldaTipada(ByVal cell As IXLCell,
                                              ByVal valor As Object,
                                              ByVal colNombre As String,
                                              ByVal colEsFechaHora As Boolean,
                                              Optional ByVal intentarNumeroTextoMetricas As Boolean = False) As Boolean
        Dim dt As DateTime
        Dim th As Boolean = False
        If Utilitarios.TryParseFechaParaExportExcel(valor, dt, th) Then
            cell.Value = dt
            Dim usarHora As Boolean = colEsFechaHora OrElse th
            cell.Style.DateFormat.Format = If(usarHora, "dd-mm-yyyy hh:mm", "dd-mm-yyyy")
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
            Return True
        End If

        If Utilitarios.EsValorNumericoRealParaExcel(valor) Then
            Dim dVal As Double = Convert.ToDouble(valor, CultureInfo.InvariantCulture)
            If Double.IsNaN(dVal) OrElse Double.IsInfinity(dVal) Then dVal = 0.0
            cell.Value = dVal
            Dim esEntero As Boolean = (TypeOf valor Is Byte OrElse TypeOf valor Is SByte OrElse
                                       TypeOf valor Is Int16 OrElse TypeOf valor Is UInt16 OrElse
                                       TypeOf valor Is Int32 OrElse TypeOf valor Is UInt32 OrElse
                                       TypeOf valor Is Int64 OrElse TypeOf valor Is UInt64 OrElse
                                       Math.Abs(dVal - Math.Round(dVal)) < 0.00001)
            Dim cLower As String = If(colNombre, "").Trim().ToLowerInvariant()
            If cLower.Equals("n°ot") OrElse cLower.Equals("n_ot") OrElse cLower.StartsWith("id ") Then
                cell.Style.NumberFormat.Format = "0"
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
            Else
                cell.Style.NumberFormat.Format = If(esEntero, "#,##0", "#,##0.00")
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
            End If
            Return False
        End If

        If intentarNumeroTextoMetricas AndAlso valor IsNot Nothing AndAlso Not IsDBNull(valor) Then
            Dim dParsed As Double
            If ExportadorPdfCorporativo.IntentarParseNumero(valor, dParsed) Then
                cell.Value = dParsed
                Dim esEnt As Boolean = (Math.Abs(dParsed - Math.Round(dParsed)) < 0.00001)
                cell.Style.NumberFormat.Format = If(esEnt, "#,##0", "#,##0.00")
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
                Return False
            End If
        End If

        Dim textoSeguro As String = Convert.ToString(Utilitarios.SanitizarValorExcel(valor))
        cell.Value = textoSeguro
        Return False
    End Function

    Private Shared Sub AplicarColorTurnoOEstado(ByVal cell As IXLCell, ByVal texto As String, ByVal colNombre As String, ByVal esCalTurnos As Boolean)
        If String.IsNullOrWhiteSpace(texto) Then Exit Sub
        Dim t As String = texto.Trim()
        If esCalTurnos Then
            Select Case t.ToUpperInvariant()
                Case "M"
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(219, 234, 254)
                    cell.Style.Font.FontColor = XLColor.FromArgb(30, 58, 138)
                    cell.Style.Font.Bold = True
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                Case "T"
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 252, 231)
                    cell.Style.Font.FontColor = XLColor.FromArgb(22, 101, 52)
                    cell.Style.Font.Bold = True
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                Case "N"
                    cell.Style.Fill.BackgroundColor = XLColor.FromArgb(224, 231, 255)
                    cell.Style.Font.FontColor = XLColor.FromArgb(49, 46, 129)
                    cell.Style.Font.Bold = True
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
            End Select
            Exit Sub
        End If
        Dim cLower As String = If(colNombre, "").Trim().ToLowerInvariant()
        If cLower.Contains("estado") Then
            Dim u As String = t.ToUpperInvariant()
            If u.Contains("TERMIN") OrElse u.Contains("ATENDID") OrElse u.Contains("CUMPLID") OrElse u = "ACTIVO" OrElse u = "ACTIVA" Then
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(220, 252, 231)
                cell.Style.Font.FontColor = XLColor.FromArgb(22, 101, 52)
                cell.Style.Font.Bold = True
            ElseIf u.Contains("ATRAS") OrElse u.Contains("VENCID") OrElse u.Contains("ANUL") Then
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(254, 226, 226)
                cell.Style.Font.FontColor = XLColor.FromArgb(153, 27, 27)
                cell.Style.Font.Bold = True
            ElseIf u.Contains("EJEC") OrElse u.Contains("PROCESO") OrElse u.Contains("ABIERT") Then
                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(224, 242, 254)
                cell.Style.Font.FontColor = XLColor.FromArgb(7, 89, 133)
                cell.Style.Font.Bold = True
            End If
        End If
    End Sub

    Private Shared Function ObtenerColumnasVisibles(ByVal g As DataGridView) As List(Of DataGridViewColumn)
        Dim cols As New List(Of DataGridViewColumn)()
        If g Is Nothing Then Return cols
        For Each col As DataGridViewColumn In g.Columns
            If col Is Nothing OrElse Not col.Visible Then Continue For
            If TypeOf col Is DataGridViewCheckBoxColumn AndAlso
               (String.Equals(col.Name, "colSelGantt", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(col.HeaderText, "Sel", StringComparison.OrdinalIgnoreCase)) Then
                Continue For
            End If
            cols.Add(col)
        Next
        cols.Sort(Function(a, b) a.DisplayIndex.CompareTo(b.DisplayIndex))
        Return cols
    End Function

    ''' <summary>
    ''' Construye un informe de Órdenes de Trabajo (InfOT) en OpenXML .XLSX conservando exactamente las medidas,
    ''' alineaciones, Arial 12 pt, altura >= 33 pt y área de impresión de la plantilla oficial ("verde -> azul"),
    ''' con logotipo Cambiaso, filtros estructurados y fórmulas verificadas de totales y promedios.
    ''' </summary>
    Public Shared Function ExportarInfOtXlsx(ByVal grilla As DataGridView,
                                             ByVal fechaInicio As DateTime,
                                             ByVal fechaFin As DateTime,
                                             ByVal planta As String,
                                             ByVal rutaSalida As String,
                                             Optional ByVal silencioso As Boolean = False) As Boolean
        If grilla Is Nothing OrElse grilla.RowCount = 0 OrElse String.IsNullOrWhiteSpace(rutaSalida) Then Return False
        Dim anchosInfOt() As Double = {9, 30, 30, 20, 20, 12, 12, 60, 18, 18, 18, 18, 18, 18, 18}
        Dim headersDefecto() As String = {
            "N°OT", "Sección", "Item", "Fecha / Hora Inicio", "Fecha / Hora Fin",
            "Tiempo Det. (Hrs)", "Detención", "Descripción Breve", "Tipo Trabajo",
            "Solicitado Por", "Recibido Por", "Cerrada Por",
            "Maquinista / Personal 1", "Maquinista / Personal 2", "Maquinista / Personal 3"
        }

        Try
            Using wb As New XLWorkbook()
                Dim ws = wb.Worksheets.Add("Informe OT")
                ws.Style.Font.FontName = "Arial"
                ws.Style.Font.FontSize = 12

                ' Logotipo corporativo en cabecera azul A1:O8
                Dim logoBytes As Byte() = ExportadorPdfCorporativo.ObtenerLogoPngBytes()
                If logoBytes IsNot Nothing AndAlso logoBytes.Length > 0 Then
                    Using ms As New MemoryStream(logoBytes, False)
                        Using bmpTmp As New Bitmap(ms)
                            Dim maxH As Double = 54.0
                            Dim ratio As Double = If(bmpTmp.Height > 0, bmpTmp.Width / CDbl(bmpTmp.Height), 2.6)
                            Dim wPx As Integer = Math.Max(60, Math.Min(190, CInt(Math.Round(maxH * ratio))))
                            ms.Position = 0
                            Dim pic = ws.AddPicture(ms)
                            pic.MoveTo(ws.Cell(2, 1), New Point(6, 4))
                            pic.WithSize(wPx, CInt(maxH))
                        End Using
                    End Using
                End If

                For r As Integer = 1 To 8
                    ws.Range(r, 1, r, 15).Style.Fill.BackgroundColor = _fondoHeader
                Next

                Dim tituloFull As String = "Informe Órdenes de Trabajo Departamento de Mantención"
                If Not String.IsNullOrWhiteSpace(planta) Then tituloFull &= " — " & planta.Trim()

                ws.Cell(2, 4).Value = "CAMBIASO HNOS. S.A.C. — Departamento de Mantención Industrial"
                ws.Range("D2:O2").Merge()
                With ws.Cell(2, 4).Style
                    .Font.FontName = "Arial"
                    .Font.FontSize = 12
                    .Font.Bold = True
                    .Font.FontColor = _azulPrimario
                    .Alignment.Vertical = XLAlignmentVerticalValues.Center
                End With

                ws.Cell(3, 4).Value = tituloFull
                ws.Range("D3:O3").Merge()
                With ws.Cell(3, 4).Style
                    .Font.FontName = "Arial"
                    .Font.FontSize = 14
                    .Font.Bold = True
                    .Font.FontColor = _azulOscuro
                    .Alignment.Vertical = XLAlignmentVerticalValues.Center
                End With

                ws.Cell(5, 4).Value = "Fecha Desde:"
                ws.Range("D5:E5").Merge()
                ws.Cell(5, 4).Style.Font.Bold = True
                ws.Cell(5, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
                ws.Cell(5, 6).Value = fechaInicio.Date
                ws.Cell(5, 6).Style.DateFormat.Format = "dd-mm-yyyy"
                ws.Cell(5, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                ws.Cell(5, 6).Style.Font.Bold = True
                ws.Range("D5:F5").Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                ws.Range("D5:F5").Style.Border.InsideBorder = XLBorderStyleValues.Thin

                ws.Cell(6, 4).Value = "Fecha Hasta:"
                ws.Range("D6:E6").Merge()
                ws.Cell(6, 4).Style.Font.Bold = True
                ws.Cell(6, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
                ws.Cell(6, 6).Value = fechaFin.Date
                ws.Cell(6, 6).Style.DateFormat.Format = "dd-mm-yyyy"
                ws.Cell(6, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                ws.Cell(6, 6).Style.Font.Bold = True
                ws.Range("D6:F6").Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                ws.Range("D6:F6").Style.Border.InsideBorder = XLBorderStyleValues.Thin

                ws.Cell(5, 8).Value = String.Format("Emitido: {0}   |   Usuario: {1}",
                                                    DateTime.Now.ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture),
                                                    ObtenerUsuarioTexto())
                ws.Range("H5:O5").Merge()
                ws.Cell(5, 8).Style.Font.FontSize = 10
                ws.Cell(5, 8).Style.Font.FontColor = XLColor.FromArgb(71, 85, 105)

                ws.Cell(6, 8).Value = If(String.IsNullOrWhiteSpace(planta), "Ámbito: Todas las plantas seleccionadas", "Planta / Ámbito: " & planta.Trim())
                ws.Range("H6:O6").Merge()
                ws.Cell(6, 8).Style.Font.FontSize = 10
                ws.Cell(6, 8).Style.Font.FontColor = XLColor.FromArgb(71, 85, 105)

                ws.Row(1).Height = 14
                ws.Row(2).Height = 20
                ws.Row(3).Height = 24
                ws.Row(4).Height = 10
                ws.Row(5).Height = 22
                ws.Row(6).Height = 22
                ws.Row(7).Height = 10
                ws.Row(8).Height = 8

                ' Fila 9: encabezados azul corporativo Arial 12
                Dim maxColsGrilla As Integer = Math.Min(15, grilla.ColumnCount)
                For c As Integer = 1 To 15
                    Dim hdr As String = If(c <= maxColsGrilla AndAlso Not String.IsNullOrWhiteSpace(grilla.Columns(c - 1).HeaderText),
                                           grilla.Columns(c - 1).HeaderText.Trim(),
                                           headersDefecto(c - 1))
                    Dim cellH = ws.Cell(9, c)
                    cellH.Value = hdr
                    With cellH.Style
                        .Font.FontName = "Arial"
                        .Font.FontSize = 12
                        .Font.Bold = True
                        .Font.FontColor = XLColor.White
                        .Fill.BackgroundColor = _azulPrimario
                        .Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                        .Alignment.Vertical = XLAlignmentVerticalValues.Center
                        .Alignment.WrapText = True
                        .Border.OutsideBorder = XLBorderStyleValues.Thin
                        .Border.OutsideBorderColor = _azulOscuro
                    End With
                Next
                ws.Row(9).Height = 36

                ' Filas de datos desde fila 10 con geometría exacta solicitada
                Dim filasExportar As New List(Of DataGridViewRow)(grilla.RowCount)
                For i As Integer = 0 To grilla.RowCount - 1
                    If Not grilla.Rows(i).IsNewRow Then filasExportar.Add(grilla.Rows(i))
                Next

                Dim filaActual As Integer = 10
                For Each rowG In filasExportar
                    Dim esAlt As Boolean = ((filaActual - 10) Mod 2 = 1)
                    Dim altoCalculado As Double = 33.0
                    For c As Integer = 1 To 15
                        Dim rawVal As Object = If(c <= maxColsGrilla, rowG.Cells(c - 1).Value, String.Empty)
                        Dim colHdr As String = ws.Cell(9, c).GetString()
                        Dim cell = ws.Cell(filaActual, c)
                        Dim colEsFH As Boolean = (c = 4 OrElse c = 5)
                        EscribirCeldaTipada(cell, rawVal, colHdr, colEsFH, c = 6)

                        With cell.Style
                            .Font.FontName = "Arial"
                            .Font.FontSize = 12
                            .Font.FontColor = XLColor.FromArgb(15, 23, 42)
                            .Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                            .Alignment.Vertical = XLAlignmentVerticalValues.Center
                            .Alignment.WrapText = (c = 2 OrElse c = 3 OrElse c = 8)
                            If esAlt Then .Fill.BackgroundColor = _filaAlterna
                            .Border.OutsideBorder = XLBorderStyleValues.Thin
                            .Border.OutsideBorderColor = _bordeSuave
                        End With

                        If c = 1 AndAlso TypeOf rawVal Is String AndAlso Not String.IsNullOrWhiteSpace(DirectCast(rawVal, String)) Then
                            Dim nOtNum As Long
                            If Long.TryParse(DirectCast(rawVal, String).Trim(), nOtNum) Then
                                cell.Value = nOtNum
                                cell.Style.NumberFormat.Format = "0"
                            End If
                        End If

                        If c = 2 OrElse c = 3 OrElse c = 8 Then
                            Dim sLen As Integer = cell.GetString().Length
                            Dim capLinea As Integer = If(c = 8, 52, 24)
                            Dim lineas As Integer = Math.Max(1, CInt(Math.Ceiling(sLen / CDbl(capLinea))))
                            If lineas > 2 Then
                                altoCalculado = Math.Max(altoCalculado, 18.0 + (lineas * 15.5))
                            End If
                        End If
                    Next
                    ws.Row(filaActual).Height = altoCalculado
                    filaActual += 1
                Next

                Dim filaFinDatos As Integer = filaActual - 1
                If filaFinDatos >= 10 Then
                    Dim tblOt = ws.Range(9, 1, filaFinDatos, 15).CreateTable("TablaInformeOT")
                    tblOt.Theme = XLTableTheme.None
                    tblOt.ShowAutoFilter = True
                    ws.SheetView.FreezeRows(9)

                    ' Fila verificada de totales con fórmulas Excel nativas
                    Dim filaTot As Integer = filaFinDatos + 1
                    ws.Range(filaTot, 1, filaTot, 15).Style.Fill.BackgroundColor = _fondoTotal
                    ws.Range(filaTot, 1, filaTot, 15).Style.Font.FontName = "Arial"
                    ws.Range(filaTot, 1, filaTot, 15).Style.Font.FontSize = 12
                    ws.Range(filaTot, 1, filaTot, 15).Style.Font.Bold = True
                    ws.Range(filaTot, 1, filaTot, 15).Style.Font.FontColor = _azulOscuro
                    ws.Range(filaTot, 1, filaTot, 15).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                    ws.Range(filaTot, 1, filaTot, 15).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                    ws.Range(filaTot, 1, filaTot, 15).Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                    ws.Range(filaTot, 1, filaTot, 15).Style.Border.InsideBorder = XLBorderStyleValues.Thin

                    ws.Cell(filaTot, 1).Value = "TOTAL"
                    ws.Cell(filaTot, 2).FormulaA1 = String.Format("=COUNTA(A10:A{0})", filaFinDatos)
                    ws.Cell(filaTot, 2).Style.NumberFormat.Format = "#,##0"" OTs"""
                    ws.Cell(filaTot, 5).Value = "Total Hrs Det.:"
                    ws.Cell(filaTot, 6).FormulaA1 = String.Format("=SUM(F10:F{0})", filaFinDatos)
                    ws.Cell(filaTot, 6).Style.NumberFormat.Format = "#,##0.00"
                    ws.Cell(filaTot, 7).Value = "Prom. Hrs:"
                    ws.Cell(filaTot, 8).FormulaA1 = String.Format("=AVERAGE(F10:F{0})", filaFinDatos)
                    ws.Cell(filaTot, 8).Style.NumberFormat.Format = "#,##0.00"
                    ws.Row(filaTot).Height = 33.0
                    filaFinDatos = filaTot
                End If

                For c As Integer = 1 To 15
                    ws.Column(c).Width = anchosInfOt(c - 1)
                Next

                ConfigurarImpresionA4(ws, 15, Math.Max(9, filaFinDatos), 9, True)

                Dim ok As Boolean = GuardarLibroAtomico(wb, rutaSalida)
                If ok AndAlso Not silencioso Then
                    Dim rutaFinal As String = NormalizarRutaXlsx(rutaSalida)
                    If MessageBox.Show("Informe OT (.xlsx) generado exitosamente en:" & Environment.NewLine & rutaFinal & Environment.NewLine & Environment.NewLine & "¿Desea abrir el archivo ahora?", "Exportación Excel Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Utilitarios.AbrirDocumento(rutaFinal)
                    End If
                End If
                Return ok
            End Using
        Catch ex As Exception
            If silencioso Then
                RegistroErrores.RegistrarError(ex, "ExportarInfOtXlsx")
            Else
                RegistroErrores.MostrarYRegistrar(ex, "Exportar Informe OT (.xlsx)")
            End If
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Exporta una colección de DataGridView (una por hoja) a un libro corporativo .XLSX con logotipo,
    ''' tabla estructurada, autofiltro, fila de encabezado congelada, fórmulas de resumen y configuración A4.
    ''' </summary>
    Public Shared Function ExportarGrillasAXlsx(ByVal hojas As IEnumerable(Of KeyValuePair(Of String, DataGridView)),
                                                ByVal rutaSalida As String,
                                                ByVal tituloInforme As String,
                                                Optional ByVal subtitulo As String = "",
                                                Optional ByVal silencioso As Boolean = False,
                                                Optional ByVal incluirTotales As Boolean = True,
                                                Optional ByVal esCalendarioTurnos As Boolean = False) As Boolean
        If hojas Is Nothing OrElse String.IsNullOrWhiteSpace(rutaSalida) Then Return False
        Dim specs As New List(Of HojaXlsxSpec)()
        For Each h In hojas
            If h.Value Is Nothing OrElse ObtenerColumnasVisibles(h.Value).Count = 0 Then Continue For
            specs.Add(New HojaXlsxSpec With {
                .NombreHoja = h.Key,
                .Grilla = h.Value,
                .IncluirFilaTotales = incluirTotales,
                .EsCalendarioTurnos = esCalendarioTurnos OrElse (Not String.IsNullOrWhiteSpace(h.Key) AndAlso h.Key.IndexOf("Calendario", StringComparison.OrdinalIgnoreCase) >= 0)
            })
        Next
        If specs.Count = 0 Then Return False
        Return ExportarSpecsAXlsx(specs, rutaSalida, tituloInforme, subtitulo, silencioso)
    End Function

    ''' <summary>
    ''' Exporta una colección de DataTable a un libro corporativo .XLSX con logotipo, autofiltro y fórmulas verificadas.
    ''' </summary>
    Public Shared Function ExportarTablasAXlsx(ByVal hojas As IEnumerable(Of KeyValuePair(Of String, DataTable)),
                                               ByVal rutaSalida As String,
                                               ByVal tituloInforme As String,
                                               Optional ByVal subtitulo As String = "",
                                               Optional ByVal silencioso As Boolean = False,
                                               Optional ByVal incluirTotales As Boolean = True) As Boolean
        If hojas Is Nothing OrElse String.IsNullOrWhiteSpace(rutaSalida) Then Return False
        Dim specs As New List(Of HojaXlsxSpec)()
        For Each h In hojas
            If h.Value Is Nothing OrElse h.Value.Columns.Count = 0 Then Continue For
            specs.Add(New HojaXlsxSpec With {
                .NombreHoja = h.Key,
                .Tabla = h.Value,
                .IncluirFilaTotales = incluirTotales
            })
        Next
        If specs.Count = 0 Then Return False
        Return ExportarSpecsAXlsx(specs, rutaSalida, tituloInforme, subtitulo, silencioso)
    End Function

    Public Shared Function ExportarSpecsAXlsx(ByVal specs As IList(Of HojaXlsxSpec),
                                              ByVal rutaSalida As String,
                                              ByVal tituloInforme As String,
                                              Optional ByVal subtitulo As String = "",
                                              Optional ByVal silencioso As Boolean = False) As Boolean
        If specs Is Nothing OrElse specs.Count = 0 OrElse String.IsNullOrWhiteSpace(rutaSalida) Then Return False
        Try
            Using wb As New XLWorkbook()
                Dim usados As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Dim tablaIdx As Integer = 1

                For Each sp In specs
                    Dim nombreHoja As String = SanitizarNombreHoja(sp.NombreHoja, usados)
                    Dim dtDatos As DataTable = sp.Tabla
                    Dim colsVis As List(Of DataGridViewColumn) = Nothing
                    Dim totalCols As Integer = 0
                    If dtDatos IsNot Nothing Then
                        totalCols = dtDatos.Columns.Count
                    ElseIf sp.Grilla IsNot Nothing Then
                        colsVis = ObtenerColumnasVisibles(sp.Grilla)
                        totalCols = colsVis.Count
                    End If
                    If totalCols <= 0 Then Continue For

                    Dim ws = wb.Worksheets.Add(nombreHoja)
                    ws.Style.Font.FontName = "Segoe UI"
                    ws.Style.Font.FontSize = sp.TamanoFuente

                    Dim subFull As String = subtitulo
                    If sp.FechaDesde.HasValue AndAlso sp.FechaHasta.HasValue Then
                        subFull = String.Format("Período: {0} al {1}{2}",
                                                sp.FechaDesde.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
                                                sp.FechaHasta.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
                                                If(String.IsNullOrWhiteSpace(subtitulo), "", "   |   " & subtitulo))
                    End If
                    AgregarCabeceraCorporativa(ws, tituloInforme, subFull, totalCols, "Segoe UI", 5)

                    Dim filaInicioTabla As Integer = 6
                    If Not String.IsNullOrWhiteSpace(sp.TituloSeccion) Then
                        ws.Cell(6, 1).Value = sp.TituloSeccion
                        ws.Range(6, 1, 6, Math.Max(totalCols, 4)).Merge()
                        ws.Cell(6, 1).Style.Font.Bold = True
                        ws.Cell(6, 1).Style.Font.FontSize = 10.5
                        ws.Cell(6, 1).Style.Font.FontColor = _azulPrimario
                        ws.Row(6).Height = 20
                        filaInicioTabla = 7
                    End If

                    Dim nombresCols(totalCols - 1) As String
                    Dim colEsHora(totalCols - 1) As Boolean
                    Dim anchosMax(totalCols - 1) As Integer
                    For c As Integer = 0 To totalCols - 1
                        Dim hdr As String = If(dtDatos IsNot Nothing,
                                               If(String.IsNullOrWhiteSpace(dtDatos.Columns(c).Caption), dtDatos.Columns(c).ColumnName, dtDatos.Columns(c).Caption),
                                               colsVis(c).HeaderText)
                        nombresCols(c) = If(hdr, "Col" & (c + 1)).Trim()
                        colEsHora(c) = (nombresCols(c).IndexOf("Hora", StringComparison.OrdinalIgnoreCase) >= 0)
                        anchosMax(c) = Math.Max(10, Math.Min(45, nombresCols(c).Length + 4))

                        Dim cellH = ws.Cell(filaInicioTabla, c + 1)
                        cellH.Value = nombresCols(c)
                        With cellH.Style
                            .Font.Bold = True
                            .Font.FontSize = sp.TamanoFuente
                            .Font.FontColor = XLColor.White
                            .Fill.BackgroundColor = _azulPrimario
                            .Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                            .Alignment.Vertical = XLAlignmentVerticalValues.Center
                            .Alignment.WrapText = True
                            .Border.OutsideBorder = XLBorderStyleValues.Thin
                            .Border.OutsideBorderColor = _azulOscuro
                        End With
                    Next
                    ws.Row(filaInicioTabla).Height = 26

                    Dim filaDatosIni As Integer = filaInicioTabla + 1
                    Dim filaActual As Integer = filaDatosIni
                    Dim esCal As Boolean = sp.EsCalendarioTurnos

                    If dtDatos IsNot Nothing Then
                        For Each dr As DataRow In dtDatos.Rows
                            PoblarFilaHoja(ws, filaActual, filaDatosIni, nombresCols, colEsHora, anchosMax,
                                           Function(cIdx) dr(cIdx), sp.TamanoFuente, esCal)
                            filaActual += 1
                        Next
                    Else
                        For r As Integer = 0 To sp.Grilla.RowCount - 1
                            If sp.Grilla.Rows(r).IsNewRow Then Continue For
                            Dim rowG As DataGridViewRow = sp.Grilla.Rows(r)
                            PoblarFilaHoja(ws, filaActual, filaDatosIni, nombresCols, colEsHora, anchosMax,
                                           Function(cIdx) rowG.Cells(colsVis(cIdx).Index).Value, sp.TamanoFuente, esCal)
                            filaActual += 1
                        Next
                    End If

                    Dim filaFinDatos As Integer = filaActual - 1
                    Dim filaImpresionFin As Integer = filaInicioTabla

                    If filaFinDatos >= filaDatosIni Then
                        Dim tbl = ws.Range(filaInicioTabla, 1, filaFinDatos, totalCols).CreateTable("TablaDatos_" & tablaIdx.ToString())
                        tablaIdx += 1
                        tbl.Theme = XLTableTheme.None
                        tbl.ShowAutoFilter = True
                        ws.SheetView.FreezeRows(filaInicioTabla)
                        filaImpresionFin = filaFinDatos

                        If sp.IncluirFilaTotales Then
                            Dim filaTot As Integer = filaFinDatos + 1
                            ws.Range(filaTot, 1, filaTot, totalCols).Style.Fill.BackgroundColor = _fondoTotal
                            ws.Range(filaTot, 1, filaTot, totalCols).Style.Font.Bold = True
                            ws.Range(filaTot, 1, filaTot, totalCols).Style.Font.FontColor = _azulOscuro
                            ws.Range(filaTot, 1, filaTot, totalCols).Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                            ws.Range(filaTot, 1, filaTot, totalCols).Style.Border.InsideBorder = XLBorderStyleValues.Thin

                            ws.Cell(filaTot, 1).Value = "TOTAL REGISTROS:"
                            ws.Cell(filaTot, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                            If totalCols >= 2 AndAlso Not ExportadorPdfCorporativo.DebeSumarColumna(nombresCols(1)) Then
                                ws.Cell(filaTot, 2).FormulaA1 = String.Format("=COUNTA(A{0}:A{1})", filaDatosIni, filaFinDatos)
                                ws.Cell(filaTot, 2).Style.NumberFormat.Format = "#,##0"
                                ws.Cell(filaTot, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                            End If
                            For c As Integer = 0 To totalCols - 1
                                If c = 0 Then Continue For
                                If Not esCal AndAlso ExportadorPdfCorporativo.DebeSumarColumna(nombresCols(c)) Then
                                    Dim letraC As String = Utilitarios.ObtenerLetraColumnaExcel(c + 1)
                                    Dim cTot = ws.Cell(filaTot, c + 1)
                                    cTot.FormulaA1 = String.Format("=SUM({0}{1}:{0}{2})", letraC, filaDatosIni, filaFinDatos)
                                    cTot.Style.NumberFormat.Format = If(nombresCols(c).IndexOf("Hr", StringComparison.OrdinalIgnoreCase) >= 0 OrElse nombresCols(c).IndexOf("Durac", StringComparison.OrdinalIgnoreCase) >= 0, "#,##0.00", "#,##0")
                                    cTot.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
                                    anchosMax(c) = Math.Max(anchosMax(c), 14)
                                End If
                            Next
                            ws.Row(filaTot).Height = 22
                            filaImpresionFin = filaTot
                        End If
                    Else
                        ws.Cell(filaDatosIni, 1).Value = "Sin registros disponibles."
                        ws.Cell(filaDatosIni, 1).Style.Font.Italic = True
                        filaImpresionFin = filaDatosIni
                    End If

                    For c As Integer = 0 To totalCols - 1
                        Dim wMin As Integer = If(colEsHora(c), 18, If(nombresCols(c).IndexOf("Fecha", StringComparison.OrdinalIgnoreCase) >= 0, 14, If(esCal AndAlso nombresCols(c).Length <= 10, 8, 11)))
                        ws.Column(c + 1).Width = Math.Max(wMin, Math.Min(54, anchosMax(c)))
                    Next

                    ConfigurarImpresionA4(ws, totalCols, filaImpresionFin, filaInicioTabla, True)
                Next

                If wb.Worksheets.Count = 0 Then Return False
                Dim ok As Boolean = GuardarLibroAtomico(wb, rutaSalida)
                If ok AndAlso Not silencioso Then
                    Dim rutaFinal As String = NormalizarRutaXlsx(rutaSalida)
                    If MessageBox.Show("Libro Excel (.xlsx) generado exitosamente en:" & Environment.NewLine & rutaFinal & Environment.NewLine & Environment.NewLine & "¿Desea abrir el archivo ahora?", "Exportación Excel Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Utilitarios.AbrirDocumento(rutaFinal)
                    End If
                End If
                Return ok
            End Using
        Catch ex As Exception
            If silencioso Then
                RegistroErrores.RegistrarError(ex, "ExportarSpecsAXlsx")
            Else
                RegistroErrores.MostrarYRegistrar(ex, "Exportar Libro Excel (.xlsx)")
            End If
            Return False
        End Try
    End Function

    Private Shared Sub PoblarFilaHoja(ByVal ws As IXLWorksheet,
                                      ByVal filaActual As Integer,
                                      ByVal filaDatosIni As Integer,
                                      ByVal nombresCols As String(),
                                      ByVal colEsHora As Boolean(),
                                      ByVal anchosMax As Integer(),
                                      ByVal obtenerValor As Func(Of Integer, Object),
                                      ByVal tamFuente As Double,
                                      ByVal esCalTurnos As Boolean)
        Dim isAlt As Boolean = ((filaActual - filaDatosIni) Mod 2 = 1)
        Dim maxLineas As Integer = 1
        For c As Integer = 0 To nombresCols.Length - 1
            Dim rawVal As Object = obtenerValor(c)
            Dim cell = ws.Cell(filaActual, c + 1)
            Dim esMetrica As Boolean = (Not esCalTurnos AndAlso ExportadorPdfCorporativo.DebeSumarColumna(nombresCols(c)))
            Dim esDt As Boolean = EscribirCeldaTipada(cell, rawVal, nombresCols(c), colEsHora(c), esMetrica)

            With cell.Style
                .Font.FontName = "Segoe UI"
                .Font.FontSize = tamFuente
                .Font.FontColor = XLColor.FromArgb(15, 23, 42)
                .Alignment.Vertical = XLAlignmentVerticalValues.Center
                .Alignment.WrapText = Not esDt
                If isAlt Then .Fill.BackgroundColor = _filaAlterna
                .Border.BottomBorder = XLBorderStyleValues.Thin
                .Border.BottomBorderColor = _bordeSuave
                .Border.RightBorder = XLBorderStyleValues.Thin
                .Border.RightBorderColor = _bordeSuave
            End With

            Dim sTxt As String = cell.GetString()
            AplicarColorTurnoOEstado(cell, sTxt, nombresCols(c), esCalTurnos)

            Dim anchoTexto As Integer = If(esDt, If(colEsHora(c), 18, 13), sTxt.Length + 3)
            If anchoTexto > anchosMax(c) Then
                anchosMax(c) = Math.Min(54, anchoTexto)
            End If
            Dim lin As Integer = Math.Max(1, CInt(Math.Ceiling(sTxt.Length / 48.0)))
            If lin > maxLineas Then maxLineas = Math.Min(5, lin)
        Next
        ws.Row(filaActual).Height = Math.Max(20.0, 14.0 + maxLineas * 14.0)
    End Sub

    ''' <summary>
    ''' Genera un libro Excel .XLSX corporativo para Informes Estadísticos / Auditoría donde una hoja apila
    ''' varias tablas KPI con encabezados diferenciados y fórmulas =SUM por bloque.
    ''' </summary>
    Public Shared Function ExportarBloquesEstadisticosAXlsx(ByVal nombreHojaPrincipal As String,
                                                            ByVal tablasBloque As IEnumerable(Of KeyValuePair(Of String, DataTable)),
                                                            ByVal hojasExtra As IEnumerable(Of HojaXlsxSpec),
                                                            ByVal rutaSalida As String,
                                                            ByVal tituloInforme As String,
                                                            ByVal subtitulo As String,
                                                            Optional ByVal silencioso As Boolean = False) As Boolean
        If String.IsNullOrWhiteSpace(rutaSalida) Then Return False
        Try
            Using wb As New XLWorkbook()
                Dim usados As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Dim wsMain = wb.Worksheets.Add(SanitizarNombreHoja(nombreHojaPrincipal, usados))
                wsMain.Style.Font.FontName = "Segoe UI"
                wsMain.Style.Font.FontSize = 10

                Dim maxColsMain As Integer = 4
                Dim listaMain As New List(Of KeyValuePair(Of String, DataTable))()
                If tablasBloque IsNot Nothing Then
                    For Each kv In tablasBloque
                        If kv.Value IsNot Nothing AndAlso kv.Value.Columns.Count > 0 Then
                            listaMain.Add(kv)
                            If kv.Value.Columns.Count > maxColsMain Then maxColsMain = kv.Value.Columns.Count
                        End If
                    Next
                End If

                AgregarCabeceraCorporativa(wsMain, tituloInforme, subtitulo, maxColsMain, "Segoe UI", 5)

                Dim fila As Integer = 6
                Dim anchos(maxColsMain - 1) As Integer
                For c As Integer = 0 To maxColsMain - 1
                    anchos(c) = 14
                Next

                For Each blk In listaMain
                    Dim dt As DataTable = blk.Value
                    Dim colsBlk As Integer = dt.Columns.Count
                    If Not String.IsNullOrWhiteSpace(blk.Key) Then
                        wsMain.Cell(fila, 1).Value = blk.Key.ToUpperInvariant()
                        wsMain.Range(fila, 1, fila, Math.Max(colsBlk, 2)).Merge()
                        wsMain.Cell(fila, 1).Style.Font.Bold = True
                        wsMain.Cell(fila, 1).Style.Font.FontSize = 10.5
                        wsMain.Cell(fila, 1).Style.Font.FontColor = _azulPrimario
                        wsMain.Row(fila).Height = 22
                        fila += 1
                    End If

                    Dim nombres(colsBlk - 1) As String
                    Dim colHora(colsBlk - 1) As Boolean
                    For c As Integer = 0 To colsBlk - 1
                        nombres(c) = If(String.IsNullOrWhiteSpace(dt.Columns(c).Caption), dt.Columns(c).ColumnName, dt.Columns(c).Caption)
                        colHora(c) = nombres(c).IndexOf("Hora", StringComparison.OrdinalIgnoreCase) >= 0
                        Dim cellH = wsMain.Cell(fila, c + 1)
                        cellH.Value = nombres(c)
                        With cellH.Style
                            .Font.Bold = True
                            .Font.FontColor = XLColor.White
                            .Fill.BackgroundColor = _azulPrimario
                            .Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                            .Alignment.Vertical = XLAlignmentVerticalValues.Center
                            .Border.OutsideBorder = XLBorderStyleValues.Thin
                        End With
                        anchos(c) = Math.Max(anchos(c), Math.Min(42, nombres(c).Length + 5))
                    Next
                    wsMain.Row(fila).Height = 24
                    Dim fDatosIni As Integer = fila + 1
                    fila += 1

                    For Each dr As DataRow In dt.Rows
                        PoblarFilaHoja(wsMain, fila, fDatosIni, nombres, colHora, anchos, Function(cIdx) dr(cIdx), 10.0, False)
                        fila += 1
                    Next
                    Dim fDatosFin As Integer = fila - 1
                    If fDatosFin >= fDatosIni Then
                        Dim tieneSumables As Boolean = False
                        For c As Integer = 1 To colsBlk - 1
                            If ExportadorPdfCorporativo.DebeSumarColumna(nombres(c)) Then
                                tieneSumables = True
                                Exit For
                            End If
                        Next
                        Dim ultimaEtiqueta As String = Convert.ToString(dt.Rows(dt.Rows.Count - 1)(0)).Trim()
                        Dim yaTieneTotal As Boolean = ultimaEtiqueta.StartsWith("Total", StringComparison.OrdinalIgnoreCase)

                        If tieneSumables AndAlso Not yaTieneTotal Then
                            wsMain.Range(fila, 1, fila, colsBlk).Style.Fill.BackgroundColor = _fondoTotal
                            wsMain.Range(fila, 1, fila, colsBlk).Style.Font.Bold = True
                            wsMain.Range(fila, 1, fila, colsBlk).Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                            wsMain.Cell(fila, 1).Value = "Subtotal:"
                            For c As Integer = 1 To colsBlk - 1
                                If ExportadorPdfCorporativo.DebeSumarColumna(nombres(c)) Then
                                    Dim colL As String = Utilitarios.ObtenerLetraColumnaExcel(c + 1)
                                    wsMain.Cell(fila, c + 1).FormulaA1 = String.Format("=SUM({0}{1}:{0}{2})", colL, fDatosIni, fDatosFin)
                                    wsMain.Cell(fila, c + 1).Style.NumberFormat.Format = If(nombres(c).IndexOf("Hr", StringComparison.OrdinalIgnoreCase) >= 0, "#,##0.00", "#,##0")
                                    wsMain.Cell(fila, c + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right
                                End If
                            Next
                            wsMain.Row(fila).Height = 21
                            fila += 2
                        Else
                            fila += 1
                        End If
                    Else
                        wsMain.Cell(fila, 1).Value = "Sin datos en el período."
                        wsMain.Cell(fila, 1).Style.Font.Italic = True
                        fila += 2
                    End If
                Next

                For c As Integer = 0 To maxColsMain - 1
                    wsMain.Column(c + 1).Width = Math.Max(14, Math.Min(48, anchos(c)))
                Next
                wsMain.SheetView.FreezeRows(4)
                ConfigurarImpresionA4(wsMain, maxColsMain, Math.Max(5, fila - 1), 4, True)

                If hojasExtra IsNot Nothing Then
                    Dim specList As New List(Of HojaXlsxSpec)()
                    For Each he In hojasExtra
                        If he IsNot Nothing Then specList.Add(he)
                    Next
                    If specList.Count > 0 Then
                        AnexarHojasEnLibro(wb, usados, specList, tituloInforme, subtitulo)
                    End If
                End If

                Dim ok As Boolean = GuardarLibroAtomico(wb, rutaSalida)
                If ok AndAlso Not silencioso Then
                    Dim rutaFinal As String = NormalizarRutaXlsx(rutaSalida)
                    If MessageBox.Show("Informe estadístico (.xlsx) generado exitosamente en:" & Environment.NewLine & rutaFinal & Environment.NewLine & Environment.NewLine & "¿Desea abrir el archivo ahora?", "Exportación Excel Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Utilitarios.AbrirDocumento(rutaFinal)
                    End If
                End If
                Return ok
            End Using
        Catch ex As Exception
            If silencioso Then
                RegistroErrores.RegistrarError(ex, "ExportarBloquesEstadisticosAXlsx")
            Else
                RegistroErrores.MostrarYRegistrar(ex, "Exportar Estadísticas (.xlsx)")
            End If
            Return False
        End Try
    End Function

    Friend Shared Sub AnexarHojasEnLibro(ByVal wb As XLWorkbook,
                                         ByVal usados As HashSet(Of String),
                                         ByVal specs As IList(Of HojaXlsxSpec),
                                         ByVal tituloInforme As String,
                                         ByVal subtitulo As String)
        Dim tablaIdx As Integer = 100
        For Each sp In specs
            Dim nombreHoja As String = SanitizarNombreHoja(sp.NombreHoja, usados)
            Dim dtDatos As DataTable = sp.Tabla
            Dim colsVis As List(Of DataGridViewColumn) = If(sp.Grilla IsNot Nothing, ObtenerColumnasVisibles(sp.Grilla), Nothing)
            Dim totalCols As Integer = If(dtDatos IsNot Nothing, dtDatos.Columns.Count, If(colsVis IsNot Nothing, colsVis.Count, 0))
            If totalCols <= 0 Then Continue For

            Dim ws = wb.Worksheets.Add(nombreHoja)
            ws.Style.Font.FontName = "Segoe UI"
            ws.Style.Font.FontSize = sp.TamanoFuente
            AgregarCabeceraCorporativa(ws, tituloInforme & " — " & sp.NombreHoja, subtitulo, totalCols, "Segoe UI", 5)

            Dim filaHdr As Integer = 6
            Dim nombres(totalCols - 1) As String
            Dim colHora(totalCols - 1) As Boolean
            Dim anchos(totalCols - 1) As Integer
            For c As Integer = 0 To totalCols - 1
                nombres(c) = If(dtDatos IsNot Nothing,
                                If(String.IsNullOrWhiteSpace(dtDatos.Columns(c).Caption), dtDatos.Columns(c).ColumnName, dtDatos.Columns(c).Caption),
                                colsVis(c).HeaderText)
                colHora(c) = nombres(c).IndexOf("Hora", StringComparison.OrdinalIgnoreCase) >= 0
                anchos(c) = Math.Max(12, Math.Min(44, nombres(c).Length + 4))
                Dim ch = ws.Cell(filaHdr, c + 1)
                ch.Value = nombres(c)
                ch.Style.Font.Bold = True
                ch.Style.Font.FontColor = XLColor.White
                ch.Style.Fill.BackgroundColor = _azulPrimario
                ch.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                ch.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                ch.Style.Alignment.WrapText = True
                ch.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
            Next
            ws.Row(filaHdr).Height = 26

            Dim filaAct As Integer = filaHdr + 1
            If dtDatos IsNot Nothing Then
                For Each dr As DataRow In dtDatos.Rows
                    PoblarFilaHoja(ws, filaAct, filaHdr + 1, nombres, colHora, anchos, Function(ci) dr(ci), sp.TamanoFuente, False)
                    filaAct += 1
                Next
            Else
                For r As Integer = 0 To sp.Grilla.RowCount - 1
                    If sp.Grilla.Rows(r).IsNewRow Then Continue For
                    Dim rowG As DataGridViewRow = sp.Grilla.Rows(r)
                    PoblarFilaHoja(ws, filaAct, filaHdr + 1, nombres, colHora, anchos, Function(ci) rowG.Cells(colsVis(ci).Index).Value, sp.TamanoFuente, False)
                    filaAct += 1
                Next
            End If

            Dim filaFin As Integer = filaAct - 1
            If filaFin >= filaHdr + 1 Then
                Dim tbl = ws.Range(filaHdr, 1, filaFin, totalCols).CreateTable("TablaDatos_" & tablaIdx.ToString())
                tablaIdx += 1
                tbl.Theme = XLTableTheme.None
                tbl.ShowAutoFilter = True
                ws.SheetView.FreezeRows(filaHdr)
            End If
            For c As Integer = 0 To totalCols - 1
                ws.Column(c + 1).Width = Math.Max(12, Math.Min(50, anchos(c)))
            Next
            ConfigurarImpresionA4(ws, totalCols, Math.Max(filaHdr, filaFin), filaHdr, True)
        Next
    End Sub

    ''' <summary>
    ''' Genera la Carta Gantt completa en .XLSX corporativo (Hoja 1: listado tabular de ciclos + Hoja 2: calendario visual con barras de estado y fines de semana).
    ''' </summary>
    Public Shared Function ExportarCartaGanttXlsx(ByVal registros As List(Of FrmCartaGantt.RegistroCicloGantt),
                                                 ByVal tablaPlana As DataTable,
                                                 ByVal rutaSalida As String,
                                                 ByVal itemNombre As String,
                                                 ByVal idMpTexto As String,
                                                 ByVal freqTexto As String,
                                                 ByVal avisoTexto As String,
                                                 ByVal fechaCreaTexto As String,
                                                 ByVal tipoTexto As String,
                                                 ByVal estadoTexto As String,
                                                 ByVal fDesdeFinal As String,
                                                 ByVal fHastaFinal As String,
                                                 ByVal fechaMin As DateTime,
                                                 ByVal totalDias As Integer,
                                                 ByVal esModoUnaMp As Boolean,
                                                 Optional ByVal silencioso As Boolean = False) As Boolean
        If registros Is Nothing OrElse registros.Count = 0 OrElse String.IsNullOrWhiteSpace(rutaSalida) Then Return False
        Try
            Using wb As New XLWorkbook()
                Dim usados As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

                ' Hoja 1: Listado tabular estructurado
                Dim ws1 = wb.Worksheets.Add(SanitizarNombreHoja("Informe Gantt", usados))
                ws1.Style.Font.FontName = "Segoe UI"
                ws1.Style.Font.FontSize = 10
                Dim sub1 As String = String.Format("Ítem: {0}  |  MP: {1}  |  Frecuencia: {2}  |  Período: {3} al {4}",
                                                   itemNombre, idMpTexto, freqTexto, fDesdeFinal, fHastaFinal)
                AgregarCabeceraCorporativa(ws1, "INFORME CARTA GANTT — MANTENCIÓN PREVENTIVA", sub1, tablaPlana.Columns.Count, "Segoe UI", 5)

                Dim filaHdr1 As Integer = 6
                Dim nCols1 As Integer = tablaPlana.Columns.Count
                Dim nombres1(nCols1 - 1) As String
                Dim colHora1(nCols1 - 1) As Boolean
                Dim anchos1(nCols1 - 1) As Integer
                For c As Integer = 0 To nCols1 - 1
                    nombres1(c) = tablaPlana.Columns(c).ColumnName
                    colHora1(c) = (nombres1(c).IndexOf("Hora", StringComparison.OrdinalIgnoreCase) >= 0 OrElse nombres1(c).IndexOf("Fecha", StringComparison.OrdinalIgnoreCase) >= 0)
                    anchos1(c) = Math.Max(12, nombres1(c).Length + 4)
                    Dim ch = ws1.Cell(filaHdr1, c + 1)
                    ch.Value = nombres1(c)
                    ch.Style.Font.Bold = True
                    ch.Style.Font.FontColor = XLColor.White
                    ch.Style.Fill.BackgroundColor = _azulPrimario
                    ch.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                    ch.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                    ch.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                Next
                ws1.Row(filaHdr1).Height = 26

                Dim filaAct1 As Integer = filaHdr1 + 1
                For Each dr As DataRow In tablaPlana.Rows
                    PoblarFilaHoja(ws1, filaAct1, filaHdr1 + 1, nombres1, colHora1, anchos1, Function(ci) dr(ci), 10.0, False)
                    filaAct1 += 1
                Next
                Dim filaFin1 As Integer = filaAct1 - 1
                If filaFin1 >= filaHdr1 + 1 Then
                    Dim tbl1 = ws1.Range(filaHdr1, 1, filaFin1, nCols1).CreateTable("TablaGanttCiclos")
                    tbl1.Theme = XLTableTheme.None
                    tbl1.ShowAutoFilter = True
                    ws1.SheetView.FreezeRows(filaHdr1)

                    Dim filaTot1 As Integer = filaFin1 + 1
                    ws1.Range(filaTot1, 1, filaTot1, nCols1).Style.Fill.BackgroundColor = _fondoTotal
                    ws1.Range(filaTot1, 1, filaTot1, nCols1).Style.Font.Bold = True
                    ws1.Range(filaTot1, 1, filaTot1, nCols1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                    ws1.Cell(filaTot1, 1).Value = "TOTAL:"
                    ws1.Cell(filaTot1, 2).FormulaA1 = String.Format("=COUNTA(B{0}:B{1})", filaHdr1 + 1, filaFin1)
                    ws1.Cell(filaTot1, 2).Style.NumberFormat.Format = "#,##0"" ciclos"""
                    If nCols1 >= 9 Then
                        ws1.Cell(filaTot1, 9).FormulaA1 = String.Format("=SUM(I{0}:I{1})", filaHdr1 + 1, filaFin1)
                        ws1.Cell(filaTot1, 9).Style.NumberFormat.Format = "#,##0.00"
                    End If
                    filaFin1 = filaTot1
                End If
                For c As Integer = 0 To nCols1 - 1
                    ws1.Column(c + 1).Width = Math.Max(13, Math.Min(46, anchos1(c)))
                Next
                ConfigurarImpresionA4(ws1, nCols1, filaFin1, filaHdr1, True)

                ' Hoja 2: Calendario gráfico por día con barras Gantt coloreadas por estado
                Dim tituloHoja2 As String = If(esModoUnaMp, "Calendario", "Calendario Varias Maquinas")
                Dim ws2 = wb.Worksheets.Add(SanitizarNombreHoja(tituloHoja2, usados))
                ws2.Style.Font.FontName = "Segoe UI"
                ws2.Style.Font.FontSize = 9.5

                Dim colFijas As Integer = If(esModoUnaMp, 4, 5)
                Dim totalColsCal As Integer = colFijas + totalDias
                AgregarCabeceraCorporativa(ws2, "CALENDARIO CARTA GANTT — " & itemNombre, sub1, Math.Max(10, Math.Min(30, totalColsCal)), "Segoe UI", 5)

                ' Leyenda y metadatos rápidos en fila 6
                ws2.Cell(6, 1).Value = String.Format("Tipo: {0}  |  Estado: {1}  |  Aviso: {2}  |  Creada: {3}", tipoTexto, estadoTexto, avisoTexto, fechaCreaTexto)
                ws2.Range(6, 1, 6, colFijas).Merge()
                ws2.Cell(6, 1).Style.Font.Bold = True
                ws2.Cell(6, 1).Style.Font.FontColor = _azulOscuro

                ' Encabezado fila 7: columnas fijas + días rotados 90°
                Dim filaHdr2 As Integer = 7
                If esModoUnaMp Then
                    ws2.Cell(filaHdr2, 1).Value = "Ciclo"
                    ws2.Cell(filaHdr2, 2).Value = "Observación / Actividad"
                    ws2.Cell(filaHdr2, 3).Value = "Estado"
                    ws2.Cell(filaHdr2, 4).Value = "Dur. (Hrs)"
                    ws2.Column(1).Width = 9
                    ws2.Column(2).Width = 30
                    ws2.Column(3).Width = 15
                    ws2.Column(4).Width = 11
                Else
                    ws2.Cell(filaHdr2, 1).Value = "Ciclo"
                    ws2.Cell(filaHdr2, 2).Value = "Máquina / Ítem"
                    ws2.Cell(filaHdr2, 3).Value = "MP / Observación"
                    ws2.Cell(filaHdr2, 4).Value = "Estado"
                    ws2.Cell(filaHdr2, 5).Value = "Dur. (Hrs)"
                    ws2.Column(1).Width = 9
                    ws2.Column(2).Width = 24
                    ws2.Column(3).Width = 28
                    ws2.Column(4).Width = 14
                    ws2.Column(5).Width = 11
                End If
                For c As Integer = 1 To colFijas
                    With ws2.Cell(filaHdr2, c).Style
                        .Fill.BackgroundColor = _azulPrimario
                        .Font.FontColor = XLColor.White
                        .Font.Bold = True
                        .Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                        .Alignment.Vertical = XLAlignmentVerticalValues.Center
                        .Border.OutsideBorder = XLBorderStyleValues.Thin
                    End With
                Next

                For d As Integer = 0 To totalDias - 1
                    Dim dtDia As DateTime = fechaMin.AddDays(d)
                    Dim colIdx As Integer = colFijas + 1 + d
                    Dim cDia = ws2.Cell(filaHdr2, colIdx)
                    cDia.Value = dtDia
                    cDia.Style.DateFormat.Format = "dd-mm-yy"
                    cDia.Style.Alignment.TextRotation = 90
                    cDia.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                    cDia.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                    cDia.Style.Fill.BackgroundColor = If(dtDia.DayOfWeek = DayOfWeek.Saturday OrElse dtDia.DayOfWeek = DayOfWeek.Sunday,
                                                         _azulSecundario, _azulPrimario)
                    cDia.Style.Font.FontColor = XLColor.White
                    cDia.Style.Font.Bold = True
                    cDia.Style.Font.FontSize = 8.5
                    cDia.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                    ws2.Column(colIdx).Width = 3.8
                Next
                ws2.Row(filaHdr2).Height = 52

                Dim filaCalIni As Integer = 8
                Dim filaCalAct As Integer = filaCalIni
                Dim fechaMaxCal As DateTime = fechaMin.AddDays(totalDias - 1)
                Dim bgFinSem As XLColor = XLColor.FromArgb(232, 238, 242)

                For Each reg In registros
                    ws2.Cell(filaCalAct, 1).Value = reg.IdCiclo
                    ws2.Cell(filaCalAct, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center
                    If esModoUnaMp Then
                        ws2.Cell(filaCalAct, 2).Value = Convert.ToString(Utilitarios.SanitizarValorExcel(reg.Observacion))
                        ws2.Cell(filaCalAct, 3).Value = Convert.ToString(Utilitarios.SanitizarValorExcel(reg.Estado))
                        ws2.Cell(filaCalAct, 4).Value = reg.Duracion
                        ws2.Cell(filaCalAct, 4).Style.NumberFormat.Format = "#,##0.0"
                        AplicarColorTurnoOEstado(ws2.Cell(filaCalAct, 3), reg.Estado, "Estado", False)
                    Else
                        ws2.Cell(filaCalAct, 2).Value = Convert.ToString(Utilitarios.SanitizarValorExcel(reg.ItemMaquina))
                        ws2.Cell(filaCalAct, 3).Value = Convert.ToString(Utilitarios.SanitizarValorExcel(If(reg.IdMant > 0, String.Format("MP #{0} · {1}", reg.IdMant, reg.Observacion).Trim(), reg.Observacion)))
                        ws2.Cell(filaCalAct, 4).Value = Convert.ToString(Utilitarios.SanitizarValorExcel(reg.Estado))
                        ws2.Cell(filaCalAct, 5).Value = reg.Duracion
                        ws2.Cell(filaCalAct, 5).Style.NumberFormat.Format = "#,##0.0"
                        AplicarColorTurnoOEstado(ws2.Cell(filaCalAct, 4), reg.Estado, "Estado", False)
                    End If

                    For c As Integer = 1 To colFijas
                        ws2.Cell(filaCalAct, c).Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                        ws2.Cell(filaCalAct, c).Style.Border.OutsideBorderColor = _bordeSuave
                        ws2.Cell(filaCalAct, c).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center
                    Next

                    Dim dIniRow As DateTime = reg.FechaInicio.Date
                    Dim dFinRow As DateTime = If(reg.FechaTermino.Date < dIniRow, dIniRow, reg.FechaTermino.Date)
                    Dim colorBarra As XLColor = ResolverColorBarraGantt(reg.Estado, reg.FechaTermino)

                    For d As Integer = 0 To totalDias - 1
                        Dim dtDia As DateTime = fechaMin.AddDays(d)
                        Dim cCal = ws2.Cell(filaCalAct, colFijas + 1 + d)
                        cCal.Style.Border.OutsideBorder = XLBorderStyleValues.Thin
                        cCal.Style.Border.OutsideBorderColor = _bordeSuave
                        If dtDia >= dIniRow AndAlso dtDia <= dFinRow AndAlso dIniRow <= fechaMaxCal Then
                            cCal.Style.Fill.BackgroundColor = colorBarra
                        ElseIf dtDia.DayOfWeek = DayOfWeek.Saturday OrElse dtDia.DayOfWeek = DayOfWeek.Sunday Then
                            cCal.Style.Fill.BackgroundColor = bgFinSem
                        End If
                    Next
                    ws2.Row(filaCalAct).Height = 20
                    filaCalAct += 1
                Next

                ws2.SheetView.FreezeRows(filaHdr2)
                ws2.SheetView.FreezeColumns(colFijas)
                ConfigurarImpresionA4(ws2, totalColsCal, Math.Max(filaHdr2, filaCalAct - 1), filaHdr2, True, colFijas)
                ws2.PageSetup.FitToPages(Math.Max(1, Math.Min(12, CInt(Math.Ceiling(totalDias / 42.0)))), 0)

                Dim ok As Boolean = GuardarLibroAtomico(wb, rutaSalida)
                If ok AndAlso Not silencioso Then
                    Dim rutaFinal As String = NormalizarRutaXlsx(rutaSalida)
                    If MessageBox.Show("Carta Gantt (.xlsx) generada exitosamente en:" & Environment.NewLine & rutaFinal & Environment.NewLine & Environment.NewLine & "¿Desea abrir el archivo ahora?", "Exportación Gantt Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                        Utilitarios.AbrirDocumento(rutaFinal)
                    End If
                End If
                Return ok
            End Using
        Catch ex As Exception
            If silencioso Then
                RegistroErrores.RegistrarError(ex, "ExportarCartaGanttXlsx")
            Else
                RegistroErrores.MostrarYRegistrar(ex, "Exportar Carta Gantt (.xlsx)")
            End If
            Return False
        End Try
    End Function

    Private Shared Function ResolverColorBarraGantt(ByVal estado As String, ByVal fechaTermino As DateTime) As XLColor
        Dim e As String = If(estado, String.Empty).Trim().ToLowerInvariant()
        If e.Contains("termin") OrElse e.Contains("cerrad") OrElse e.Contains("cumpl") OrElse e.Contains("atendid") Then
            Return XLColor.FromArgb(22, 163, 74)
        ElseIf e.Contains("ejec") OrElse e.Contains("curso") OrElse e.Contains("proceso") Then
            Return XLColor.FromArgb(2, 132, 199)
        ElseIf e.Contains("atras") OrElse e.Contains("vencid") OrElse (fechaTermino < DateTime.Now AndAlso Not e.Contains("termin")) Then
            Return XLColor.FromArgb(220, 38, 38)
        End If
        Return XLColor.FromArgb(217, 119, 6)
    End Function
End Class
