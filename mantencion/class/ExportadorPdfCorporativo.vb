Option Strict Off
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.IO
Imports System.Windows.Forms
Imports iTextSharp.text
Imports iTextSharp.text.pdf

''' <summary>
''' Generador corporativo unificado de informes PDF (tamaño A4 estandarizado) para Cambiaso Hnos. S.A.C.
''' Incluye logotipo institucional, encabezado repetido en todas las páginas, pie de página numerado
''' ("Página X de Y"), diseño tabular sin cortes y totalizadores consistentes con las exportaciones XLSX.
''' </summary>
Public NotInheritable Class ExportadorPdfCorporativo

    Private Sub New()
    End Sub

    Private Shared ReadOnly _logoPngBytes As New Lazy(Of Byte())(AddressOf CargarLogoCorporativoBytes, True)

    Private Shared Function CargarLogoCorporativoBytes() As Byte()
        Try
            Dim bmp As System.Drawing.Image = My.Resources.Resources.cambiaso_logo_nuevo
            If bmp Is Nothing Then Return Array.Empty(Of Byte)()
            Using ms As New MemoryStream()
                bmp.Save(ms, ImageFormat.Png)
                Return ms.ToArray()
            End Using
        Catch
            Return Array.Empty(Of Byte)()
        End Try
    End Function

    Friend Shared Function ObtenerLogoPngBytes() As Byte()
        Return _logoPngBytes.Value
    End Function

    Private Shared Function ObtenerUsuarioActualTexto() As String
        Dim u As String = Usuario.NombreUsuarioActual
        If String.IsNullOrWhiteSpace(u) Then u = Environment.UserName
        If String.IsNullOrWhiteSpace(u) Then u = "Sistema"
        Return u.Trim()
    End Function

    Private Shared Function BaseColorDe(ByVal col As Color) As BaseColor
        Return New BaseColor(col.R, col.G, col.B)
    End Function

    Friend Shared Function DebeSumarColumna(ByVal nombreCol As String) As Boolean
        If String.IsNullOrWhiteSpace(nombreCol) Then Return False
        Dim n As String = nombreCol.Trim().ToLowerInvariant()
        If n.Contains("id") OrElse n.Contains("n°") OrElse n.Contains("nº") OrElse n.Contains("nro") OrElse
           n.Contains("cod") OrElse n.Contains("cód") OrElse n.Contains("rut") OrElse n.Contains("fono") OrElse
           n.Contains("celular") OrElse n.Contains("ranking") OrElse n.Contains("año") OrElse
           n.Contains("fecha") OrElse n.Contains("%") OrElse n.Contains("porcentaje") OrElse
           n.Contains("frecuencia") OrElse n.Contains("aviso") Then
            Return False
        End If
        Return n.Contains("cantidad") OrElse n.Contains("total") OrElse n.Contains("hrs") OrElse
               n.Contains("hora") OrElse n.Contains("durac") OrElse n.Contains("deten") OrElse
               n.Contains("ot") OrElse n.Contains("abierta") OrElse n.Contains("cerrada") OrElse
               n.Contains("pendiente") OrElse n.Contains("cumplida") OrElse n.Contains("programada") OrElse
               n.Contains("vencida") OrElse n.Contains("evento") OrElse n.Contains("interv") OrElse
               n.Contains("insumo") OrElse n.Contains("stock")
    End Function

    Private Shared Function ObtenerColumnasVisibles(ByVal grilla As DataGridView) As List(Of DataGridViewColumn)
        Dim cols As New List(Of DataGridViewColumn)()
        If grilla Is Nothing Then Return cols
        For Each col As DataGridViewColumn In grilla.Columns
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

    Private Shared Function CalcularPesosDesdeTabla(ByVal dt As DataTable) As Single()
        Dim n As Integer = dt.Columns.Count
        Dim pesos(n - 1) As Single
        Dim muestraMax As Integer = Math.Min(dt.Rows.Count - 1, 100)
        For c As Integer = 0 To n - 1
            Dim cap As String = If(String.IsNullOrWhiteSpace(dt.Columns(c).Caption), dt.Columns(c).ColumnName, dt.Columns(c).Caption).Trim()
            Dim maxLen As Integer = cap.Length
            For r As Integer = 0 To muestraMax
                Dim txt As String = Utilitarios.FormatearValorParaPdfOTexto(dt.Rows(r)(c), cap)
                If txt.Length > maxLen Then maxLen = txt.Length
            Next
            pesos(c) = Math.Max(22.0F, Math.Min(210.0F, cap.Length * 1.35F + Math.Min(maxLen, 50) * 1.45F))
        Next
        Return pesos
    End Function

    Private Shared Function CalcularPesosDesdeGrilla(ByVal colsVis As List(Of DataGridViewColumn), ByVal grilla As DataGridView) As Single()
        Dim n As Integer = colsVis.Count
        Dim pesos(n - 1) As Single
        Dim muestraMax As Integer = Math.Min(grilla.RowCount - 1, 100)
        For c As Integer = 0 To n - 1
            Dim col As DataGridViewColumn = colsVis(c)
            Dim headerText As String = If(col.HeaderText, "").Trim()
            Dim maxDataLen As Integer = headerText.Length
            For r As Integer = 0 To muestraMax
                If grilla.Rows(r).IsNewRow Then Continue For
                Dim v As Object = grilla.Rows(r).Cells(col.Index).Value
                Dim txt As String = Utilitarios.FormatearValorParaPdfOTexto(v, headerText)
                If txt.Length > maxDataLen Then maxDataLen = txt.Length
            Next
            Dim anchoBase As Single = Math.Max(32.0F, Math.Min(260.0F, CSng(col.Width)))
            Dim pesoContenido As Single = Math.Max(6.0F, Math.Min(45.0F, headerText.Length * 1.15F + Math.Min(maxDataLen, 48) * 0.7F))
            pesos(c) = Math.Max(22.0F, Math.Min(220.0F, (anchoBase * 0.5F) + (pesoContenido * 2.25F)))
        Next
        Return pesos
    End Function

    Private Shared Function ResolverAlineacionCelda(ByVal rawVal As Object, ByVal nombreCol As String, ByVal esHojaCalendario As Boolean) As Integer
        Dim colLower As String = If(nombreCol, String.Empty).Trim().ToLowerInvariant()
        If esHojaCalendario Then Return Element.ALIGN_CENTER
        If colLower.Contains("fecha") OrElse colLower.Contains("hora") OrElse colLower.Contains("estado") OrElse
           colLower.Contains("turno") OrElse colLower.Contains("detención") OrElse colLower.Contains("detencion") OrElse
           colLower.Equals("n°ot") OrElse colLower.Equals("n_ot") OrElse colLower.StartsWith("id ") OrElse colLower = "rut" Then
            Return Element.ALIGN_CENTER
        End If
        Dim dtTest As DateTime
        Dim th As Boolean
        If Utilitarios.TryParseFechaParaExportExcel(rawVal, dtTest, th) Then
            Return Element.ALIGN_CENTER
        End If
        Dim numVal As Double
        If DebeSumarColumna(nombreCol) AndAlso IntentarParseNumero(rawVal, numVal) Then
            Return Element.ALIGN_RIGHT
        End If
        If Utilitarios.EsValorNumericoRealParaExcel(rawVal) AndAlso Not colLower.Contains("id") Then
            Return Element.ALIGN_RIGHT
        End If
        Return Element.ALIGN_LEFT
    End Function

    Friend Shared Function IntentarParseNumero(ByVal valor As Object, ByRef resultado As Double) As Boolean
        resultado = 0.0
        If valor Is Nothing OrElse IsDBNull(valor) Then Return False
        If Utilitarios.EsValorNumericoRealParaExcel(valor) Then
            resultado = Convert.ToDouble(valor, CultureInfo.InvariantCulture)
            Return Not Double.IsNaN(resultado) AndAlso Not Double.IsInfinity(resultado)
        End If
        Dim s As String = Convert.ToString(valor).Trim()
        If String.IsNullOrEmpty(s) Then Return False
        If s.StartsWith("0") AndAlso s.Length > 1 AndAlso Not s.StartsWith("0.") AndAlso Not s.StartsWith("0,") Then Return False
        Return Utilitarios.TrySafeDouble(s, resultado)
    End Function

    Private Shared Sub AplicarEstiloSemánticoCeldaPdf(ByVal cell As PdfPCell, ByVal texto As String, ByVal nombreCol As String, ByVal esCalendario As Boolean)
        Dim t As String = If(texto, String.Empty).Trim()
        If String.IsNullOrEmpty(t) Then Exit Sub
        Dim cLower As String = If(nombreCol, String.Empty).Trim().ToLowerInvariant()
        If esCalendario Then
            Select Case t.ToUpperInvariant()
                Case "M"
                    cell.BackgroundColor = New BaseColor(219, 234, 254)
                Case "T"
                    cell.BackgroundColor = New BaseColor(220, 252, 231)
                Case "N"
                    cell.BackgroundColor = New BaseColor(224, 231, 255)
            End Select
            Exit Sub
        End If
        If cLower.Contains("estado") Then
            Dim upper As String = t.ToUpperInvariant()
            If upper.Contains("TERMIN") OrElse upper.Contains("ATENDID") OrElse upper.Contains("CUMPLID") OrElse upper = "ACTIVO" OrElse upper = "ACTIVA" Then
                cell.BackgroundColor = New BaseColor(220, 252, 231)
            ElseIf upper.Contains("ATRAS") OrElse upper.Contains("VENCID") OrElse upper.Contains("ANUL") OrElse upper.Contains("ERROR") Then
                cell.BackgroundColor = New BaseColor(254, 226, 226)
            ElseIf upper.Contains("EJEC") OrElse upper.Contains("PROCESO") OrElse upper.Contains("ABIERT") Then
                cell.BackgroundColor = New BaseColor(224, 242, 254)
            End If
        End If
    End Sub

    Private Shared Sub AgregarFranjaKpisPdf(ByVal doc As Document, ByVal kpis As IList(Of KeyValuePair(Of String, String)))
        If doc Is Nothing OrElse kpis Is Nothing OrElse kpis.Count = 0 Then Exit Sub
        Dim porFila As Integer = Math.Min(4, kpis.Count)
        Dim tblKpi As New PdfPTable(porFila)
        tblKpi.WidthPercentage = 100.0F
        tblKpi.SpacingBefore = 2.0F
        tblKpi.SpacingAfter = 8.0F

        Dim fontVal As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10.5F, BaseColorDe(Utilitarios.ColorDeepNavy))
        Dim fontLbl As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA, 7.2F, BaseColorDe(Utilitarios.ColorPrimario))
        Dim bgCard As New BaseColor(234, 243, 245)
        Dim borderCard As BaseColor = BaseColorDe(Utilitarios.ColorBordeGrilla)

        For Each kv In kpis
            Dim ph As New Phrase()
            ph.Add(New Chunk(kv.Key & Environment.NewLine, fontLbl))
            ph.Add(New Chunk(kv.Value, fontVal))
            Dim c As New PdfPCell(ph)
            c.BackgroundColor = bgCard
            c.BorderColor = borderCard
            c.BorderColorTop = BaseColorDe(Utilitarios.ColorPrimario)
            c.BorderWidthTop = 1.8F
            c.PaddingTop = 5.0F
            c.PaddingBottom = 5.5F
            c.PaddingLeft = 7.0F
            c.PaddingRight = 7.0F
            tblKpi.AddCell(c)
        Next

        Dim resto As Integer = kpis.Count Mod porFila
        If resto <> 0 Then
            For i As Integer = 1 To (porFila - resto)
                Dim emptyCell As New PdfPCell(New Phrase(""))
                emptyCell.Border = PdfPCell.NO_BORDER
                tblKpi.AddCell(emptyCell)
            Next
        End If
        doc.Add(tblKpi)
    End Sub

    Private Shared Sub EscribirTablaPdfDesdeDataTable(ByVal doc As Document,
                                                     ByVal dt As DataTable,
                                                     ByVal tituloSeccion As String,
                                                     Optional ByVal incluirTotales As Boolean = True)
        If doc Is Nothing OrElse dt Is Nothing OrElse dt.Columns.Count = 0 Then Exit Sub

        Dim cDeep As BaseColor = BaseColorDe(Utilitarios.ColorDeepNavy)
        Dim cSec As BaseColor = BaseColorDe(Utilitarios.ColorSecundario)
        Dim cText As BaseColor = BaseColorDe(Utilitarios.ColorTextoPrincipal)
        Dim cBorder As BaseColor = BaseColorDe(Utilitarios.ColorBordeGrilla)
        Dim bgHeader As BaseColor = BaseColorDe(Utilitarios.ColorPrimario)
        Dim bgRowAlt As BaseColor = BaseColorDe(Utilitarios.ColorFilaAlterna)
        Dim bgTotal As New BaseColor(221, 231, 232)

        Dim colCount As Integer = dt.Columns.Count
        Dim tamHeader As Single = If(colCount >= 13, 6.4F, If(colCount >= 9, 7.0F, 7.6F))
        Dim tamCell As Single = If(colCount >= 13, 6.0F, If(colCount >= 9, 6.5F, 7.1F))
        Dim fontSeccion As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9.4F, cSec)
        Dim fontHeader As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, tamHeader, BaseColor.White)
        Dim fontCell As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA, tamCell, cText)
        Dim fontTotal As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, tamCell, cDeep)

        If Not String.IsNullOrWhiteSpace(tituloSeccion) Then
            Dim pSec As New Paragraph(tituloSeccion, fontSeccion)
            pSec.SpacingBefore = 6.0F
            pSec.SpacingAfter = 3.0F
            doc.Add(pSec)
        End If

        Dim esCal As Boolean = Not String.IsNullOrWhiteSpace(tituloSeccion) AndAlso tituloSeccion.IndexOf("Calendario", StringComparison.OrdinalIgnoreCase) >= 0

        Dim tabla As New PdfPTable(colCount)
        tabla.WidthPercentage = 100.0F
        tabla.HeaderRows = 1
        tabla.SplitLate = False
        tabla.SplitRows = True
        tabla.SpacingAfter = 6.0F
        tabla.SetWidths(CalcularPesosDesdeTabla(dt))

        Dim sumarCol(colCount - 1) As Boolean
        Dim sumas(colCount - 1) As Double
        For c As Integer = 0 To colCount - 1
            Dim cap As String = If(String.IsNullOrWhiteSpace(dt.Columns(c).Caption), dt.Columns(c).ColumnName, dt.Columns(c).Caption)
            sumarCol(c) = DebeSumarColumna(cap) AndAlso Not esCal
            Dim cellHdr As New PdfPCell(New Phrase(cap, fontHeader))
            cellHdr.BackgroundColor = bgHeader
            cellHdr.BorderColor = cDeep
            cellHdr.HorizontalAlignment = Element.ALIGN_CENTER
            cellHdr.VerticalAlignment = Element.ALIGN_MIDDLE
            cellHdr.Padding = If(colCount >= 13, 3.0F, 3.8F)
            tabla.AddCell(cellHdr)
        Next

        Dim rowIndex As Integer = 0
        For Each row As DataRow In dt.Rows
            Dim isAlt As Boolean = (rowIndex Mod 2 = 1)
            For c As Integer = 0 To colCount - 1
                Dim cap As String = If(String.IsNullOrWhiteSpace(dt.Columns(c).Caption), dt.Columns(c).ColumnName, dt.Columns(c).Caption)
                Dim rawVal As Object = row(c)
                Dim texto As String = Utilitarios.FormatearValorParaPdfOTexto(rawVal, cap)
                Dim numVal As Double
                If sumarCol(c) AndAlso IntentarParseNumero(rawVal, numVal) Then
                    sumas(c) += numVal
                End If
                Dim cell As New PdfPCell(New Phrase(texto, fontCell))
                If isAlt Then cell.BackgroundColor = bgRowAlt
                AplicarEstiloSemánticoCeldaPdf(cell, texto, cap, esCal)
                cell.BorderColor = cBorder
                cell.HorizontalAlignment = ResolverAlineacionCelda(rawVal, cap, esCal)
                cell.VerticalAlignment = Element.ALIGN_TOP
                cell.Padding = If(colCount >= 13, 2.3F, 2.9F)
                tabla.AddCell(cell)
            Next
            rowIndex += 1
        Next

        If incluirTotales AndAlso rowIndex > 0 Then
            For c As Integer = 0 To colCount - 1
                Dim txtTot As String = String.Empty
                Dim alignTot As Integer = Element.ALIGN_LEFT
                If c = 0 Then
                    txtTot = String.Format("TOTAL ({0:N0})", rowIndex)
                    alignTot = Element.ALIGN_CENTER
                ElseIf sumarCol(c) Then
                    Dim esEntero As Boolean = (Math.Abs(sumas(c) - Math.Round(sumas(c))) < 0.0001)
                    txtTot = If(esEntero, sumas(c).ToString("N0"), sumas(c).ToString("N2"))
                    alignTot = Element.ALIGN_RIGHT
                End If
                Dim cellTot As New PdfPCell(New Phrase(txtTot, fontTotal))
                cellTot.BackgroundColor = bgTotal
                cellTot.BorderColor = cDeep
                cellTot.HorizontalAlignment = alignTot
                cellTot.VerticalAlignment = Element.ALIGN_MIDDLE
                cellTot.Padding = If(colCount >= 13, 2.8F, 3.2F)
                tabla.AddCell(cellTot)
            Next
        End If

        doc.Add(tabla)
    End Sub

    Private Shared Sub EscribirTablaPdfDesdeGrilla(ByVal doc As Document,
                                                  ByVal grilla As DataGridView,
                                                  ByVal tituloSeccion As String,
                                                  Optional ByVal incluirTotales As Boolean = True)
        If doc Is Nothing OrElse grilla Is Nothing OrElse grilla.Columns.Count = 0 Then Exit Sub
        Dim colsVis As List(Of DataGridViewColumn) = ObtenerColumnasVisibles(grilla)
        If colsVis.Count = 0 Then Exit Sub

        Dim cDeep As BaseColor = BaseColorDe(Utilitarios.ColorDeepNavy)
        Dim cSec As BaseColor = BaseColorDe(Utilitarios.ColorSecundario)
        Dim cText As BaseColor = BaseColorDe(Utilitarios.ColorTextoPrincipal)
        Dim cBorder As BaseColor = BaseColorDe(Utilitarios.ColorBordeGrilla)
        Dim bgHeader As BaseColor = BaseColorDe(Utilitarios.ColorPrimario)
        Dim bgRowAlt As BaseColor = BaseColorDe(Utilitarios.ColorFilaAlterna)
        Dim bgTotal As New BaseColor(221, 231, 232)

        Dim colCount As Integer = colsVis.Count
        Dim tamHeader As Single = If(colCount >= 13, 6.2F, If(colCount >= 9, 6.8F, 7.4F))
        Dim tamCell As Single = If(colCount >= 13, 5.8F, If(colCount >= 9, 6.4F, 6.9F))
        Dim fontSeccion As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9.4F, cSec)
        Dim fontHeader As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, tamHeader, BaseColor.White)
        Dim fontCell As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA, tamCell, cText)
        Dim fontTotal As iTextSharp.text.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, tamCell, cDeep)

        If Not String.IsNullOrWhiteSpace(tituloSeccion) Then
            Dim pSec As New Paragraph(tituloSeccion, fontSeccion)
            pSec.SpacingBefore = 6.0F
            pSec.SpacingAfter = 3.0F
            doc.Add(pSec)
        End If

        Dim esCal As Boolean = Not String.IsNullOrWhiteSpace(tituloSeccion) AndAlso tituloSeccion.IndexOf("Calendario", StringComparison.OrdinalIgnoreCase) >= 0

        Dim tabla As New PdfPTable(colCount)
        tabla.WidthPercentage = 100.0F
        tabla.HeaderRows = 1
        tabla.SplitLate = False
        tabla.SplitRows = True
        tabla.SpacingAfter = 6.0F
        tabla.SetWidths(CalcularPesosDesdeGrilla(colsVis, grilla))

        Dim sumarCol(colCount - 1) As Boolean
        Dim sumas(colCount - 1) As Double
        For c As Integer = 0 To colCount - 1
            Dim hdr As String = colsVis(c).HeaderText
            sumarCol(c) = DebeSumarColumna(hdr) AndAlso Not esCal
            Dim cellHdr As New PdfPCell(New Phrase(hdr, fontHeader))
            cellHdr.BackgroundColor = bgHeader
            cellHdr.BorderColor = cDeep
            cellHdr.HorizontalAlignment = Element.ALIGN_CENTER
            cellHdr.VerticalAlignment = Element.ALIGN_MIDDLE
            cellHdr.Padding = If(colCount >= 13, 2.8F, 3.6F)
            tabla.AddCell(cellHdr)
        Next

        Dim rowCount As Integer = 0
        For i As Integer = 0 To grilla.RowCount - 1
            If grilla.Rows(i).IsNewRow Then Continue For
            Dim isAlt As Boolean = (rowCount Mod 2 = 1)
            For c As Integer = 0 To colCount - 1
                Dim col As DataGridViewColumn = colsVis(c)
                Dim rawVal As Object = grilla.Rows(i).Cells(col.Index).Value
                Dim texto As String = Utilitarios.FormatearValorParaPdfOTexto(rawVal, col.HeaderText)
                Dim numVal As Double
                If sumarCol(c) AndAlso IntentarParseNumero(rawVal, numVal) Then
                    sumas(c) += numVal
                End If
                Dim cell As New PdfPCell(New Phrase(texto, fontCell))
                If isAlt Then cell.BackgroundColor = bgRowAlt
                AplicarEstiloSemánticoCeldaPdf(cell, texto, col.HeaderText, esCal)
                cell.BorderColor = cBorder
                cell.HorizontalAlignment = ResolverAlineacionCelda(rawVal, col.HeaderText, esCal)
                cell.VerticalAlignment = Element.ALIGN_TOP
                cell.Padding = If(colCount >= 13, 2.2F, 2.8F)
                tabla.AddCell(cell)
            Next
            rowCount += 1
        Next

        If incluirTotales AndAlso rowCount > 0 Then
            For c As Integer = 0 To colCount - 1
                Dim txtTot As String = String.Empty
                Dim alignTot As Integer = Element.ALIGN_LEFT
                If c = 0 Then
                    txtTot = String.Format("TOTAL ({0:N0})", rowCount)
                    alignTot = Element.ALIGN_CENTER
                ElseIf sumarCol(c) Then
                    Dim esEntero As Boolean = (Math.Abs(sumas(c) - Math.Round(sumas(c))) < 0.0001)
                    txtTot = If(esEntero, sumas(c).ToString("N0"), sumas(c).ToString("N2"))
                    alignTot = Element.ALIGN_RIGHT
                End If
                Dim cellTot As New PdfPCell(New Phrase(txtTot, fontTotal))
                cellTot.BackgroundColor = bgTotal
                cellTot.BorderColor = cDeep
                cellTot.HorizontalAlignment = alignTot
                cellTot.VerticalAlignment = Element.ALIGN_MIDDLE
                cellTot.Padding = If(colCount >= 13, 2.8F, 3.2F)
                tabla.AddCell(cellTot)
            Next
        End If

        doc.Add(tabla)
    End Sub

    Public Shared Function ExportarGrillaAPdfCorporativo(ByVal grilla As DataGridView,
                                                        ByVal rutaArchivo As String,
                                                        ByVal titulo As String,
                                                        Optional ByVal subtitulo As String = "",
                                                        Optional ByVal horizontal As Boolean = True,
                                                        Optional ByVal kpisResumen As IList(Of KeyValuePair(Of String, String)) = Nothing) As Boolean
        If grilla Is Nothing Then Return False
        Dim secciones As New List(Of KeyValuePair(Of String, DataGridView)) From {
            New KeyValuePair(Of String, DataGridView)(String.Empty, grilla)
        }
        Return ExportarSeccionesAPdfCorporativo(secciones, rutaArchivo, titulo, subtitulo, horizontal, kpisResumen)
    End Function

    Public Shared Function ExportarSeccionesAPdfCorporativo(ByVal secciones As IEnumerable(Of KeyValuePair(Of String, DataGridView)),
                                                            ByVal rutaArchivo As String,
                                                            ByVal titulo As String,
                                                            Optional ByVal subtitulo As String = "",
                                                            Optional ByVal horizontal As Boolean = True,
                                                            Optional ByVal kpisResumen As IList(Of KeyValuePair(Of String, String)) = Nothing,
                                                            Optional ByVal planta As String = "") As Boolean
        If secciones Is Nothing OrElse String.IsNullOrWhiteSpace(rutaArchivo) Then Return False
        Dim lista As New List(Of KeyValuePair(Of String, DataGridView))()
        For Each sec In secciones
            If sec.Value IsNot Nothing AndAlso ObtenerColumnasVisibles(sec.Value).Count > 0 Then
                lista.Add(sec)
            End If
        Next
        If lista.Count = 0 Then Return False

        Dim dirDestino As String = Path.GetDirectoryName(rutaArchivo)
        If Not String.IsNullOrWhiteSpace(dirDestino) AndAlso Not Directory.Exists(dirDestino) Then
            Directory.CreateDirectory(dirDestino)
        End If
        Dim rutaTmp As String = Path.Combine(
            If(String.IsNullOrWhiteSpace(dirDestino), Path.GetTempPath(), dirDestino),
            Path.GetFileNameWithoutExtension(rutaArchivo) & ".~tmp_" & Guid.NewGuid().ToString("N").Substring(0, 8) & ".pdf")

        Try
            Dim rect As iTextSharp.text.Rectangle = If(horizontal, PageSize.A4.Rotate(), PageSize.A4)
            Using doc As New Document(rect, 18.0F, 18.0F, 64.0F, 30.0F),
                  fs As New FileStream(rutaTmp, FileMode.Create, FileAccess.Write, FileShare.None)
                Dim writer As PdfWriter = PdfWriter.GetInstance(doc, fs)
                Dim ev As New CabeceraPiePdfEvent(titulo, subtitulo, planta, ObtenerUsuarioActualTexto(), DateTime.Now, ObtenerLogoPngBytes())
                writer.PageEvent = ev
                doc.Open()
                Try
                    If kpisResumen IsNot Nothing AndAlso kpisResumen.Count > 0 Then
                        AgregarFranjaKpisPdf(doc, kpisResumen)
                    End If
                    For Each sec In lista
                        EscribirTablaPdfDesdeGrilla(doc, sec.Value, sec.Key, True)
                    Next
                Finally
                    If doc.IsOpen() Then doc.Close()
                End Try
            End Using

            File.Move(rutaTmp, rutaArchivo, True)
            Return File.Exists(rutaArchivo) AndAlso New FileInfo(rutaArchivo).Length > 0
        Catch ex As Exception
            Try
                If File.Exists(rutaTmp) Then File.Delete(rutaTmp)
            Catch
            End Try
            RegistroErrores.RegistrarError(ex, "ExportadorPdfCorporativo (Secciones)")
            Return False
        End Try
    End Function

    Public Shared Function ExportarTablasAPdfCorporativo(ByVal tablas As IEnumerable(Of KeyValuePair(Of String, DataTable)),
                                                         ByVal rutaArchivo As String,
                                                         ByVal titulo As String,
                                                         Optional ByVal subtitulo As String = "",
                                                         Optional ByVal horizontal As Boolean = True,
                                                         Optional ByVal kpisResumen As IList(Of KeyValuePair(Of String, String)) = Nothing,
                                                         Optional ByVal planta As String = "") As Boolean
        If tablas Is Nothing OrElse String.IsNullOrWhiteSpace(rutaArchivo) Then Return False
        Dim lista As New List(Of KeyValuePair(Of String, DataTable))()
        For Each tbl In tablas
            If tbl.Value IsNot Nothing AndAlso tbl.Value.Columns.Count > 0 Then
                lista.Add(tbl)
            End If
        Next
        If lista.Count = 0 Then Return False

        Dim dirDestino As String = Path.GetDirectoryName(rutaArchivo)
        If Not String.IsNullOrWhiteSpace(dirDestino) AndAlso Not Directory.Exists(dirDestino) Then
            Directory.CreateDirectory(dirDestino)
        End If
        Dim rutaTmp As String = Path.Combine(
            If(String.IsNullOrWhiteSpace(dirDestino), Path.GetTempPath(), dirDestino),
            Path.GetFileNameWithoutExtension(rutaArchivo) & ".~tmp_" & Guid.NewGuid().ToString("N").Substring(0, 8) & ".pdf")

        Try
            Dim rect As iTextSharp.text.Rectangle = If(horizontal, PageSize.A4.Rotate(), PageSize.A4)
            Using doc As New Document(rect, 18.0F, 18.0F, 64.0F, 30.0F),
                  fs As New FileStream(rutaTmp, FileMode.Create, FileAccess.Write, FileShare.None)
                Dim writer As PdfWriter = PdfWriter.GetInstance(doc, fs)
                Dim ev As New CabeceraPiePdfEvent(titulo, subtitulo, planta, ObtenerUsuarioActualTexto(), DateTime.Now, ObtenerLogoPngBytes())
                writer.PageEvent = ev
                doc.Open()
                Try
                    If kpisResumen IsNot Nothing AndAlso kpisResumen.Count > 0 Then
                        AgregarFranjaKpisPdf(doc, kpisResumen)
                    End If
                    For Each tbl In lista
                        If writer.GetVerticalPosition(True) < 115.0F Then
                            doc.NewPage()
                        End If
                        EscribirTablaPdfDesdeDataTable(doc, tbl.Value, tbl.Key, True)
                    Next
                Finally
                    If doc.IsOpen() Then doc.Close()
                End Try
            End Using

            File.Move(rutaTmp, rutaArchivo, True)
            Return File.Exists(rutaArchivo) AndAlso New FileInfo(rutaArchivo).Length > 0
        Catch ex As Exception
            Try
                If File.Exists(rutaTmp) Then File.Delete(rutaTmp)
            Catch
            End Try
            RegistroErrores.RegistrarError(ex, "ExportadorPdfCorporativo (Tablas)")
            Return False
        End Try
    End Function

    Public Shared Function ExportarDataTableInfOtAPdf(ByVal dt As DataTable,
                                                       ByVal rutaArchivo As String,
                                                       ByVal titulo As String,
                                                       ByVal subtitulo As String,
                                                       ByVal planta As String) As Boolean
        If dt Is Nothing OrElse dt.Columns.Count = 0 OrElse String.IsNullOrWhiteSpace(rutaArchivo) Then Return False
        Dim totalRegistros As Integer = dt.Rows.Count
        Dim totalDetHrs As Double = 0.0
        Dim colDetIdx As Integer = -1
        For c As Integer = 0 To dt.Columns.Count - 1
            Dim cap As String = If(String.IsNullOrWhiteSpace(dt.Columns(c).Caption), dt.Columns(c).ColumnName, dt.Columns(c).Caption)
            If cap.IndexOf("Tiempo", StringComparison.OrdinalIgnoreCase) >= 0 OrElse cap.IndexOf("Detencion(Hrs)", StringComparison.OrdinalIgnoreCase) >= 0 Then
                colDetIdx = c
                Exit For
            End If
        Next
        If colDetIdx >= 0 Then
            For Each r As DataRow In dt.Rows
                Dim v As Double
                If IntentarParseNumero(r(colDetIdx), v) Then totalDetHrs += v
            Next
        End If
        Dim promDet As Double = If(totalRegistros > 0, totalDetHrs / totalRegistros, 0.0)
        Dim kpis As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Total OTs", totalRegistros.ToString("N0")),
            New KeyValuePair(Of String, String)("Total Detención (Hrs)", totalDetHrs.ToString("N2")),
            New KeyValuePair(Of String, String)("Promedio Det. (Hrs)", promDet.ToString("N2")),
            New KeyValuePair(Of String, String)("Planta", If(String.IsNullOrWhiteSpace(planta), "Todas", planta))
        }
        Dim lista As New List(Of KeyValuePair(Of String, DataTable)) From {
            New KeyValuePair(Of String, DataTable)("Listado de Órdenes de Trabajo", dt)
        }
        Return ExportarTablasAPdfCorporativo(lista, rutaArchivo, titulo, subtitulo, True, kpis, planta)
    End Function

    Private NotInheritable Class CabeceraPiePdfEvent
        Inherits PdfPageEventHelper

        Private ReadOnly _titulo As String
        Private ReadOnly _subtitulo As String
        Private ReadOnly _planta As String
        Private ReadOnly _usuario As String
        Private ReadOnly _fecha As DateTime
        Private ReadOnly _logoBytes As Byte()

        Private _tplTotalPaginas As PdfTemplate
        Private _totalPaginasVistas As Integer = 0
        Private _fontBase As BaseFont
        Private _fontBold As BaseFont
        Private _logoImg As iTextSharp.text.Image

        Public Sub New(ByVal titulo As String,
                       ByVal subtitulo As String,
                       ByVal planta As String,
                       ByVal usuario As String,
                       ByVal fecha As DateTime,
                       ByVal logoBytes As Byte())
            _titulo = If(titulo, "INFORME DE MANTENCIÓN").Trim()
            _subtitulo = If(subtitulo, String.Empty).Trim()
            _planta = If(planta, String.Empty).Trim()
            _usuario = If(usuario, "Sistema").Trim()
            _fecha = fecha
            _logoBytes = logoBytes
        End Sub

        Public Overrides Sub OnOpenDocument(ByVal writer As PdfWriter, ByVal document As Document)
            _fontBase = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED)
            _fontBold = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED)
            _tplTotalPaginas = writer.DirectContent.CreateTemplate(38.0F, 14.0F)
            If _logoBytes IsNot Nothing AndAlso _logoBytes.Length > 0 Then
                Try
                    _logoImg = iTextSharp.text.Image.GetInstance(_logoBytes)
                Catch
                    _logoImg = Nothing
                End Try
            End If
        End Sub

        Public Overrides Sub OnEndPage(ByVal writer As PdfWriter, ByVal document As Document)
            Dim cb As PdfContentByte = writer.DirectContent
            Dim pageSize As iTextSharp.text.Rectangle = document.PageSize
            Dim anchoUtil As Single = pageSize.Width - document.LeftMargin - document.RightMargin
            _totalPaginasVistas = Math.Max(_totalPaginasVistas, writer.PageNumber)

            ' Cabecera corporativa superior
            Try
                Dim cDeep As BaseColor = BaseColorDe(Utilitarios.ColorDeepNavy)
                Dim cPrim As BaseColor = BaseColorDe(Utilitarios.ColorPrimario)
                Dim cSub As New BaseColor(71, 85, 105)

                Dim tblHdr As New PdfPTable(3)
                tblHdr.TotalWidth = anchoUtil
                tblHdr.SetWidths(New Single() {11.0F, 63.0F, 26.0F})

                Dim fComp As New iTextSharp.text.Font(_fontBold, 8.2F, iTextSharp.text.Font.NORMAL, cPrim)
                Dim fTit As New iTextSharp.text.Font(_fontBold, 10.5F, iTextSharp.text.Font.NORMAL, cDeep)
                Dim fMeta As New iTextSharp.text.Font(_fontBase, 7.2F, iTextSharp.text.Font.NORMAL, cSub)

                Dim cellLogo As PdfPCell
                If _logoImg IsNot Nothing Then
                    Dim imgCopy As iTextSharp.text.Image = iTextSharp.text.Image.GetInstance(_logoImg)
                    imgCopy.ScaleToFit(76.0F, 34.0F)
                    cellLogo = New PdfPCell(imgCopy)
                Else
                    cellLogo = New PdfPCell(New Phrase("CAMBIASO", fComp))
                End If
                cellLogo.Border = PdfPCell.NO_BORDER
                cellLogo.VerticalAlignment = Element.ALIGN_MIDDLE
                cellLogo.HorizontalAlignment = Element.ALIGN_LEFT
                cellLogo.Padding = 1.0F
                tblHdr.AddCell(cellLogo)

                Dim phMid As New Phrase()
                phMid.Add(New Chunk("CAMBIASO HNOS. S.A.C. — DEPARTAMENTO DE MANTENCIÓN INDUSTRIAL" & Environment.NewLine, fComp))
                phMid.Add(New Chunk(_titulo & Environment.NewLine, fTit))
                Dim lineaMeta As String = _subtitulo
                If Not String.IsNullOrWhiteSpace(_planta) AndAlso lineaMeta.IndexOf(_planta, StringComparison.OrdinalIgnoreCase) < 0 Then
                    lineaMeta = If(String.IsNullOrWhiteSpace(lineaMeta), "Planta: " & _planta, "Planta: " & _planta & "   |   " & lineaMeta)
                End If
                If Not String.IsNullOrWhiteSpace(lineaMeta) Then
                    phMid.Add(New Chunk(lineaMeta, fMeta))
                End If
                Dim cellMid As New PdfPCell(phMid)
                cellMid.Border = PdfPCell.NO_BORDER
                cellMid.VerticalAlignment = Element.ALIGN_MIDDLE
                cellMid.PaddingLeft = 6.0F
                tblHdr.AddCell(cellMid)

                Dim phRight As New Phrase()
                phRight.Add(New Chunk("Emitido: " & _fecha.ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture) & Environment.NewLine, fMeta))
                phRight.Add(New Chunk("Usuario: " & _usuario & Environment.NewLine, fMeta))
                phRight.Add(New Chunk("Formato: A4", fMeta))
                Dim cellRight As New PdfPCell(phRight)
                cellRight.Border = PdfPCell.NO_BORDER
                cellRight.VerticalAlignment = Element.ALIGN_MIDDLE
                cellRight.HorizontalAlignment = Element.ALIGN_RIGHT
                tblHdr.AddCell(cellRight)

                tblHdr.WriteSelectedRows(0, -1, document.LeftMargin, pageSize.Height - 10.0F, cb)

                cb.SaveState()
                cb.SetColorStroke(cPrim)
                cb.SetLineWidth(1.2F)
                cb.MoveTo(document.LeftMargin, pageSize.Height - 56.0F)
                cb.LineTo(pageSize.Width - document.RightMargin, pageSize.Height - 56.0F)
                cb.Stroke()
                cb.RestoreState()
            Catch
            End Try

            ' Pie de página corporativo ("Página X de Y")
            Try
                Dim yPie As Single = document.BottomMargin - 16.0F
                cb.SaveState()
                cb.SetColorStroke(BaseColorDe(Utilitarios.ColorBordeGrilla))
                cb.SetLineWidth(0.75F)
                cb.MoveTo(document.LeftMargin, yPie + 10.0F)
                cb.LineTo(pageSize.Width - document.RightMargin, yPie + 10.0F)
                cb.Stroke()

                cb.BeginText()
                cb.SetColorFill(New BaseColor(71, 85, 105))
                cb.SetFontAndSize(_fontBase, 7.2F)
                cb.SetTextMatrix(document.LeftMargin, yPie)
                cb.ShowText("Cambiaso Hnos. S.A.C. — Sistema de Gestión de Mantención")
                cb.EndText()

                Dim txtPag As String = String.Format("Página {0} de ", writer.PageNumber)
                Dim lenTxt As Single = _fontBase.GetWidthPoint(txtPag, 7.4F)
                Dim xTotalSlot As Single = pageSize.Width - document.RightMargin - 16.0F
                cb.BeginText()
                cb.SetFontAndSize(_fontBase, 7.4F)
                cb.SetTextMatrix(xTotalSlot - lenTxt, yPie)
                cb.ShowText(txtPag)
                cb.EndText()
                cb.AddTemplate(_tplTotalPaginas, xTotalSlot, yPie)
                cb.RestoreState()
            Catch
            End Try
        End Sub

        Public Overrides Sub OnCloseDocument(ByVal writer As PdfWriter, ByVal document As Document)
            If _tplTotalPaginas Is Nothing Then Exit Sub
            Try
                _tplTotalPaginas.BeginText()
                _tplTotalPaginas.SetColorFill(New BaseColor(71, 85, 105))
                _tplTotalPaginas.SetFontAndSize(_fontBase, 7.4F)
                _tplTotalPaginas.SetTextMatrix(0.0F, 0.0F)
                _tplTotalPaginas.ShowText(Math.Max(1, _totalPaginasVistas).ToString())
                _tplTotalPaginas.EndText()
            Catch
            End Try
        End Sub
    End Class
End Class
