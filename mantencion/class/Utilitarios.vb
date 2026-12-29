Imports Microsoft.Data.SqlClient
Imports System.Diagnostics
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.Win32

Public Class Utilitarios

    ' Paleta corporativa unificada con los mockups oficiales:
    ' #0F2D44 · #025E87 · #0191B3 · #66C9D3 · #A0C5CF · #DDE7E8 · #E5EBEB · #F2F6F6
    Public Shared ReadOnly ColorDeepNavy As Color = Color.FromArgb(15, 45, 68)             ' Azul marino profundo (#0F2D44) - barra superior y títulos
    Public Shared ReadOnly ColorPrimario As Color = Color.FromArgb(2, 94, 135)            ' Azul petróleo (#025E87) - botones primarios, encabezados, estado
    Public Shared ReadOnly ColorSecundario As Color = Color.FromArgb(1, 145, 179)         ' Azul cian (#0191B3) - acentos, bordes y hover primario
    Public Shared ReadOnly ColorAcento As Color = Color.FromArgb(102, 201, 211)           ' Turquesa (#66C9D3) - destacados en barra oscura
    Public Shared ReadOnly ColorGrisAzulado As Color = Color.FromArgb(160, 197, 207)      ' Gris azulado (#A0C5CF)
    Public Shared ReadOnly ColorMdiFondo As Color = Color.FromArgb(221, 231, 232)         ' Fondo limpio del escritorio MDI (#DDE7E8)
    Public Shared ReadOnly ColorFondoForm As Color = Color.FromArgb(229, 235, 235)        ' Gris niebla (#E5EBEB) - fondo formularios y GroupBox
    Public Shared ReadOnly ColorFondoPanel As Color = Color.FromArgb(242, 246, 246)       ' Superficie clara para pestañas y tarjetas (#F2F6F6)
    Public Shared ReadOnly ColorFondoInput As Color = Color.White                         ' Campos editables (#FFFFFF)
    Public Shared ReadOnly ColorFondoFoco As Color = Color.FromArgb(224, 244, 246)        ' Tinte turquesa al enfocar (#E0F4F6)
    Public Shared ReadOnly ColorFondoSoloLectura As Color = Color.FromArgb(215, 230, 234) ' Tinte gris azulado solo lectura (#D7E6EA)
    Public Shared ReadOnly ColorTextoPrincipal As Color = Color.FromArgb(15, 23, 42)      ' Texto principal alto contraste (#0F172A)
    Public Shared ReadOnly ColorTextoDestacado As Color = Color.FromArgb(185, 28, 28)     ' Rojo legible para alertas y eliminar (#B91C1C)
    Public Shared ReadOnly ColorFilaAlterna As Color = Color.FromArgb(234, 243, 245)      ' Zebra suave (#EAF3F5)
    Public Shared ReadOnly ColorSeleccion As Color = Color.FromArgb(160, 197, 207)        ' Selección (#A0C5CF)
    Public Shared ReadOnly ColorTextoSeleccion As Color = Color.FromArgb(15, 23, 42)      ' Texto sobre selección (#0F172A)
    Public Shared ReadOnly ColorNodoActivo As Color = Color.FromArgb(179, 228, 233)       ' Tinte turquesa para nodo activo (#B3E4E9)
    Public Shared ReadOnly ColorBotonHover As Color = Color.FromArgb(217, 241, 244)       ' Hover de botones secundarios (#D9F1F4)
    Public Shared ReadOnly ColorBotonSecundarioBorde As Color = Color.FromArgb(148, 184, 196) ' Borde sutil secundario (#94B8C4)
    Public Shared ReadOnly ColorBotonEliminarFondo As Color = Color.FromArgb(255, 241, 242)   ' Fondo suave destructivo (#FFF1F2)
    Public Shared ReadOnly ColorBotonEliminarBorde As Color = Color.FromArgb(244, 63, 94)    ' Borde destructivo (#F43F5E)
    Public Shared ReadOnly ColorBotonEliminarHover As Color = Color.FromArgb(255, 228, 230)   ' Hover destructivo (#FFE4E6)

    ' Colores semánticos centralizados (eliminación de valores hardcodeados en todo el proyecto)
    Public Shared ReadOnly ColorBordeGrilla As Color = Color.FromArgb(200, 218, 223)      ' Bordes de celdas en DataGridView (#C8DEDF)
    Public Shared ReadOnly ColorGanttBarra As Color = Color.FromArgb(220, 38, 38)         ' Barra de actividades en Carta Gantt (#DC2626)
    Public Shared ReadOnly ColorErrorInput As Color = Color.FromArgb(255, 232, 232)       ' Resaltado de búsqueda no encontrada (#FFE8E8)
    Public Shared ReadOnly ColorTextoAtenuado As Color = Color.FromArgb(120, 140, 150)    ' Texto secundario / leyendas (#788C96)
    Public Shared ReadOnly ColorTurnoNocheFondo As Color = Color.FromArgb(186, 230, 253)  ' Fondo Turno Noche (#BAE6FD)
    Public Shared ReadOnly ColorTurnoNocheTexto As Color = Color.FromArgb(12, 74, 110)    ' Texto Turno Noche (#0C4A6E)
    Public Shared ReadOnly ColorTurnoMananaFondo As Color = Color.FromArgb(187, 247, 208) ' Fondo Turno Mañana (#BBF7D0)
    Public Shared ReadOnly ColorTurnoMananaTexto As Color = Color.FromArgb(20, 83, 45)    ' Texto Turno Mañana (#14532D)
    Public Shared ReadOnly ColorTurnoTardeFondo As Color = Color.FromArgb(254, 215, 170)  ' Fondo Turno Tarde (#FED7AA)
    Public Shared ReadOnly ColorTurnoTardeTexto As Color = Color.FromArgb(124, 45, 18)    ' Texto Turno Tarde (#7C2D12)

    ''' <summary>
    ''' Escapa un texto para usarlo dentro de un LIKE de DataView.RowFilter.
    ''' </summary>
    Public Shared Function EscaparLike(ByVal texto As String) As String
        If String.IsNullOrEmpty(texto) Then Return ""
        Dim sb As New System.Text.StringBuilder(texto.Length + 8)
        For Each c As Char In texto
            Select Case c
                Case "'"c : sb.Append("''")
                Case "["c, "]"c, "*"c, "%"c : sb.Append("[").Append(c).Append("]")
                Case Else : sb.Append(c)
            End Select
        Next
        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Genera un nombre de archivo corporativo estandarizado sin caracteres inválidos:
    ''' Cambiaso_Mantencion_TipoInforme_YYYYMMDD_HHMM.ext
    ''' </summary>
    Public Shared Function GenerarNombreArchivoCorporativo(ByVal tipoInforme As String, ByVal extension As String) As String
        Dim limpio As String = If(String.IsNullOrWhiteSpace(tipoInforme), "Informe", tipoInforme.Trim())
        For Each c As Char In Path.GetInvalidFileNameChars()
            limpio = limpio.Replace(c, "_"c)
        Next
        limpio = limpio.Replace(" "c, "_"c)
        While limpio.Contains("__")
            limpio = limpio.Replace("__", "_")
        End While
        limpio = limpio.Trim("_"c)
        If limpio.Length > 48 Then limpio = limpio.Substring(0, 48).Trim("_"c)
        If String.IsNullOrEmpty(limpio) Then limpio = "Informe"
        If Not limpio.StartsWith("Cambiaso_Mantencion_", StringComparison.OrdinalIgnoreCase) Then
            limpio = "Cambiaso_Mantencion_" & limpio
        End If
        Dim extLimpia As String = If(String.IsNullOrWhiteSpace(extension), "xlsx", extension.Trim().TrimStart("."c).ToLowerInvariant())
        Return String.Format("{0}_{1}.{2}", limpio, DateTime.Now.ToString("yyyyMMdd_HHmm", Globalization.CultureInfo.InvariantCulture), extLimpia)
    End Function

    ''' <summary>
    ''' Solicita al usuario la ruta donde guardar el archivo PDF corporativo (.pdf).
    ''' </summary>
    Public Shared Function SolicitarRutaGuardadoPdf(Optional ByVal prefijoNombre As String = "Informe_Mantencion") As String
        Using sfd As New SaveFileDialog()
            sfd.Title = "Guardar Informe en PDF"
            sfd.Filter = "Documento PDF (*.pdf)|*.pdf"
            sfd.DefaultExt = "pdf"
            sfd.AddExtension = True
            sfd.OverwritePrompt = True
            sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            sfd.FileName = GenerarNombreArchivoCorporativo(prefijoNombre, "pdf")

            If sfd.ShowDialog() = DialogResult.OK Then
                Return sfd.FileName
            End If
        End Using
        Return String.Empty
    End Function

    ''' <summary>
    ''' Localiza de forma determinista la ruta física de una plantilla Excel (.xls)
    ''' buscando en el subdirectorio plantillas, directorio base y rutas de instalación (con tolerancia a mayúsculas/minúsculas).
    ''' </summary>
    Public Shared Function ObtenerRutaPlantilla(ByVal nombrePlantilla As String) As String
        If String.IsNullOrWhiteSpace(nombrePlantilla) Then Return String.Empty

        Dim soloNombre As String = Path.GetFileName(nombrePlantilla)
        Dim asmLoc As String = GetType(Utilitarios).Assembly.Location
        Dim asmDir As String = If(String.IsNullOrEmpty(asmLoc), AppContext.BaseDirectory, Path.GetDirectoryName(asmLoc))
        Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
        Dim appDir As String = Application.StartupPath

        Dim candidatos As String() = {
            Path.Combine(asmDir, "plantillas", soloNombre),
            Path.Combine(baseDir, "plantillas", soloNombre),
            Path.Combine(appDir, "plantillas", soloNombre),
            Path.Combine(asmDir, soloNombre),
            Path.Combine(baseDir, soloNombre),
            Path.Combine(appDir, soloNombre),
            Path.Combine(asmDir, "..\..\plantillas", soloNombre),
            Path.Combine(baseDir, "..\..\plantillas", soloNombre)
        }

        For Each ruta In candidatos
            If Not String.IsNullOrEmpty(ruta) AndAlso File.Exists(ruta) Then Return Path.GetFullPath(ruta)
        Next

        ' Respaldo insensible a mayúsculas/minúsculas en búsqueda de plantillas locales
        Dim carpetas As String() = {
            Path.Combine(asmDir, "plantillas"),
            Path.Combine(baseDir, "plantillas"),
            Path.Combine(appDir, "plantillas"),
            asmDir,
            baseDir,
            appDir
        }
        For Each carpeta In carpetas
            Try
                If Not String.IsNullOrEmpty(carpeta) AndAlso Directory.Exists(carpeta) Then
                    For Each archivo As String In Directory.GetFiles(carpeta, "*.xls")
                        If String.Equals(Path.GetFileName(archivo), soloNombre, StringComparison.OrdinalIgnoreCase) Then
                            Return Path.GetFullPath(archivo)
                        End If
                    Next
                End If
            Catch
            End Try
        Next

        Return String.Empty
    End Function

    ''' <summary>
    ''' Inicializa un par de DateTimePicker al rango por defecto del sistema: ayer (hoy - 1 día) hasta hoy.
    ''' </summary>
    Public Shared Sub InicializarRangoPorDefecto(ByVal dtpDesde As DateTimePicker, ByVal dtpHasta As DateTimePicker)
        Dim hoy As DateTime = DateTime.Today
        Dim ayer As DateTime = hoy.AddDays(-1)
        If dtpHasta IsNot Nothing Then
            Dim fFin As DateTime = hoy
            If fFin < dtpHasta.MinDate Then fFin = dtpHasta.MinDate
            If fFin > dtpHasta.MaxDate Then fFin = dtpHasta.MaxDate
            dtpHasta.Value = fFin
        End If
        If dtpDesde IsNot Nothing Then
            Dim fIni As DateTime = ayer
            If fIni < dtpDesde.MinDate Then fIni = dtpDesde.MinDate
            If fIni > dtpDesde.MaxDate Then fIni = dtpDesde.MaxDate
            dtpDesde.Value = fIni
        End If
    End Sub

    ''' <summary>
    ''' Verifica que la fecha Desde sea menor o igual que la fecha Hasta.
    ''' </summary>
    Public Shared Function ValidarRangoFechas(ByVal dtpDesde As DateTimePicker, ByVal dtpHasta As DateTimePicker, Optional ByVal mostrarAviso As Boolean = True) As Boolean
        If dtpDesde Is Nothing OrElse dtpHasta Is Nothing Then Return True
        If dtpDesde.Value.Date > dtpHasta.Value.Date Then
            If mostrarAviso Then
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'." & Environment.NewLine & "Corrija el rango de fechas antes de consultar o exportar.", "Rango de Fechas Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
            dtpDesde.Focus()
            Return False
        End If
        Return True
    End Function

    ''' <summary>
    Private Shared Sub IntentarEliminarArchivoSeguro(ByVal ruta As String)
        If String.IsNullOrWhiteSpace(ruta) Then Exit Sub
        Try
            If File.Exists(ruta) Then File.Delete(ruta)
        Catch
        End Try
    End Sub

    Private Shared ReadOnly _extensionesDocumentoPermitidas As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        ".pdf", ".xls", ".xlsx", ".csv", ".txt", ".log", ".rtf"
    }

    ''' <summary>
    ''' Abre un documento de salida seguro con la aplicación predeterminada de Windows en .NET 11.
    ''' </summary>
    Public Shared Sub AbrirDocumento(ByVal ruta As String)
        If String.IsNullOrWhiteSpace(ruta) OrElse Not File.Exists(ruta) Then Exit Sub
        Dim rutaFull As String = Path.GetFullPath(ruta)
        Dim ext As String = Path.GetExtension(rutaFull)
        If String.IsNullOrEmpty(ext) OrElse Not _extensionesDocumentoPermitidas.Contains(ext) Then Exit Sub
        Try
            Dim psi As New ProcessStartInfo(rutaFull) With {.UseShellExecute = True}
            Process.Start(psi)
        Catch
            Try
                Dim psi As New ProcessStartInfo("explorer.exe") With {.UseShellExecute = False}
                psi.ArgumentList.Add(rutaFull)
                Process.Start(psi)
            Catch
            End Try
        End Try
    End Sub

    Private Shared Function CalcularPesosColumnasPdf(ByVal colsVis As List(Of DataGridViewColumn), ByVal grilla As DataGridView) As Single()
        Dim n As Integer = colsVis.Count
        Dim pesos(n - 1) As Single
        Dim muestraMax As Integer = Math.Min(grilla.RowCount - 1, 80)

        For c As Integer = 0 To n - 1
            Dim col As DataGridViewColumn = colsVis(c)
            Dim headerLen As Integer = If(col.HeaderText, "").Trim().Length
            Dim maxDataLen As Integer = headerLen
            For r As Integer = 0 To muestraMax
                If grilla.Rows(r).IsNewRow Then Continue For
                Dim v As Object = grilla.Rows(r).Cells(col.Index).Value
                If v IsNot Nothing AndAlso Not IsDBNull(v) Then
                    Dim l As Integer = v.ToString().Trim().Length
                    If l > maxDataLen Then maxDataLen = l
                End If
            Next

            Dim anchoBase As Single = Math.Max(32.0F, Math.Min(260.0F, CSng(col.Width)))
            Dim pesoContenido As Single = Math.Max(6.0F, Math.Min(42.0F, headerLen * 1.1F + Math.Min(maxDataLen, 45) * 0.65F))
            pesos(c) = Math.Max(22.0F, Math.Min(220.0F, (anchoBase * 0.55F) + (pesoContenido * 2.2F)))
        Next
        Return pesos
    End Function

    ''' <summary>
    ''' Exporta el contenido visible de un DataGridView directamente a un archivo PDF utilizando iTextSharp.
    ''' Solución 100% nativa con ajuste completo a ancho horizontal en hoja Carta/Letter Landscape.
    ''' </summary>
    Private Shared Function ObtenerColumnasVisiblesOrdenadas(ByVal grilla As DataGridView) As List(Of DataGridViewColumn)
        Dim colsVis As New List(Of DataGridViewColumn)()
        If grilla Is Nothing Then Return colsVis
        For Each col As DataGridViewColumn In grilla.Columns
            If col.Visible AndAlso Not String.Equals(col.Name, "colSelGantt", StringComparison.OrdinalIgnoreCase) Then colsVis.Add(col)
        Next
        colsVis.Sort(Function(a, b) a.DisplayIndex.CompareTo(b.DisplayIndex))
        Return colsVis
    End Function

    ''' <summary>
    ''' Exporta cualquier DataGridView directamente a un archivo PDF corporativo usando iTextSharp, sin dependencias externas.
    ''' </summary>
    Public Shared Function ExportarGrillaAPdf(ByVal grilla As DataGridView, ByVal rutaArchivo As String, ByVal titulo As String, Optional ByVal subtitulo As String = "") As Boolean
        Return ExportadorPdfCorporativo.ExportarGrillaAPdfCorporativo(grilla, rutaArchivo, titulo, subtitulo, True)
    End Function

    ''' <summary>
    ''' Exporta múltiples grillas (DataGridView + subtítulo de sección) en un solo documento PDF corporativo tamaño A4 usando ExportadorPdfCorporativo.
    ''' </summary>
    Public Shared Function ExportarGrillasAPdfNativo(ByVal secciones As IEnumerable(Of KeyValuePair(Of String, DataGridView)), ByVal rutaArchivo As String, ByVal titulo As String, Optional ByVal subtituloGeneral As String = "") As Boolean
        Return ExportadorPdfCorporativo.ExportarSeccionesAPdfCorporativo(secciones, rutaArchivo, titulo, subtituloGeneral, True)
    End Function

    ''' <summary>
    ''' Solicita al usuario la ruta donde guardar un archivo Excel nativo (.xls).
    ''' </summary>
    Public Shared Function SolicitarRutaGuardadoExcel(Optional ByVal prefijoNombre As String = "Informe_Mantencion") As String
        Using sfd As New SaveFileDialog()
            sfd.Title = "Guardar Informe en Excel (.xlsx)"
            sfd.Filter = "Libro Excel (*.xlsx)|*.xlsx"
            sfd.DefaultExt = "xlsx"
            sfd.AddExtension = True
            sfd.OverwritePrompt = True
            sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            sfd.FileName = GenerarNombreArchivoCorporativo(prefijoNombre, "xlsx")
            If sfd.ShowDialog() = DialogResult.OK Then
                Return sfd.FileName
            End If
        End Using
        Return String.Empty
    End Function

    Public Shared UltimaExportacionCancelada As Boolean = False

    Public Shared Function ExportarGrillasAExcelNativo(ByVal hojas As IEnumerable(Of KeyValuePair(Of String, DataGridView)), ByVal prefijoNombre As String, ByVal tituloInforme As String, Optional ByVal subtitulo As String = "") As Boolean
        UltimaExportacionCancelada = False
        If hojas Is Nothing Then Return False
        Dim ruta As String = SolicitarRutaGuardadoExcel(prefijoNombre)
        If String.IsNullOrEmpty(ruta) Then
            UltimaExportacionCancelada = True
            Return False
        End If
        Return ExportarGrillasAExcelNativoARuta(hojas, ruta, tituloInforme, subtitulo, False)
    End Function

    ''' <summary>
    ''' Genera un libro Excel genuino (.xlsx / OpenXML) mediante ClosedXML con logotipo corporativo, tablas estructuradas,
    ''' autofiltro, totales verificados, fechas ISO tipadas y configuración de impresión A4.
    ''' </summary>
    Public Shared Function ExportarGrillasAExcelNativoARuta(ByVal hojas As IEnumerable(Of KeyValuePair(Of String, DataGridView)), ByVal ruta As String, ByVal tituloInforme As String, Optional ByVal subtitulo As String = "", Optional ByVal silencioso As Boolean = False) As Boolean
        UltimaExportacionCancelada = False
        Return ExportadorXlsxCorporativo.ExportarGrillasAXlsx(hojas, ruta, tituloInforme, subtitulo, silencioso, True, False)
    End Function

    Public Shared Function ExportarGrillaAExcelNativo(ByVal grilla As DataGridView, ByVal prefijoNombre As String, ByVal tituloInforme As String, Optional ByVal subtitulo As String = "") As Boolean
        If grilla Is Nothing Then Return False
        Dim hojas As New List(Of KeyValuePair(Of String, DataGridView)) From {
            New KeyValuePair(Of String, DataGridView)("Informe", grilla)
        }
        Return ExportarGrillasAExcelNativo(hojas, prefijoNombre, tituloInforme, subtitulo)
    End Function

    ''' <summary>
    ''' Neutraliza fórmulas DDE/Excel en cadenas de texto provenientes de base de datos o entrada de usuario.
    ''' </summary>
    Public Shared Function SanitizarValorExcel(ByVal valor As Object) As Object
        If valor Is Nothing OrElse IsDBNull(valor) Then Return String.Empty
        If TypeOf valor Is String Then
            Dim s As String = DirectCast(valor, String)
            If s.Length > 0 Then
                Dim sb As New System.Text.StringBuilder(s.Length)
                For Each ch As Char In s
                    Dim code As Integer = AscW(ch)
                    If code >= &H20 OrElse code = &H9 OrElse code = &HA OrElse code = &HD Then
                        sb.Append(ch)
                    End If
                Next
                s = sb.ToString()
            End If
            If s.Length > 0 Then
                Dim primero As Char = s(0)
                If primero = ChrW(9) OrElse primero = ChrW(10) OrElse primero = ChrW(13) Then
                    Return "'" & s
                End If
                Dim trimmed As String = s.TrimStart()
                If trimmed.Length > 0 Then
                    Dim pTrim As Char = trimmed(0)
                    If pTrim = "="c OrElse pTrim = "+"c OrElse pTrim = "-"c OrElse pTrim = "@"c OrElse pTrim = ChrW(9) OrElse pTrim = ChrW(10) OrElse pTrim = ChrW(13) Then
                        Return "'" & s
                    End If
                End If
            End If
            Return s
        End If
        Return valor
    End Function

    ''' <summary>
    ''' Activa DoubleBuffering en controles (DataGridView, TreeView, Panel) para eliminar el parpadeo y acelerar el renderizado.
    ''' </summary>
    Public Shared Sub HabilitarDobleBuffer(ByVal ctrl As Control)
        If ctrl Is Nothing Then Exit Sub
        Try
            Dim prop As PropertyInfo = ctrl.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
            If prop IsNot Nothing Then
                prop.SetValue(ctrl, True, Nothing)
            End If
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Configura un TreeView con estilos visuales modernos acordes a la paleta corporativa:
    ''' doble búfer, selección persistente sin atenuación y renderizado nativo 100% perfecto
    ''' para casillas de verificación (CheckBoxes), sangría y espacios.
    ''' </summary>
    Public Shared Sub ConfigurarTreeViewModerno(ByVal tv As TreeView)
        If tv Is Nothing Then Exit Sub
        HabilitarDobleBuffer(tv)
        tv.HideSelection = False
        tv.DrawMode = TreeViewDrawMode.Normal
        tv.BackColor = Color.White
        tv.ForeColor = ColorTextoPrincipal
        tv.LineColor = ColorSecundario
        RemoveHandler tv.BeforeExpand, AddressOf Nodo.AlExpandirNodoDiferido
        AddHandler tv.BeforeExpand, AddressOf Nodo.AlExpandirNodoDiferido
    End Sub

    Public Const FormatoFechaExcelCom As String = "dd-mm-yyyy"
    Public Const FormatoFechaHoraExcelCom As String = "dd-mm-yyyy hh:mm"
    Public Const FormatoFechaMostrar As String = "dd-MM-yyyy"
    Public Const FormatoFechaHoraMostrar As String = "dd-MM-yyyy HH:mm"

    ''' <summary>
    ''' Convierte un número de columna base 1 en su letra de columna Excel (1 -> A, 27 -> AA).
    ''' </summary>
    Public Shared Function ObtenerLetraColumnaExcel(ByVal colNum As Integer) As String
        Dim dividend As Integer = Math.Max(1, colNum)
        Dim colName As String = String.Empty
        While dividend > 0
            Dim modulo As Integer = (dividend - 1) Mod 26
            colName = ChrW(65 + modulo) & colName
            dividend = CInt((dividend - modulo) \ 26)
        End While
        Return colName
    End Function

    ''' <summary>
    ''' Devuelve True si el valor es un tipo numérico de .NET apto para enviarse como número real a Excel/XML.
    ''' </summary>
    Public Shared Function EsValorNumericoRealParaExcel(ByVal valor As Object) As Boolean
        If valor Is Nothing OrElse IsDBNull(valor) Then Return False
        Return TypeOf valor Is Byte OrElse TypeOf valor Is SByte OrElse
               TypeOf valor Is Int16 OrElse TypeOf valor Is UInt16 OrElse
               TypeOf valor Is Int32 OrElse TypeOf valor Is UInt32 OrElse
               TypeOf valor Is Int64 OrElse TypeOf valor Is UInt64 OrElse
               TypeOf valor Is Single OrElse TypeOf valor Is Double OrElse
               TypeOf valor Is Decimal
    End Function

    ''' <summary>
    ''' Formatea de manera uniforme un valor de celda para PDF, HTML, SpreadsheetML o vista previa de impresión.
    ''' </summary>
    Public Shared Function FormatearValorParaPdfOTexto(ByVal valor As Object, Optional ByVal nombreColumna As String = "") As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return String.Empty
        Dim colIndicaHora As Boolean = (Not String.IsNullOrEmpty(nombreColumna) AndAlso nombreColumna.IndexOf("Hora", StringComparison.OrdinalIgnoreCase) >= 0)
        If TypeOf valor Is DateTime Then
            Dim dt As DateTime = SafeSqlDateTime(DirectCast(valor, DateTime))
            Dim incluirHora As Boolean = colIndicaHora OrElse (dt.TimeOfDay <> TimeSpan.Zero)
            Return dt.ToString(If(incluirHora, FormatoFechaHoraMostrar, FormatoFechaMostrar), Globalization.CultureInfo.InvariantCulture)
        End If
        If TypeOf valor Is String Then
            Dim s As String = DirectCast(valor, String).Trim()
            Dim dtParsed As DateTime
            Dim tieneHora As Boolean
            If TryParseFechaParaExportExcel(s, dtParsed, tieneHora) Then
                If tieneHora Then
                    If dtParsed.Second <> 0 Then
                        Return dtParsed.ToString("dd-MM-yyyy HH:mm:ss", Globalization.CultureInfo.InvariantCulture)
                    End If
                    Return dtParsed.ToString(FormatoFechaHoraMostrar, Globalization.CultureInfo.InvariantCulture)
                End If
                Return dtParsed.ToString(FormatoFechaMostrar, Globalization.CultureInfo.InvariantCulture)
            End If
            Return s
        End If
        Return valor.ToString().Trim()
    End Function

    ''' <summary>
    ''' Convierte una fecha (DateTime o cadena dd-MM-yyyy / yyyy-MM-dd) en OADate Double, o sanitiza cualquier otro valor.
    ''' </summary>
    Public Shared Function PrepararValorExcelCom(ByVal valor As Object, ByRef esFecha As Boolean, ByRef tieneHora As Boolean) As Object
        esFecha = False
        tieneHora = False
        Dim dt As DateTime
        If TryParseFechaParaExportExcel(valor, dt, tieneHora) Then
            esFecha = True
            Return dt.ToOADate()
        End If
        Return SanitizarValorExcel(valor)
    End Function

    ''' <summary>
    ''' Estandariza la presentación de columnas DateTime en grillas WinForms a dd-MM-yyyy / dd-MM-yyyy HH:mm independiente de la configuración regional.
    ''' </summary>
    Public Shared Sub AplicarFormatoFechasEnGrilla(ByVal g As DataGridView)
        If g Is Nothing OrElse g.IsDisposed OrElse g.Columns.Count = 0 Then Exit Sub
        Try
            For Each col As DataGridViewColumn In g.Columns
                If col Is Nothing OrElse Not (col.ValueType Is GetType(DateTime)) Then Continue For
                If Not String.IsNullOrEmpty(col.DefaultCellStyle.Format) Then Continue For

                Dim usarHora As Boolean = (Not String.IsNullOrEmpty(col.HeaderText) AndAlso col.HeaderText.IndexOf("Hora", StringComparison.OrdinalIgnoreCase) >= 0) OrElse
                                          (Not String.IsNullOrEmpty(col.Name) AndAlso col.Name.IndexOf("Hora", StringComparison.OrdinalIgnoreCase) >= 0)
                If Not usarHora Then
                    Dim maxCheck As Integer = Math.Min(g.RowCount - 1, 100)
                    For r As Integer = 0 To maxCheck
                        Dim rowG As DataGridViewRow = g.Rows(r)
                        If rowG.IsNewRow Then Continue For
                        Dim v As Object = rowG.Cells(col.Index).Value
                        If TypeOf v Is DateTime AndAlso DirectCast(v, DateTime).TimeOfDay <> TimeSpan.Zero Then
                            usarHora = True
                            Exit For
                        End If
                    Next
                End If
                col.DefaultCellStyle.Format = If(usarHora, FormatoFechaHoraMostrar, FormatoFechaMostrar)
                col.DefaultCellStyle.FormatProvider = Globalization.CultureInfo.InvariantCulture
            Next
        Catch
        End Try
    End Sub

    Public Shared Function ValorCeldaStr(ByVal grilla As DataGridView, ByVal fila As Integer, ByVal col As Integer) As String
        If grilla Is Nothing OrElse fila < 0 OrElse fila >= grilla.RowCount OrElse col < 0 OrElse col >= grilla.ColumnCount Then Return String.Empty
        Dim v As Object = grilla.Rows(fila).Cells(col).Value
        Return If(v Is Nothing OrElse IsDBNull(v), String.Empty, v.ToString().Trim())
    End Function

    Public Sub solonumeros(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsDigit(e.KeyChar) OrElse Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Public Sub numero_fila_grilla(ByRef grilla As DataGridView)
        If grilla Is Nothing Then Exit Sub
        For i As Integer = 0 To grilla.RowCount - 1
            grilla.Rows(i).HeaderCell.Value = (i + 1).ToString()
        Next
    End Sub

    Public Sub mensajes(ByVal mensajes As String)
        MsgBox(mensajes, MsgBoxStyle.Information, "Programa de mantención")
    End Sub

    Public Sub crgComboTurnos(ByRef cmb As ComboBox)
        If cmb Is Nothing Then Exit Sub
        cmb.Items.Clear()
        cmb.Items.Add("Noche")
        cmb.Items.Add("Mañana")
        cmb.Items.Add("Tarde")
        If cmb.Items.Count > 0 Then cmb.SelectedIndex = 0
    End Sub

    Public Sub ValidarPersonalOT(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        Select Case e.KeyChar
            Case ChrW(Keys.Space), "."c, ","c, "-"c, "_"c, "+"c, "*"c, "/"c, "$"c, "#"c, "%"c, "&"c, "?"c, "¿"c, "!"c, "¡"c
                e.Handled = True
        End Select
    End Sub

    Private Shared ReadOnly _camposSoloLectura As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "text_turno", "txtDuracionOt", "txtIDNuevoNodo", "txtIDNodoSel",
        "txtIdTarea", "txtIdModulo", "txtIdDatoTecnico", "txtIdMant",
        "txtIdCiclo", "txtDuracionCiclo", "txtFrecuenciaPlan",
        "txtUltimoCiclo", "txtDuracionPlan"
    }

    Private Shared ReadOnly _cacheLock As New Object()
    Private Shared ReadOnly _formulariosConTema As New HashSet(Of Form)()
    Private Shared ReadOnly _menuRenderer As New MenuCorporativoRenderer()
    Private Shared ReadOnly _cacheFuentes As New Dictionary(Of String, Font)(StringComparer.Ordinal)
    Private Shared ReadOnly _cacheIconos As New Dictionary(Of String, Bitmap)(StringComparer.Ordinal)
    Private Shared ReadOnly _imagenesOriginales As New Dictionary(Of Button, Image)()
    Private Shared ReadOnly _imagenesTintadas As New HashSet(Of Image)()
    Private Shared _temaGlobalRegistrado As Boolean = False

    Public Shared Sub RegistrarTemaGlobal()
        If _temaGlobalRegistrado Then Exit Sub
        _temaGlobalRegistrado = True
        AddHandler Application.Idle, AddressOf AlEstarInactivoAplicacion
    End Sub

    Private Shared Sub AlEstarInactivoAplicacion(ByVal sender As Object, ByVal e As EventArgs)
        If Application.OpenForms.Count = _formulariosConTema.Count Then Exit Sub
        Try
            For Each frm As Form In Application.OpenForms
                If frm IsNot Nothing AndAlso Not frm.IsDisposed AndAlso frm.IsHandleCreated AndAlso Not _formulariosConTema.Contains(frm) Then
                    If TypeOf frm Is Inicio OrElse TypeOf frm Is FrmConfiguracionServidor Then
                        _formulariosConTema.Add(frm)
                        Continue For
                    End If
                    AplicarTemaModerno(frm)
                End If
            Next
        Catch
        End Try
    End Sub

    Private Shared Sub AlCerrarFormularioTema(ByVal sender As Object, ByVal e As FormClosedEventArgs)
        Dim frm As Form = TryCast(sender, Form)
        If frm Is Nothing Then Exit Sub
        _formulariosConTema.Remove(frm)
        RemoveHandler frm.FormClosed, AddressOf AlCerrarFormularioTema
    End Sub

    ''' <summary>
    ''' Genera un icono circular nítido de estado (farol verde si está conectado, rojo si no hay conexión).
    ''' </summary>
    Public Shared Function ObtenerIconoFarolEstado(ByVal conectado As Boolean, Optional ByVal tam As Integer = 14) As Bitmap
        Dim sizePx As Integer = Math.Max(10, Math.Min(32, tam))
        Dim key As String = "farol|" & If(conectado, "1", "0") & "|" & sizePx.ToString()
        Dim cached As Bitmap = Nothing
        SyncLock _cacheLock
            If _cacheIconos.TryGetValue(key, cached) AndAlso cached IsNot Nothing Then
                Try
                    If cached.Width > 0 Then Return cached
                Catch
                End Try
            End If
        End SyncLock

        Dim bmp As New Bitmap(sizePx, sizePx, System.Drawing.Imaging.PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias
            g.Clear(Color.Transparent)

            Dim haloColor As Color = If(conectado, Color.FromArgb(95, 34, 197, 94), Color.FromArgb(90, 239, 68, 68))
            Using brHalo As New SolidBrush(haloColor)
                g.FillEllipse(brHalo, 0.5F, 0.5F, sizePx - 1.0F, sizePx - 1.0F)
            End Using

            Dim pad As Single = Math.Max(2.0F, sizePx * 0.16F)
            Dim rectDot As New RectangleF(pad, pad, sizePx - pad * 2.0F, sizePx - pad * 2.0F)
            Dim cTop As Color = If(conectado, Color.FromArgb(74, 222, 128), Color.FromArgb(248, 113, 113))
            Dim cBot As Color = If(conectado, Color.FromArgb(22, 163, 74), Color.FromArgb(185, 28, 28))
            Dim cRim As Color = If(conectado, Color.FromArgb(20, 83, 45), Color.FromArgb(127, 29, 29))

            Using brDot As New System.Drawing.Drawing2D.LinearGradientBrush(rectDot, cTop, cBot, System.Drawing.Drawing2D.LinearGradientMode.Vertical),
                  pRim As New Pen(cRim, 1.0F)
                g.FillEllipse(brDot, rectDot)
                g.DrawEllipse(pRim, rectDot)
            End Using

            Dim rShine As New RectangleF(rectDot.X + rectDot.Width * 0.22F, rectDot.Y + rectDot.Height * 0.16F,
                                         Math.Max(2.0F, rectDot.Width * 0.34F), Math.Max(2.0F, rectDot.Height * 0.28F))
            Using brShine As New SolidBrush(Color.FromArgb(190, 255, 255, 255))
                g.FillEllipse(brShine, rShine)
            End Using
        End Using

        SyncLock _cacheLock
            _cacheIconos(key) = bmp
        End SyncLock
        Return bmp
    End Function

    ''' <summary>
    ''' Reinicia completamente la aplicación para que recargue la configuración y datos de conexión desde cero.
    ''' </summary>
    Public Shared Sub ReiniciarAplicacion()
        Try
            SqlConnection.ClearAllPools()
        Catch
        End Try
        Try
            Application.Restart()
            Environment.Exit(0)
        Catch
            Try
                Dim exePath As String = Application.ExecutablePath
                If Not String.IsNullOrWhiteSpace(exePath) AndAlso File.Exists(exePath) Then
                    Process.Start(New ProcessStartInfo() With {
                        .FileName = exePath,
                        .WorkingDirectory = Path.GetDirectoryName(exePath),
                        .UseShellExecute = True
                    })
                End If
            Catch
            End Try
            Environment.Exit(0)
        End Try
    End Sub

    Private Shared Function EscalarIconoSiExcede(ByVal img As Image, ByVal maxDim As Integer) As Image
        If img Is Nothing OrElse maxDim <= 0 Then Return img
        If img.Width <= maxDim AndAlso img.Height <= maxDim Then Return img

        Dim escala As Double = Math.Min(CDbl(maxDim) / img.Width, CDbl(maxDim) / img.Height)
        Dim targetW As Integer = Math.Max(1, CInt(Math.Round(img.Width * escala)))
        Dim targetH As Integer = Math.Max(1, CInt(Math.Round(img.Height * escala)))
        Dim key As String = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(img).ToString() & "|" &
                            img.Width.ToString() & "x" & img.Height.ToString() & "->" &
                            targetW.ToString() & "x" & targetH.ToString()

        Dim cached As Bitmap = Nothing
        SyncLock _cacheLock
            If _cacheIconos.TryGetValue(key, cached) Then
                Return cached
            End If
        End SyncLock

        Dim bmp As New Bitmap(targetW, targetH, System.Drawing.Imaging.PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.Clear(Color.Transparent)
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
            g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality
            g.CompositingQuality = Drawing2D.CompositingQuality.HighQuality
            g.DrawImage(img, New Rectangle(0, 0, targetW, targetH))
        End Using

        SyncLock _cacheLock
            If _cacheIconos.Count < 128 Then
                _cacheIconos(key) = bmp
            End If
        End SyncLock
        Return bmp
    End Function

    Private Shared Function TintarIconoBlanco(ByVal img As Image) As Image
        If img Is Nothing Then Return Nothing
        Try
            Dim key As String = "white|" & System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(img).ToString() & "|" & img.Width.ToString() & "x" & img.Height.ToString()
            Dim cached As Bitmap = Nothing
            SyncLock _cacheLock
                If _cacheIconos.TryGetValue(key, cached) Then
                    Return cached
                End If
            End SyncLock

            Dim bmp As New Bitmap(img.Width, img.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb)
            Dim matrix As New System.Drawing.Imaging.ColorMatrix(New Single()() {
                New Single() {0.0F, 0.0F, 0.0F, 0.0F, 0.0F},
                New Single() {0.0F, 0.0F, 0.0F, 0.0F, 0.0F},
                New Single() {0.0F, 0.0F, 0.0F, 0.0F, 0.0F},
                New Single() {0.0F, 0.0F, 0.0F, 1.0F, 0.0F},
                New Single() {1.0F, 1.0F, 1.0F, 0.0F, 1.0F}
            })
            Using g As Graphics = Graphics.FromImage(bmp),
                  ia As New System.Drawing.Imaging.ImageAttributes()
                ia.SetColorMatrix(matrix, System.Drawing.Imaging.ColorMatrixFlag.Default, System.Drawing.Imaging.ColorAdjustType.Bitmap)
                g.Clear(Color.Transparent)
                g.CompositingMode = Drawing2D.CompositingMode.SourceCopy
                g.DrawImage(img, New Rectangle(0, 0, img.Width, img.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, ia)
            End Using

            SyncLock _cacheLock
                _imagenesTintadas.Add(bmp)
                If _cacheIconos.Count < 128 Then
                    _cacheIconos(key) = bmp
                End If
            End SyncLock
            Return bmp
        Catch
            Return img
        End Try
    End Function

    Private Shared Function EsBotonPrimario(ByVal btn As Button) As Boolean
        Dim txt As String = If(btn.Text, "").Replace("&", "").Trim()
        If String.IsNullOrEmpty(txt) Then Return False
        Dim n As String = If(btn.Name, "")
        Return txt.Equals("Guardar", StringComparison.OrdinalIgnoreCase) OrElse
               (n.Equals("btnGuardarMp", StringComparison.OrdinalIgnoreCase) AndAlso txt.Equals("Actualizar", StringComparison.OrdinalIgnoreCase)) OrElse
               txt.Equals("Ingresar", StringComparison.OrdinalIgnoreCase) OrElse
               txt.Equals("Ingresar MP", StringComparison.OrdinalIgnoreCase) OrElse
               txt.Equals("Aceptar", StringComparison.OrdinalIgnoreCase) OrElse
               txt.Equals("Planificar Ciclos", StringComparison.OrdinalIgnoreCase) OrElse
               txt.Equals("Crear Ciclos", StringComparison.OrdinalIgnoreCase) OrElse
               txt.Equals("Consultar BD", StringComparison.OrdinalIgnoreCase) OrElse
               txt.Equals("Generar", StringComparison.OrdinalIgnoreCase) OrElse
               txt.Equals("Actualizar Gantt", StringComparison.OrdinalIgnoreCase) OrElse
               txt.Equals("Guardar y Aplicar", StringComparison.OrdinalIgnoreCase) OrElse
               n.Equals("OK", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Shared Function EsBotonDestructivo(ByVal btn As Button) As Boolean
        Dim txt As String = If(btn.Text, "").Replace("&", "").Trim()
        If String.IsNullOrEmpty(txt) Then Return False
        Return txt.IndexOf("Eliminar", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    Private Shared Sub AplicarColoresEstadoBotonPrimario(ByVal btn As Button)
        If btn Is Nothing OrElse btn.IsDisposed Then Exit Sub
        Dim imgOriginal As Image = Nothing
        _imagenesOriginales.TryGetValue(btn, imgOriginal)
        If btn.Enabled Then
            btn.BackColor = ColorPrimario
            btn.ForeColor = Color.White
            btn.FlatAppearance.BorderColor = ColorPrimario
            btn.FlatAppearance.MouseOverBackColor = ColorSecundario
            btn.FlatAppearance.MouseDownBackColor = ColorDeepNavy
            If imgOriginal IsNot Nothing Then
                btn.Image = TintarIconoBlanco(imgOriginal)
            End If
        Else
            btn.BackColor = ColorFondoSoloLectura
            btn.ForeColor = ColorTextoAtenuado
            btn.FlatAppearance.BorderColor = ColorBotonSecundarioBorde
            If imgOriginal IsNot Nothing Then
                btn.Image = imgOriginal
            End If
        End If
    End Sub

    Private Shared ReadOnly _ajustandoTextoBoton As New HashSet(Of Button)()

    Private Shared Sub AlCambiarTextoBotonCorporativo(ByVal sender As Object, ByVal e As EventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn Is Nothing OrElse btn.IsDisposed OrElse _ajustandoTextoBoton.Contains(btn) Then Exit Sub
        _ajustandoTextoBoton.Add(btn)
        Try
            NormalizarIconoBoton(btn)
            AplicarEstiloBotonCorporativo(btn)
        Finally
            _ajustandoTextoBoton.Remove(btn)
        End Try
    End Sub

    Private Shared Sub AlDisponerBotonPrimario(ByVal sender As Object, ByVal e As EventArgs)
        Dim btn As Button = TryCast(sender, Button)
        If btn IsNot Nothing Then
            _imagenesOriginales.Remove(btn)
            _ajustandoTextoBoton.Remove(btn)
        End If
    End Sub

    Private Shared Sub AlCambiarHabilitacionBotonPrimario(ByVal sender As Object, ByVal e As EventArgs)
        AplicarColoresEstadoBotonPrimario(TryCast(sender, Button))
    End Sub

    ''' <summary>
    ''' Aplica fuente, alineación de icono y estilo corporativo a un botón individual (útil en diálogos con cabecera propia).
    ''' </summary>
    Public Shared Sub AplicarEstiloBoton(ByVal btn As Button)
        If btn Is Nothing OrElse btn.IsDisposed Then Exit Sub
        UnificarFuenteCorporativa(btn)
        NormalizarIconoBoton(btn)
        AplicarEstiloBotonCorporativo(btn)
        NormalizarIconoBoton(btn)
    End Sub

    Private Shared Sub AplicarEstiloBotonCorporativo(ByVal btn As Button)
        If btn Is Nothing OrElse btn.IsDisposed Then Exit Sub
        btn.UseVisualStyleBackColor = False
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 1
        btn.Cursor = Cursors.Hand
        btn.AutoEllipsis = False
        RemoveHandler btn.TextChanged, AddressOf AlCambiarTextoBotonCorporativo
        AddHandler btn.TextChanged, AddressOf AlCambiarTextoBotonCorporativo

        If EsBotonPrimario(btn) Then
            If btn.Image IsNot Nothing AndAlso Not _imagenesOriginales.ContainsKey(btn) Then
                Dim esTintada As Boolean = False
                SyncLock _cacheLock
                    esTintada = _imagenesTintadas.Contains(btn.Image)
                End SyncLock
                If Not esTintada Then
                    _imagenesOriginales(btn) = btn.Image
                    AddHandler btn.Disposed, AddressOf AlDisponerBotonPrimario
                End If
            End If
            RemoveHandler btn.EnabledChanged, AddressOf AlCambiarHabilitacionBotonPrimario
            AddHandler btn.EnabledChanged, AddressOf AlCambiarHabilitacionBotonPrimario
            AplicarColoresEstadoBotonPrimario(btn)
            If btn.Font IsNot Nothing AndAlso Not btn.Font.Bold Then
                Dim fBold As Font = ObtenerFuenteCache(btn.Font.FontFamily.Name, btn.Font.SizeInPoints, btn.Font.Style Or FontStyle.Bold)
                Dim prevFont As Font = btn.Font
                btn.Font = fBold
                If btn.PreferredSize.Width > btn.Width Then
                    btn.Font = prevFont
                End If
            End If
        ElseIf EsBotonDestructivo(btn) Then
            Dim imgOrig As Image = Nothing
            If _imagenesOriginales.TryGetValue(btn, imgOrig) AndAlso imgOrig IsNot Nothing Then
                btn.Image = imgOrig
            End If
            btn.BackColor = ColorBotonEliminarFondo
            btn.ForeColor = ColorTextoDestacado
            btn.FlatAppearance.BorderColor = ColorBotonEliminarBorde
            btn.FlatAppearance.MouseOverBackColor = ColorBotonEliminarHover
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 205, 211)
        Else
            Dim imgOrig As Image = Nothing
            If _imagenesOriginales.TryGetValue(btn, imgOrig) AndAlso imgOrig IsNot Nothing Then
                btn.Image = imgOrig
            End If
            btn.BackColor = Color.White
            btn.ForeColor = ColorDeepNavy
            btn.FlatAppearance.BorderColor = ColorSecundario
            btn.FlatAppearance.MouseOverBackColor = ColorBotonHover
            btn.FlatAppearance.MouseDownBackColor = ColorGrisAzulado
        End If
    End Sub

    Private Shared Sub NormalizarIconoBoton(ByVal btn As Button)
        If btn Is Nothing OrElse btn.IsDisposed Then Exit Sub

        If btn.Image IsNot Nothing Then
            Dim esTintadaActual As Boolean = False
            SyncLock _cacheLock
                esTintadaActual = _imagenesTintadas.Contains(btn.Image)
            End SyncLock
            Dim imgBase As Image = btn.Image
            Dim imgOrig As Image = Nothing
            If esTintadaActual AndAlso _imagenesOriginales.TryGetValue(btn, imgOrig) AndAlso imgOrig IsNot Nothing Then
                imgBase = imgOrig
            End If

            Dim tieneTexto As Boolean = Not String.IsNullOrWhiteSpace(btn.Text)
            If tieneTexto Then
                Dim textoLimpio As String = btn.Text.Trim()
                If btn.Text <> textoLimpio Then
                    btn.Text = textoLimpio
                End If
                Dim maxIcono As Integer = If(btn.Height >= 30, Math.Min(20, Math.Max(16, btn.Height - 10)), 16)
                Dim imgEscalada As Image = EscalarIconoSiExcede(imgBase, maxIcono)
                If Not esTintadaActual AndAlso _imagenesOriginales.ContainsKey(btn) Then
                    _imagenesOriginales(btn) = imgEscalada
                ElseIf esTintadaActual AndAlso _imagenesOriginales.ContainsKey(btn) Then
                    _imagenesOriginales(btn) = imgEscalada
                End If
                btn.Image = If(esTintadaActual AndAlso EsBotonPrimario(btn) AndAlso btn.Enabled, TintarIconoBlanco(imgEscalada), imgEscalada)
                btn.BackgroundImage = Nothing
                btn.ImageAlign = ContentAlignment.MiddleLeft
                btn.TextAlign = ContentAlignment.MiddleCenter
                btn.TextImageRelation = TextImageRelation.ImageBeforeText
                btn.Padding = New Padding(4, 0, 4, 0)
                Dim tamTxt As Size = TextRenderer.MeasureText(textoLimpio.Replace("&", ""), btn.Font)
                Dim pref As Size = btn.GetPreferredSize(Size.Empty)
                Dim anchoMin As Integer = Math.Max(btn.Image.Width + tamTxt.Width + 16, pref.Width)
                If btn.Width < anchoMin Then
                    btn.Width = anchoMin
                End If
                If btn.Height < pref.Height AndAlso pref.Height <= 36 Then
                    btn.Height = pref.Height
                End If
            Else
                Dim maxIcono As Integer = Math.Max(12, Math.Min(btn.ClientSize.Width, btn.ClientSize.Height) - 6)
                Dim imgEscalada As Image = EscalarIconoSiExcede(imgBase, maxIcono)
                If _imagenesOriginales.ContainsKey(btn) Then
                    _imagenesOriginales(btn) = imgEscalada
                End If
                btn.Image = If(esTintadaActual AndAlso EsBotonPrimario(btn) AndAlso btn.Enabled, TintarIconoBlanco(imgEscalada), imgEscalada)
                btn.ImageAlign = ContentAlignment.MiddleCenter
            End If
        End If

        If btn.BackgroundImage IsNot Nothing Then
            Dim maxFondo As Integer = Math.Max(12, Math.Min(btn.ClientSize.Width, btn.ClientSize.Height) - 6)
            btn.BackgroundImage = EscalarIconoSiExcede(btn.BackgroundImage, maxFondo)
            btn.BackgroundImageLayout = ImageLayout.Center
        End If
    End Sub

    ''' <summary>
    ''' Obtiene o registra en caché una instancia compartida de fuente para evitar fugas GDI+ por asignaciones repetidas.
    ''' </summary>
    Public Shared Function ObtenerFuenteCache(ByVal familia As String, ByVal sizePt As Single, Optional ByVal style As FontStyle = FontStyle.Regular) As Font
        Dim fam As String = If(String.IsNullOrWhiteSpace(familia), "Segoe UI", familia.Trim())
        Dim key As String = fam & "|" & sizePt.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) & "|" & CInt(style).ToString()
        Dim cached As Font = Nothing
        SyncLock _cacheLock
            If Not _cacheFuentes.TryGetValue(key, cached) Then
                cached = New Font(fam, sizePt, style, GraphicsUnit.Point)
                _cacheFuentes(key) = cached
            End If
        End SyncLock
        Return cached
    End Function

    Private Shared Sub UnificarFuenteCorporativa(ByVal ctrl As Control)
        If ctrl Is Nothing OrElse ctrl.Font Is Nothing Then Exit Sub
        Dim fam As String = ctrl.Font.FontFamily.Name
        If String.Equals(fam, "Segoe UI", StringComparison.OrdinalIgnoreCase) OrElse
           String.Equals(fam, "Consolas", StringComparison.OrdinalIgnoreCase) Then
            Exit Sub
        End If
        If fam.Equals("Calibri", StringComparison.OrdinalIgnoreCase) OrElse
           fam.Equals("Microsoft Sans Serif", StringComparison.OrdinalIgnoreCase) OrElse
           fam.Equals("Tahoma", StringComparison.OrdinalIgnoreCase) OrElse
           fam.Equals("Corbel", StringComparison.OrdinalIgnoreCase) OrElse
           fam.Equals("Arial", StringComparison.OrdinalIgnoreCase) Then
            Dim sizePt As Single = ctrl.Font.SizeInPoints
            If fam.Equals("Calibri", StringComparison.OrdinalIgnoreCase) AndAlso sizePt >= 10.5F AndAlso sizePt <= 12.0F Then
                sizePt = 9.5F
            ElseIf fam.Equals("Calibri", StringComparison.OrdinalIgnoreCase) AndAlso sizePt >= 9.0F AndAlso sizePt < 10.5F Then
                sizePt = 8.75F
            End If
            ctrl.Font = ObtenerFuenteCache("Segoe UI", sizePt, ctrl.Font.Style)
        End If
    End Sub

    ''' <summary>
    ''' Aplica recursivamente la paleta de colores corporativa con alto contraste a un formulario y todos sus controles.
    ''' </summary>
    Public Shared Sub AplicarTemaModerno(ByVal controlRaiz As Control, Optional ByVal forzar As Boolean = False)
        If controlRaiz Is Nothing OrElse controlRaiz.IsDisposed Then Exit Sub

        If TypeOf controlRaiz Is Form Then
            Dim frm As Form = DirectCast(controlRaiz, Form)
            If Not forzar AndAlso _formulariosConTema.Contains(frm) Then Exit Sub
            _formulariosConTema.Add(frm)
            RemoveHandler frm.FormClosed, AddressOf AlCerrarFormularioTema
            AddHandler frm.FormClosed, AddressOf AlCerrarFormularioTema
            If Not frm.IsMdiContainer Then
                frm.BackColor = ColorFondoForm
            End If
            frm.ForeColor = ColorTextoPrincipal
            UnificarFuenteCorporativa(frm)
            HabilitarDobleBuffer(frm)
        End If

        controlRaiz.SuspendLayout()
        Try
            AplicarTemaControlesHijos(controlRaiz.Controls)
        Finally
            controlRaiz.ResumeLayout(False)
        End Try
    End Sub

    Private Shared Function EsColorRojo(ByVal c As Color) As Boolean
        Return c.R > 150 AndAlso c.G < 90 AndAlso c.B < 90
    End Function

    Private Shared Sub AplicarTemaControlesHijos(ByVal controles As Control.ControlCollection)
        If controles Is Nothing Then Exit Sub

        For Each ctrl As Control In controles
            If TypeOf ctrl Is DataGridView Then
                Dim dgv As DataGridView = DirectCast(ctrl, DataGridView)
                FormatoGrillas.AplicarEstiloModerno(dgv)
                HabilitarAutoAjusteGrilla(dgv)
                Continue For

            ElseIf TypeOf ctrl Is TextBox Then
                Dim txt As TextBox = DirectCast(ctrl, TextBox)
                UnificarFuenteCorporativa(txt)
                txt.ForeColor = ColorTextoPrincipal
                If txt.ReadOnly OrElse _camposSoloLectura.Contains(txt.Name) Then
                    txt.ReadOnly = True
                    txt.Enabled = True
                    txt.TabStop = False
                    txt.BackColor = ColorFondoSoloLectura
                Else
                    txt.BackColor = ColorFondoInput
                End If

            ElseIf TypeOf ctrl Is ComboBox Then
                Dim cmb As ComboBox = DirectCast(ctrl, ComboBox)
                UnificarFuenteCorporativa(cmb)
                cmb.BackColor = ColorFondoInput
                cmb.ForeColor = ColorTextoPrincipal

            ElseIf TypeOf ctrl Is TreeView Then
                Dim tv As TreeView = DirectCast(ctrl, TreeView)
                UnificarFuenteCorporativa(tv)
                ConfigurarTreeViewModerno(tv)

            ElseIf TypeOf ctrl Is MenuStrip Then
                Dim ms As MenuStrip = DirectCast(ctrl, MenuStrip)
                ms.Renderer = _menuRenderer
                ms.BackColor = Color.FromArgb(15, 45, 68)
                ms.ForeColor = Color.White

            ElseIf TypeOf ctrl Is StatusStrip Then
                Dim ss As StatusStrip = DirectCast(ctrl, StatusStrip)
                ss.Renderer = _menuRenderer
                ss.BackColor = ColorPrimario
                ss.ForeColor = Color.White

            ElseIf TypeOf ctrl Is DateTimePicker Then
                Dim dtp As DateTimePicker = DirectCast(ctrl, DateTimePicker)
                UnificarFuenteCorporativa(dtp)
                dtp.CalendarTitleBackColor = ColorPrimario
                dtp.CalendarTitleForeColor = Color.White
                dtp.CalendarForeColor = ColorTextoPrincipal
                dtp.CalendarMonthBackground = Color.White
                dtp.CalendarTrailingForeColor = ColorTextoAtenuado

            ElseIf TypeOf ctrl Is TabPage Then
                Dim tp As TabPage = DirectCast(ctrl, TabPage)
                UnificarFuenteCorporativa(tp)
                tp.UseVisualStyleBackColor = False
                tp.BackColor = ColorFondoPanel
                tp.ForeColor = ColorTextoPrincipal

            ElseIf TypeOf ctrl Is GroupBox Then
                UnificarFuenteCorporativa(ctrl)
                ctrl.ForeColor = ColorPrimario
                ctrl.BackColor = ColorFondoForm
                HabilitarDobleBuffer(ctrl)

            ElseIf TypeOf ctrl Is Panel Then
                UnificarFuenteCorporativa(ctrl)
                ctrl.ForeColor = ColorTextoPrincipal
                Dim nomPanel As String = If(ctrl.Name, "")
                If nomPanel.StartsWith("pnlCard", StringComparison.OrdinalIgnoreCase) OrElse
                   nomPanel.StartsWith("pnlKpi", StringComparison.OrdinalIgnoreCase) Then
                    ctrl.BackColor = Color.White
                ElseIf TypeOf ctrl.Parent Is TabPage Then
                    ctrl.BackColor = ColorFondoPanel
                Else
                    ctrl.BackColor = ColorFondoForm
                End If
                HabilitarDobleBuffer(ctrl)

            ElseIf TypeOf ctrl Is Button Then
                Dim btn As Button = DirectCast(ctrl, Button)
                AplicarEstiloBoton(btn)

            ElseIf TypeOf ctrl Is CheckBox Then
                Dim chk As CheckBox = DirectCast(ctrl, CheckBox)
                UnificarFuenteCorporativa(chk)
                If EsColorRojo(chk.ForeColor) Then
                    chk.ForeColor = ColorTextoDestacado
                Else
                    chk.ForeColor = ColorTextoPrincipal
                End If
                chk.UseVisualStyleBackColor = True
                If Not chk.AutoSize AndAlso chk.Width < chk.PreferredSize.Width Then
                    chk.Width = chk.PreferredSize.Width + 6
                End If
                If chk.BackColor = Color.Transparent Then
                    If chk.Parent IsNot Nothing AndAlso chk.Parent.BackgroundImage IsNot Nothing Then
                        chk.BackColor = Color.Transparent
                    ElseIf chk.Parent IsNot Nothing AndAlso chk.Parent.BackColor <> Color.Transparent Then
                        chk.BackColor = chk.Parent.BackColor
                    Else
                        chk.BackColor = ColorFondoForm
                    End If
                End If

            ElseIf TypeOf ctrl Is RadioButton Then
                Dim rdo As RadioButton = DirectCast(ctrl, RadioButton)
                UnificarFuenteCorporativa(rdo)
                If EsColorRojo(rdo.ForeColor) Then
                    rdo.ForeColor = ColorTextoDestacado
                Else
                    rdo.ForeColor = ColorTextoPrincipal
                End If
                rdo.UseVisualStyleBackColor = True
                If Not rdo.AutoSize AndAlso rdo.Width < rdo.PreferredSize.Width Then
                    rdo.Width = rdo.PreferredSize.Width + 6
                End If
                If rdo.BackColor = Color.Transparent Then
                    If rdo.Parent IsNot Nothing AndAlso rdo.Parent.BackgroundImage IsNot Nothing Then
                        rdo.BackColor = Color.Transparent
                    ElseIf rdo.Parent IsNot Nothing AndAlso rdo.Parent.BackColor <> Color.Transparent Then
                        rdo.BackColor = rdo.Parent.BackColor
                    Else
                        rdo.BackColor = ColorFondoForm
                    End If
                End If

            ElseIf TypeOf ctrl Is Label Then
                UnificarFuenteCorporativa(ctrl)
                Dim nomLbl As String = If(ctrl.Name, "")
                If EsColorRojo(ctrl.ForeColor) Then
                    ctrl.ForeColor = ColorTextoDestacado
                ElseIf nomLbl.StartsWith("lblTitKpi", StringComparison.OrdinalIgnoreCase) OrElse
                       nomLbl.StartsWith("lblKpi", StringComparison.OrdinalIgnoreCase) Then
                    ' Preserva los colores semánticos de tarjetas KPI (azul/verde/rojo)
                Else
                    ctrl.ForeColor = ColorTextoPrincipal
                End If
                If ctrl.BackColor = Color.Transparent Then
                    If ctrl.Parent IsNot Nothing AndAlso ctrl.Parent.BackgroundImage IsNot Nothing Then
                        ctrl.BackColor = Color.Transparent
                    ElseIf ctrl.Parent IsNot Nothing AndAlso ctrl.Parent.BackColor <> Color.Transparent Then
                        ctrl.BackColor = ctrl.Parent.BackColor
                    Else
                        ctrl.BackColor = ColorFondoForm
                    End If
                End If

            ElseIf TypeOf ctrl Is ToolStrip Then
                Dim ts As ToolStrip = DirectCast(ctrl, ToolStrip)
                ts.Renderer = _menuRenderer
                ts.BackColor = ColorPrimario
                ts.ForeColor = Color.White
            End If

            If ctrl.HasChildren AndAlso Not TypeOf ctrl Is NumericUpDown AndAlso Not TypeOf ctrl Is UserControl Then
                AplicarTemaControlesHijos(ctrl.Controls)
            End If
        Next
    End Sub

    ' ==========================================================================================
    '  AUTOAJUSTE DE COLUMNAS DE GRILLAS (al cargar datos y al redimensionar)
    ' ==========================================================================================
    Private Shared ReadOnly _grillasPendientes As New HashSet(Of DataGridView)()

    Private Shared Function GrillaExcluidaAutoAjuste(ByVal g As DataGridView) As Boolean
        Dim n As String = If(g.Name, "")
        Return n.IndexOf("Gantt", StringComparison.OrdinalIgnoreCase) >= 0 OrElse n.IndexOf("Calendario", StringComparison.OrdinalIgnoreCase) >= 0
    End Function

    Public Shared Sub HabilitarAutoAjusteGrilla(ByVal g As DataGridView)
        If g Is Nothing OrElse GrillaExcluidaAutoAjuste(g) Then Exit Sub
        RemoveHandler g.DataBindingComplete, AddressOf AlCambiarGrilla
        RemoveHandler g.Resize, AddressOf AlCambiarGrilla
        RemoveHandler g.RowsAdded, AddressOf AlCambiarGrilla
        RemoveHandler g.ColumnAdded, AddressOf AlCambiarGrilla
        RemoveHandler g.Disposed, AddressOf AlDisponerGrillaAjuste
        AddHandler g.DataBindingComplete, AddressOf AlCambiarGrilla
        AddHandler g.Resize, AddressOf AlCambiarGrilla
        AddHandler g.RowsAdded, AddressOf AlCambiarGrilla
        AddHandler g.ColumnAdded, AddressOf AlCambiarGrilla
        AddHandler g.Disposed, AddressOf AlDisponerGrillaAjuste
        ProgramarAjusteGrilla(g)
    End Sub

    Private Shared Sub AlDisponerGrillaAjuste(ByVal sender As Object, ByVal e As EventArgs)
        Dim g As DataGridView = TryCast(sender, DataGridView)
        If g IsNot Nothing Then
            _grillasPendientes.Remove(g)
        End If
    End Sub

    Private Shared Sub AlCambiarGrilla(ByVal sender As Object, ByVal e As EventArgs)
        ProgramarAjusteGrilla(TryCast(sender, DataGridView))
    End Sub

    Private Shared Sub ProgramarAjusteGrilla(ByVal g As DataGridView)
        If g Is Nothing OrElse g.IsDisposed OrElse Not g.IsHandleCreated Then
            If g IsNot Nothing AndAlso Not g.IsDisposed AndAlso Not g.IsHandleCreated Then
                RemoveHandler g.HandleCreated, AddressOf AlCambiarGrilla
                AddHandler g.HandleCreated, AddressOf AlCambiarGrilla
            End If
            Exit Sub
        End If
        If Not _grillasPendientes.Add(g) Then Exit Sub
        Try
            g.BeginInvoke(New Action(Sub()
                                         _grillasPendientes.Remove(g)
                                         AjustarColumnasGrilla(g)
                                     End Sub))
        Catch
            _grillasPendientes.Remove(g)
        End Try
    End Sub

    ''' <summary>
    ''' Ajusta el ancho de las columnas al contenido visible y reparte el espacio sobrante para ocupar todo el ancho de la grilla.
    ''' </summary>
    Public Shared Sub AjustarColumnasGrilla(ByVal g As DataGridView)
        If g Is Nothing OrElse g.IsDisposed OrElse g.Columns.Count = 0 OrElse g.ClientSize.Width <= 0 Then Exit Sub
        If GrillaExcluidaAutoAjuste(g) Then Exit Sub
        If g.IsCurrentCellInEditMode Then Exit Sub

        Try
            If g.AutoSizeColumnsMode <> DataGridViewAutoSizeColumnsMode.None Then
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
            End If

            Dim visibles As New List(Of DataGridViewColumn)()
            For Each col As DataGridViewColumn In g.Columns
                If col.Visible Then
                    If col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill Then
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet
                    End If
                    visibles.Add(col)
                End If
            Next
            If visibles.Count = 0 Then Exit Sub

            AplicarFormatoFechasEnGrilla(g)

            ' Ajuste al contenido visible (rápido aun con muchas filas)
            For Each col As DataGridViewColumn In visibles
                If col.Tag?.ToString() = "Fijo" AndAlso col.Width > 0 Then
                    ' Mantiene el ancho fijo configurado explícitamente
                    Continue For
                End If
                Dim preferido As Integer = col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.DisplayedCells, True)
                Dim encabezado As Integer = col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.ColumnHeader, True)
                col.Width = Math.Max(40, Math.Min(380, Math.Max(preferido, encabezado)))
            Next

            Dim total As Integer = 0
            For Each col As DataGridViewColumn In visibles
                total += col.Width
            Next

            Dim disponible As Integer = g.ClientSize.Width - 3
            If g.RowHeadersVisible Then disponible -= g.RowHeadersWidth
            For Each c As Control In g.Controls
                If TypeOf c Is VScrollBar AndAlso c.Visible Then disponible -= c.Width
            Next

            If total < disponible Then
                Dim extra As Integer = disponible - total

                ' Identificar columnas elásticas que deben absorber el espacio adicional
                Dim elasticas As New List(Of DataGridViewColumn)()
                Dim totalElasticas As Integer = 0
                For Each col As DataGridViewColumn In visibles
                    Dim esFija As Boolean = (col.Tag?.ToString() = "Fijo") OrElse
                                            TypeOf col Is DataGridViewCheckBoxColumn OrElse
                                            col.ValueType Is GetType(Boolean) OrElse
                                            col.HeaderText.Equals("ESTADO", StringComparison.OrdinalIgnoreCase) OrElse
                                            col.HeaderText.Equals("Activo", StringComparison.OrdinalIgnoreCase) OrElse
                                            col.HeaderText.Equals("ID", StringComparison.OrdinalIgnoreCase) OrElse
                                            col.HeaderText.Equals("N°", StringComparison.OrdinalIgnoreCase)
                    If Not esFija Then
                        elasticas.Add(col)
                        totalElasticas += col.Width
                    End If
                Next

                Dim destinos As List(Of DataGridViewColumn) = If(elasticas.Count > 0, elasticas, visibles)
                Dim baseTotal As Integer = If(elasticas.Count > 0, totalElasticas, total)
                If baseTotal <= 0 Then baseTotal = 1

                Dim asignado As Integer = 0
                For i As Integer = 0 To destinos.Count - 1
                    Dim incremento As Integer
                    If i = destinos.Count - 1 Then
                        incremento = extra - asignado
                    Else
                        incremento = CInt(Math.Floor(extra * (destinos(i).Width / CDbl(baseTotal))))
                    End If
                    destinos(i).Width += incremento
                    asignado += incremento
                Next
            End If
        Catch
        End Try
    End Sub

    Private Shared Function AcotarFechaPicker(ByVal dtp As DateTimePicker, ByVal fecha As DateTime) As DateTime
        If fecha < dtp.MinDate Then Return dtp.MinDate
        If fecha > dtp.MaxDate Then Return dtp.MaxDate
        Return fecha
    End Function

    ''' <summary>
    ''' Asigna de forma segura un valor proveniente de base de datos a un DateTimePicker de Windows Forms,
    ''' evitando desfases de cultura y valores fuera de rango.
    ''' </summary>
    Public Shared Sub AsignarFechaSegura(ByVal dtp As DateTimePicker, ByVal valor As Object, Optional ByVal fechaFallback As DateTime? = Nothing)
        If dtp Is Nothing OrElse dtp.IsDisposed Then Exit Sub
        Try
            If valor Is Nothing OrElse IsDBNull(valor) Then
                If fechaFallback.HasValue Then dtp.Value = AcotarFechaPicker(dtp, fechaFallback.Value)
                Exit Sub
            End If
            If TypeOf valor Is DateTime Then
                dtp.Value = AcotarFechaPicker(dtp, DirectCast(valor, DateTime))
                Exit Sub
            End If
            Dim strVal As String = valor.ToString().Trim()
            If String.IsNullOrEmpty(strVal) Then
                If fechaFallback.HasValue Then dtp.Value = AcotarFechaPicker(dtp, fechaFallback.Value)
                Exit Sub
            End If
            Dim d As DateTime
            If TryParseFechaExactaSeguro(strVal, d) Then
                dtp.Value = AcotarFechaPicker(dtp, d)
            ElseIf fechaFallback.HasValue Then
                dtp.Value = AcotarFechaPicker(dtp, fechaFallback.Value)
            End If
        Catch
            If fechaFallback.HasValue Then
                Try
                    dtp.Value = AcotarFechaPicker(dtp, fechaFallback.Value)
                Catch
                End Try
            End If
        End Try
    End Sub

    ''' <summary>
    ''' Solicita una recolección ligera al liberar objetos COM pesados, sin vaciar el Working Set del sistema operativo.
    ''' </summary>
    Public Shared Sub OptimizarMemoria()
        Try
            GC.Collect()
            GC.WaitForPendingFinalizers()
            GC.Collect()
        Catch
        End Try
    End Sub

    ''' <summary>
    ''' Intenta convertir de forma segura un objeto o texto a Entero (sin excepciones por cadenas vacías o nulas).
    ''' </summary>
    Public Shared Function TrySafeInt(ByVal valor As Object, ByRef resultado As Integer) As Boolean
        resultado = 0
        If valor Is Nothing OrElse IsDBNull(valor) Then Return False
        If TypeOf valor Is Integer Then
            resultado = DirectCast(valor, Integer)
            Return True
        End If
        Dim s As String = valor.ToString().Trim()
        If String.IsNullOrEmpty(s) Then Return False
        If Integer.TryParse(s, Globalization.NumberStyles.Integer, Globalization.CultureInfo.CurrentCulture, resultado) Then
            Return True
        End If
        Dim sepMiles As String = Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator
        If Not String.IsNullOrEmpty(sepMiles) AndAlso s.Contains(sepMiles) Then
            Dim patronMiles As String = If(sepMiles = ".", "^[+-]?\d{1,3}(\.\d{3})+$", "^[+-]?\d{1,3}(,\d{3})+$")
            If System.Text.RegularExpressions.Regex.IsMatch(s, patronMiles) Then
                If Integer.TryParse(s.Replace(sepMiles, String.Empty), Globalization.NumberStyles.Integer, Globalization.CultureInfo.InvariantCulture, resultado) Then
                    Return True
                End If
            End If
        End If
        Dim estiloDec As Globalization.NumberStyles = Globalization.NumberStyles.AllowLeadingSign Or Globalization.NumberStyles.AllowDecimalPoint
        Dim dec As Decimal
        If (Decimal.TryParse(s, estiloDec, Globalization.CultureInfo.CurrentCulture, dec) OrElse
            Decimal.TryParse(s, estiloDec, Globalization.CultureInfo.InvariantCulture, dec)) AndAlso
           dec >= Integer.MinValue AndAlso dec <= Integer.MaxValue AndAlso dec = Math.Truncate(dec) Then
            resultado = Convert.ToInt32(dec)
            Return True
        End If
        Return False
    End Function

    ''' <summary>
    ''' Convierte de forma segura un objeto o texto a Entero devolviendo el valor por defecto si es inválido.
    ''' </summary>
    Public Shared Function SafeInt(ByVal valor As Object, Optional ByVal defecto As Integer = 0) As Integer
        Dim res As Integer = 0
        If TrySafeInt(valor, res) Then Return res
        Return defecto
    End Function

    ''' <summary>
    ''' Intenta convertir de forma segura un objeto o texto a Double de manera determinista sin corromper '.' bajo es-CL.
    ''' </summary>
    Public Shared Function TrySafeDouble(ByVal valor As Object, ByRef resultado As Double) As Boolean
        resultado = 0.0
        If valor Is Nothing OrElse IsDBNull(valor) Then Return False
        If TypeOf valor Is Double Then
            resultado = DirectCast(valor, Double)
            Return True
        End If
        If TypeOf valor Is Single Then
            resultado = Convert.ToDouble(DirectCast(valor, Single))
            Return True
        End If
        If TypeOf valor Is Decimal Then
            resultado = Convert.ToDouble(DirectCast(valor, Decimal))
            Return True
        End If
        If TypeOf valor Is Integer OrElse TypeOf valor Is Long OrElse TypeOf valor Is Short Then
            resultado = Convert.ToDouble(valor)
            Return True
        End If

        Dim s As String = valor.ToString().Trim().Replace(" ", String.Empty)
        If String.IsNullOrEmpty(s) Then Return False

        Dim idxDot As Integer = s.LastIndexOf("."c)
        Dim idxComma As Integer = s.LastIndexOf(","c)

        If idxDot >= 0 AndAlso idxComma >= 0 Then
            If idxComma > idxDot Then
                s = s.Replace(".", String.Empty).Replace(","c, "."c)
            Else
                s = s.Replace(",", String.Empty)
            End If
        ElseIf idxComma >= 0 Then
            Dim countComma As Integer = s.Count(Function(ch) ch = ","c)
            If countComma > 1 Then
                s = s.Replace(",", String.Empty)
            Else
                s = s.Replace(","c, "."c)
            End If
        ElseIf idxDot >= 0 Then
            Dim countDot As Integer = s.Count(Function(ch) ch = "."c)
            If countDot > 1 Then
                s = s.Replace(".", String.Empty)
            End If
        End If

        Const estiloInv As Globalization.NumberStyles = Globalization.NumberStyles.AllowLeadingSign Or Globalization.NumberStyles.AllowDecimalPoint
        Return Double.TryParse(s, estiloInv, Globalization.CultureInfo.InvariantCulture, resultado)
    End Function

    ''' <summary>
    ''' Convierte de forma segura un objeto o texto a Double devolviendo el valor por defecto si es inválido.
    ''' </summary>
    Public Shared Function SafeDouble(ByVal valor As Object, Optional ByVal defecto As Double = 0.0) As Double
        Dim res As Double = 0.0
        If TrySafeDouble(valor, res) Then Return res
        Return defecto
    End Function

    ''' <summary>
    ''' Acota un DateTime al rango válido de SQL Server DATETIME (>= 1753-01-01).
    ''' </summary>
    Public Shared Function SafeSqlDateTime(ByVal fecha As DateTime) As DateTime
        Dim sqlMin As New DateTime(1753, 1, 1)
        If fecha < sqlMin Then Return DateTime.Today
        Return fecha
    End Function

    ''' <summary>
    ''' Devuelve el inicio del día (00:00:00) dentro del rango válido de SQL Server DATETIME.
    ''' </summary>
    Public Shared Function SafeSqlDateStart(ByVal fecha As DateTime) As DateTime
        Return SafeSqlDateTime(fecha).Date
    End Function

    ''' <summary>
    ''' Devuelve el fin del día (23:59:59) dentro del rango válido de SQL Server DATETIME.
    ''' </summary>
    Public Shared Function SafeSqlDateEnd(ByVal fecha As DateTime) As DateTime
        Return SafeSqlDateTime(fecha).Date.AddHours(23).AddMinutes(59).AddSeconds(59).AddMilliseconds(997)
    End Function

    ''' <summary>
    ''' Normaliza un componente horario a la fecha base SQL Server 1900-01-01 para columnas de hora.
    ''' </summary>
    Public Shared Function SafeSqlTime(ByVal hora As DateTime) As DateTime
        Return New DateTime(1900, 1, 1, hora.Hour, hora.Minute, hora.Second)
    End Function

    ''' <summary>
    ''' Agrega un parámetro SqlDbType.DateTime tipado y acotado al rango SQL válido (>= 1753-01-01).
    ''' Evita errores de conversión NVARCHAR -> DATETIME dependientes del idioma/DATEFORMAT.
    ''' </summary>
    Public Shared Sub AgregarParametroFecha(ByVal cmd As SqlCommand, ByVal nombre As String, ByVal valor As DateTime)
        If cmd Is Nothing OrElse String.IsNullOrEmpty(nombre) Then Exit Sub
        Dim par As New SqlParameter(nombre, SqlDbType.DateTime)
        par.Value = SafeSqlDateTime(valor)
        cmd.Parameters.Add(par)
    End Sub

    Private Shared ReadOnly _formatosFechaExactosConAnioCompleto As String() = {
        "dd-MM-yyyy", "d-M-yyyy", "dd-MM-yyyy HH:mm:ss", "dd-MM-yyyy H:mm:ss", "d-M-yyyy HH:mm:ss", "d-M-yyyy H:mm:ss",
        "dd-MM-yyyy HH:mm", "dd-MM-yyyy H:mm", "d-M-yyyy HH:mm", "d-M-yyyy H:mm",
        "dd/MM/yyyy", "d/M/yyyy", "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy H:mm:ss", "d/M/yyyy HH:mm:ss", "d/M/yyyy H:mm:ss",
        "dd/MM/yyyy HH:mm", "dd/MM/yyyy H:mm", "d/M/yyyy HH:mm", "d/M/yyyy H:mm",
        "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd H:mm:ss", "yyyy-MM-dd HH:mm:ss.fff",
        "yyyy-MM-dd HH:mm", "yyyy-MM-dd H:mm", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss.fff"
    }

    Private Shared ReadOnly _formatosFechaExactos As String() = {
        "dd-MM-yyyy", "d-M-yyyy", "dd-MM-yyyy HH:mm:ss", "dd-MM-yyyy H:mm:ss", "d-M-yyyy HH:mm:ss", "d-M-yyyy H:mm:ss",
        "dd-MM-yyyy HH:mm", "dd-MM-yyyy H:mm", "d-M-yyyy HH:mm", "d-M-yyyy H:mm",
        "dd/MM/yyyy", "d/M/yyyy", "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy H:mm:ss", "d/M/yyyy HH:mm:ss", "d/M/yyyy H:mm:ss",
        "dd/MM/yyyy HH:mm", "dd/MM/yyyy H:mm", "d/M/yyyy HH:mm", "d/M/yyyy H:mm",
        "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd H:mm:ss", "yyyy-MM-dd HH:mm:ss.fff",
        "yyyy-MM-dd HH:mm", "yyyy-MM-dd H:mm", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ss.fff", "yyyyMMdd",
        "dd-MM-yy", "d-M-yy", "dd-MM-yy HH:mm:ss", "dd-MM-yy H:mm:ss", "dd-MM-yy HH:mm", "dd-MM-yy H:mm", "d-M-yy HH:mm", "d-M-yy H:mm"
    }

    Private Shared ReadOnly _formatosHoraExactos As String() = {
        "HH:mm:ss", "H:mm:ss", "HH:mm", "H:mm", "HH:mm:ss.fff", "H:mm:ss.fff",
        "hh:mm:ss tt", "h:mm:ss tt", "hh:mm tt", "h:mm tt"
    }

    Private Shared ReadOnly _regexFechaExplicitaExport As New System.Text.RegularExpressions.Regex(
        "^(\d{1,2}[-/]\d{1,2}[-/]\d{4}|\d{4}-\d{2}-\d{2})([T\s]\d{1,2}:\d{2}(:\d{2}(\.\d{1,7})?)?)?$",
        System.Text.RegularExpressions.RegexOptions.Compiled)

    ''' <summary>
    ''' Reconoce exclusivamente fechas DateTime válidas o cadenas con separador de fecha y año de 4 dígitos (nunca horas puras ni códigos numéricos) para exportar a Excel/PDF sin ambigüedad regional.
    ''' </summary>
    Public Shared Function TryParseFechaParaExportExcel(ByVal valor As Object, ByRef fecha As DateTime, ByRef tieneHoraExplicita As Boolean) As Boolean
        fecha = DateTime.MinValue
        tieneHoraExplicita = False
        If valor Is Nothing OrElse IsDBNull(valor) Then Return False

        If TypeOf valor Is DateTime Then
            Dim dtRaw As DateTime = DirectCast(valor, DateTime)
            If dtRaw < New DateTime(1900, 3, 1) OrElse dtRaw > New DateTime(2200, 12, 31) Then Return False
            fecha = SafeSqlDateTime(dtRaw)
            tieneHoraExplicita = (fecha.TimeOfDay <> TimeSpan.Zero)
            Return True
        End If

        If TypeOf valor Is String Then
            Dim s As String = DirectCast(valor, String).Trim()
            If s.Length < 8 OrElse s.Length > 32 Then Return False
            If Not _regexFechaExplicitaExport.IsMatch(s) Then Return False
            If DateTime.TryParseExact(s, _formatosFechaExactosConAnioCompleto, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fecha) Then
                If fecha < New DateTime(1900, 3, 1) OrElse fecha > New DateTime(2200, 12, 31) Then Return False
                tieneHoraExplicita = (fecha.TimeOfDay <> TimeSpan.Zero)
                Return True
            End If
        End If
        Return False
    End Function

    ''' <summary>
    ''' Parsea de forma segura un TimeSpan/hora de texto o DateTime independiente de la cultura del equipo.
    ''' </summary>
    Public Shared Function TryParseHoraSegura(ByVal valor As Object, ByRef hora As TimeSpan) As Boolean
        hora = TimeSpan.Zero
        If valor Is Nothing OrElse IsDBNull(valor) Then Return False
        If TypeOf valor Is TimeSpan Then
            hora = DirectCast(valor, TimeSpan)
            Return True
        End If
        If TypeOf valor Is DateTime Then
            hora = DirectCast(valor, DateTime).TimeOfDay
            Return True
        End If
        Dim s As String = valor.ToString().Trim()
        If String.IsNullOrEmpty(s) Then Return False
        Dim dtTemp As DateTime
        If DateTime.TryParseExact(s, _formatosHoraExactos, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.AllowWhiteSpaces, dtTemp) Then
            hora = dtTemp.TimeOfDay
            Return True
        End If
        If TryParseFechaExactaSeguro(s, dtTemp) Then
            hora = dtTemp.TimeOfDay
            Return True
        End If
        Return False
    End Function

    ''' <summary>
    ''' Parsea una fecha de texto priorizando formatos corporativos dd-MM-yyyy e ISO antes que la cultura del equipo.
    ''' </summary>
    Public Shared Function TryParseFechaExactaSeguro(ByVal texto As String, ByRef fecha As DateTime) As Boolean
        fecha = DateTime.MinValue
        If String.IsNullOrWhiteSpace(texto) Then Return False
        Dim s As String = texto.Trim()
        If DateTime.TryParseExact(s, _formatosFechaExactos, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.AllowWhiteSpaces, fecha) Then
            Return True
        End If
        If DateTime.TryParse(s, Globalization.CultureInfo.CurrentCulture, Globalization.DateTimeStyles.AllowWhiteSpaces, fecha) Then
            Return True
        End If
        Return DateTime.TryParse(s, Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.AllowWhiteSpaces, fecha)
    End Function

    ''' <summary>
    ''' Parsea de forma segura un DateTime desde objetos/cadenas/DataRowView sin desfases de cultura ni InvalidCastException.
    ''' </summary>
    Public Shared Function ObtenerFechaSegura(ByVal valor As Object, Optional ByVal defecto As DateTime = Nothing) As DateTime
        Dim fallback As DateTime = If(defecto = DateTime.MinValue, DateTime.Today, SafeSqlDateTime(defecto))
        If valor Is Nothing OrElse IsDBNull(valor) Then Return fallback
        If TypeOf valor Is DateTime Then Return SafeSqlDateTime(DirectCast(valor, DateTime))
        Dim parsed As DateTime
        If TryParseFechaExactaSeguro(valor.ToString(), parsed) Then
            Return SafeSqlDateTime(parsed)
        End If
        Return fallback
    End Function

    ''' <summary>
    ''' Lee el texto recortado de una celda de DataGridView tolerando índices fuera de rango, Nothing y DBNull.
    ''' </summary>
    Public Shared Function CeldaTexto(ByVal fila As DataGridViewRow, ByVal indiceCol As Integer) As String
        If fila Is Nothing OrElse fila.IsNewRow OrElse indiceCol < 0 OrElse indiceCol >= fila.Cells.Count Then
            Return String.Empty
        End If
        Dim v As Object = fila.Cells(indiceCol).Value
        If v Is Nothing OrElse IsDBNull(v) Then Return String.Empty
        Return v.ToString().Trim()
    End Function

    Private Shared ReadOnly _grillasConSelectorGantt As New HashSet(Of DataGridView)()

    ''' <summary>
    ''' Agrega o sincroniza la columna checkbox "colSelGantt" (mostrada primero por DisplayIndex = 0 sin alterar los índices 0..N de las columnas existentes)
    ''' y habilita clic directo en celda y clic en encabezado "Sel." para marcar/desmarcar ciclos.
    ''' </summary>
    Public Shared Sub AsegurarColumnaSeleccionGantt(ByVal dgv As DataGridView)
        If dgv Is Nothing OrElse dgv.IsDisposed Then Exit Sub

        If dgv.Columns.Contains("colSelGantt") AndAlso dgv.Columns("colSelGantt").Index < dgv.Columns.Count - 1 Then
            dgv.Columns.Remove("colSelGantt")
        End If

        Dim colSel As DataGridViewCheckBoxColumn
        If Not dgv.Columns.Contains("colSelGantt") Then
            colSel = New DataGridViewCheckBoxColumn With {
                .Name = "colSelGantt",
                .HeaderText = "Sel.",
                .Width = 40,
                .MinimumWidth = 36,
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                .SortMode = DataGridViewColumnSortMode.NotSortable,
                .FillWeight = 20.0F,
                .ReadOnly = True,
                .ThreeState = False,
                .ToolTipText = "Marque uno o varios ciclos para Carta Gantt (clic en 'Sel.' marca/desmarca todos)"
            }
            colSel.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgv.Columns.Add(colSel)
        Else
            colSel = TryCast(dgv.Columns("colSelGantt"), DataGridViewCheckBoxColumn)
        End If

        If colSel IsNot Nothing Then
            colSel.DisplayIndex = 0
            colSel.Width = 40
            colSel.ReadOnly = True
            For Each r As DataGridViewRow In dgv.Rows
                If r.IsNewRow Then Continue For
                Dim curVal As Object = r.Cells(colSel.Index).Value
                If curVal Is Nothing OrElse IsDBNull(curVal) Then
                    r.Cells(colSel.Index).Value = False
                End If
            Next
        End If

        If Not _grillasConSelectorGantt.Contains(dgv) Then
            _grillasConSelectorGantt.Add(dgv)
            AddHandler dgv.CellClick, Sub(sender, e)
                                          If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
                                          Dim g As DataGridView = DirectCast(sender, DataGridView)
                                          If g.Columns(e.ColumnIndex).Name <> "colSelGantt" Then Exit Sub
                                          Dim r As DataGridViewRow = g.Rows(e.RowIndex)
                                          If r.IsNewRow Then Exit Sub
                                          Dim actual As Boolean = False
                                          Dim v As Object = r.Cells(e.ColumnIndex).Value
                                          If v IsNot Nothing AndAlso Not IsDBNull(v) Then Boolean.TryParse(v.ToString(), actual)
                                          r.Cells(e.ColumnIndex).Value = Not actual
                                          g.InvalidateCell(e.ColumnIndex, e.RowIndex)
                                      End Sub
            AddHandler dgv.ColumnHeaderMouseClick, Sub(sender, e)
                                                       If e.ColumnIndex < 0 Then Exit Sub
                                                       Dim g As DataGridView = DirectCast(sender, DataGridView)
                                                       If g.Columns(e.ColumnIndex).Name <> "colSelGantt" OrElse g.RowCount = 0 Then Exit Sub
                                                       Dim haySinMarcar As Boolean = False
                                                       For Each r As DataGridViewRow In g.Rows
                                                           If r.IsNewRow Then Continue For
                                                           Dim marc As Boolean = False
                                                           Dim v As Object = r.Cells(e.ColumnIndex).Value
                                                           If v IsNot Nothing AndAlso Not IsDBNull(v) Then Boolean.TryParse(v.ToString(), marc)
                                                           If Not marc Then
                                                               haySinMarcar = True
                                                               Exit For
                                                           End If
                                                       Next
                                                       For Each r As DataGridViewRow In g.Rows
                                                           If Not r.IsNewRow Then r.Cells(e.ColumnIndex).Value = haySinMarcar
                                                       Next
                                                       g.Refresh()
                                                   End Sub
            AddHandler dgv.DataError, Sub(sender, e)
                                          e.ThrowException = False
                                      End Sub
            AddHandler dgv.Disposed, Sub(sender, e)
                                         Dim g As DataGridView = TryCast(sender, DataGridView)
                                         If g IsNot Nothing Then _grillasConSelectorGantt.Remove(g)
                                     End Sub
        End If
    End Sub

    ''' <summary>
    ''' Elimina la columna checkbox "colSelGantt" al limpiar una grilla para no dejar encabezados huérfanos sin datos.
    ''' </summary>
    Public Shared Sub QuitarColumnaSeleccionGantt(ByVal dgv As DataGridView)
        If dgv Is Nothing OrElse dgv.IsDisposed Then Exit Sub
        If dgv.Columns.Contains("colSelGantt") Then
            dgv.Columns.Remove("colSelGantt")
        End If
    End Sub

    ''' <summary>
    ''' Devuelve únicamente las filas con la casilla "colSelGantt" marcada en verdadero.
    ''' </summary>
    Public Shared Function ObtenerFilasMarcadas(ByVal dgv As DataGridView) As List(Of DataGridViewRow)
        Dim lista As New List(Of DataGridViewRow)()
        If dgv Is Nothing OrElse Not dgv.Columns.Contains("colSelGantt") Then Return lista
        Dim idxSel As Integer = dgv.Columns("colSelGantt").Index
        For Each r As DataGridViewRow In dgv.Rows
            If r.IsNewRow Then Continue For
            Dim v As Object = r.Cells(idxSel).Value
            Dim marc As Boolean = False
            If v IsNot Nothing AndAlso Not IsDBNull(v) Then Boolean.TryParse(v.ToString(), marc)
            If marc Then lista.Add(r)
        Next
        Return lista
    End Function

    ''' <summary>
    ''' Devuelve las filas marcadas con checkbox; si ninguna está marcada y "soloFilaActualSiNoHayMarcadas" es True,
    ''' devuelve las filas seleccionadas o la fila actual; de lo contrario devuelve todas las filas.
    ''' </summary>
    Public Shared Function ObtenerFilasMarcadasOSeleccionadas(ByVal dgv As DataGridView, ByVal soloFilaActualSiNoHayMarcadas As Boolean) As List(Of DataGridViewRow)
        Dim lista As List(Of DataGridViewRow) = ObtenerFilasMarcadas(dgv)
        If lista.Count > 0 OrElse dgv Is Nothing OrElse dgv.RowCount = 0 Then Return lista

        If soloFilaActualSiNoHayMarcadas Then
            If dgv.SelectedRows.Count > 0 Then
                For Each r As DataGridViewRow In dgv.Rows
                    If Not r.IsNewRow AndAlso r.Selected Then lista.Add(r)
                Next
            ElseIf dgv.CurrentRow IsNot Nothing AndAlso Not dgv.CurrentRow.IsNewRow Then
                lista.Add(dgv.CurrentRow)
            End If
        Else
            For Each r As DataGridViewRow In dgv.Rows
                If Not r.IsNewRow Then lista.Add(r)
            Next
        End If
        Return lista
    End Function

    Public Structure InformacionInstalacion
        Public Version As String
        Public VersionArchivo As String
        Public FechaHoraInstalacion As String
        Public OrigenRegistro As String
        Public RutaInstalacion As String
    End Structure

    Private Shared Function LeerValorRegistro(ByVal root As RegistryKey, ByVal subKeyPath As String, ByVal valueName As String) As String
        If root Is Nothing OrElse String.IsNullOrWhiteSpace(subKeyPath) Then Return String.Empty
        Try
            Using k As RegistryKey = root.OpenSubKey(subKeyPath, False)
                If k IsNot Nothing Then
                    Dim v As Object = k.GetValue(valueName)
                    If v IsNot Nothing Then
                        Dim s As String = v.ToString().Trim()
                        If Not String.IsNullOrWhiteSpace(s) Then Return s
                    End If
                End If
            End Using
        Catch
        End Try
        Return String.Empty
    End Function

    Private Shared Function LeerValorRegistroMultiVista(ByVal hive As RegistryHive, ByVal subKeyPath As String, ByVal valueName As String) As String
        For Each vista As RegistryView In New RegistryView() {RegistryView.Registry64, RegistryView.Registry32, RegistryView.Default}
            Try
                Using baseKey As RegistryKey = RegistryKey.OpenBaseKey(hive, vista)
                    Dim val As String = LeerValorRegistro(baseKey, subKeyPath, valueName)
                    If Not String.IsNullOrWhiteSpace(val) Then Return val
                End Using
            Catch
            End Try
        Next
        Return String.Empty
    End Function

    ''' <summary>
    ''' Devuelve la versión semántica de la aplicación definida centralizadamente en VERSION.txt.
    ''' </summary>
    Public Shared Function ObtenerVersionAplicacion() As String
        Try
            Dim asm As Assembly = Assembly.GetExecutingAssembly()
            Dim infoAttr = asm.GetCustomAttribute(Of AssemblyInformationalVersionAttribute)()
            If infoAttr IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(infoAttr.InformationalVersion) Then
                Dim verTxt As String = infoAttr.InformationalVersion.Split("+"c)(0).Trim()
                If Not String.IsNullOrWhiteSpace(verTxt) Then Return verTxt
            End If

            Dim v As Version = asm.GetName().Version
            If v IsNot Nothing Then
                Return String.Format("{0}.{1}.{2}", v.Major, v.Minor, Math.Max(0, v.Build))
            End If
        Catch
        End Try
        Return "2026.3.4"
    End Function

    ''' <summary>
    ''' Indica si la aplicación se está ejecutando desde un paquete portable (archivo marcador portable.mode junto al ejecutable).
    ''' </summary>
    Public Shared Function EsModoPortable() As Boolean
        Try
            Dim baseDir As String = AppDomain.CurrentDomain.BaseDirectory
            If Not String.IsNullOrWhiteSpace(baseDir) Then
                Return File.Exists(Path.Combine(baseDir, "portable.mode"))
            End If
        Catch
        End Try
        Return False
    End Function

    ''' <summary>
    ''' Devuelve versión, compilación, ruta y día/hora exacta de instalación (desde modo portable, Registro Windows o marca temporal del ejecutable).
    ''' </summary>
    Public Shared Function ObtenerInformacionInstalacion() As InformacionInstalacion
        Dim info As New InformacionInstalacion()
        info.Version = ObtenerVersionAplicacion()
        Try
            Dim v As Version = Assembly.GetExecutingAssembly().GetName().Version
            info.VersionArchivo = If(v IsNot Nothing, v.ToString(), info.Version & ".0")
        Catch
            info.VersionArchivo = info.Version & ".0"
        End Try

        Dim rutaExe As String = String.Empty
        Try
            rutaExe = Environment.ProcessPath
        Catch
        End Try
        If String.IsNullOrWhiteSpace(rutaExe) Then
            Try
                rutaExe = Application.ExecutablePath
            Catch
            End Try
        End If
        Dim rutaAsmDir As String = String.Empty
        Try
            Dim loc As String = Assembly.GetExecutingAssembly().Location
            If Not String.IsNullOrWhiteSpace(loc) Then rutaAsmDir = Path.GetDirectoryName(loc)
        Catch
        End Try
        info.RutaInstalacion = If(Not String.IsNullOrWhiteSpace(rutaAsmDir), rutaAsmDir, Application.StartupPath)

        Dim dtFile As DateTime = DateTime.Now
        If Not String.IsNullOrWhiteSpace(rutaExe) AndAlso File.Exists(rutaExe) Then
            dtFile = File.GetLastWriteTime(rutaExe)
        End If

        If EsModoPortable() Then
            info.FechaHoraInstalacion = dtFile.ToString("dd-MM-yyyy HH:mm:ss")
            info.OrigenRegistro = "Paquete Portable (.NET 11 x64)"
            info.RutaInstalacion = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            Return info
        End If

        Const subKeyApp As String = "Software\Cambiaso\SistemaMantencion"
        Const subKeyUninst As String = "Software\Microsoft\Windows\CurrentVersion\Uninstall\{81543D95-46BE-4730-8A08-A163B21205D7}_is1"

        Dim fechaReg As String = LeerValorRegistroMultiVista(RegistryHive.CurrentUser, subKeyApp, "InstallDate")
        If String.IsNullOrWhiteSpace(fechaReg) Then
            fechaReg = LeerValorRegistroMultiVista(RegistryHive.LocalMachine, subKeyApp, "InstallDate")
        End If
        If Not String.IsNullOrWhiteSpace(fechaReg) Then
            info.FechaHoraInstalacion = fechaReg
            info.OrigenRegistro = "Registro de instalación Windows"
            Dim rutaReg As String = LeerValorRegistroMultiVista(RegistryHive.CurrentUser, subKeyApp, "InstallDir")
            If String.IsNullOrWhiteSpace(rutaReg) Then
                rutaReg = LeerValorRegistroMultiVista(RegistryHive.LocalMachine, subKeyApp, "InstallDir")
            End If
            If Not String.IsNullOrWhiteSpace(rutaReg) Then info.RutaInstalacion = rutaReg
            Return info
        End If

        Dim fechaUninst As String = LeerValorRegistroMultiVista(RegistryHive.CurrentUser, subKeyUninst, "InstallDate")
        If String.IsNullOrWhiteSpace(fechaUninst) Then
            fechaUninst = LeerValorRegistroMultiVista(RegistryHive.LocalMachine, subKeyUninst, "InstallDate")
        End If

        Dim dtParsed As DateTime
        If Not String.IsNullOrWhiteSpace(fechaUninst) AndAlso DateTime.TryParseExact(fechaUninst, "yyyyMMdd", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, dtParsed) Then
            info.FechaHoraInstalacion = New DateTime(dtParsed.Year, dtParsed.Month, dtParsed.Day, dtFile.Hour, dtFile.Minute, dtFile.Second).ToString("dd-MM-yyyy HH:mm:ss")
            info.OrigenRegistro = "Registro de instalador del sistema"
            Return info
        End If

        info.FechaHoraInstalacion = dtFile.ToString("dd-MM-yyyy HH:mm:ss")
        info.OrigenRegistro = "Marca temporal de compilación / ejecutable"
        Return info
    End Function
End Class
