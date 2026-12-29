Imports System.Drawing
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms

''' <summary>
''' Utilidades centralizadas de diseño responsivo, dimensionamiento uniforme de botones,
''' alineación de barras de operaciones y separación segura de contenedores en Windows Forms.
''' </summary>
Public NotInheritable Class UiLayoutHelper
    Private Sub New()
    End Sub

    Public Const AltoBotonEstandar As Integer = 30
    Public Const GapBotonesEstandar As Integer = 8
    Private Shared ReadOnly _barrasVinculadas As New ConditionalWeakTable(Of Control, Action)()

    ''' <summary>
    ''' Escala una imagen a 16x16 px de alta calidad si excede ese tamaño.
    ''' </summary>
    Public Shared Function EscalarIcono16(ByVal origen As Image) As Image
        If origen Is Nothing Then Return Nothing
        If origen.Width <= 16 AndAlso origen.Height <= 16 Then Return origen
        Dim bmp As New Bitmap(16, 16)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality
            g.DrawImage(origen, 0, 0, 16, 16)
        End Using
        Return bmp
    End Function

    ''' <summary>
    ''' Calcula el ancho mínimo recomendado para que un botón muestre su ícono (si tiene) y texto sin recortes.
    ''' </summary>
    Public Shared Function CalcularAnchoMinimoBoton(ByVal btn As Button, Optional ByVal anchoMinimoBase As Integer = 74) As Integer
        If btn Is Nothing Then Return anchoMinimoBase
        Dim textoLimpio As String = If(btn.Text, String.Empty).Replace("&", String.Empty).Trim()
        If String.IsNullOrEmpty(textoLimpio) Then
            Return Math.Max(28, btn.Width)
        End If
        Dim tamTexto As Size = TextRenderer.MeasureText(textoLimpio, btn.Font)
        Dim anchoIcono As Integer = If(btn.Image IsNot Nothing OrElse btn.BackgroundImage IsNot Nothing, 22, 0)
        Dim margenTexto As Integer = If(anchoIcono > 0, 22, 20)
        Dim anchoCalculado As Integer = anchoIcono + tamTexto.Width + margenTexto
        Return Math.Max(anchoMinimoBase, anchoCalculado)
    End Function

    ''' <summary>
    ''' Estandariza un botón de acción con texto legible, ícono a la izquierda, altura uniforme y tooltip.
    ''' </summary>
    Public Shared Sub ConfigurarBotonAccion(ByVal btn As Button,
                                            ByVal texto As String,
                                            Optional ByVal icono As Image = Nothing,
                                            Optional ByVal altura As Integer = AltoBotonEstandar,
                                            Optional ByVal tip As ToolTip = Nothing,
                                            Optional ByVal tooltipTexto As String = Nothing,
                                            Optional ByVal anchoMinimo As Integer = 76)
        If btn Is Nothing Then Exit Sub
        btn.AutoSize = False
        btn.BackgroundImage = Nothing
        btn.BackgroundImageLayout = ImageLayout.None
        btn.Text = texto
        If icono IsNot Nothing Then
            btn.Image = EscalarIcono16(icono)
        ElseIf btn.Image IsNot Nothing AndAlso (btn.Image.Width > 16 OrElse btn.Image.Height > 16) Then
            btn.Image = EscalarIcono16(btn.Image)
        End If
        btn.ImageAlign = ContentAlignment.MiddleLeft
        btn.TextAlign = ContentAlignment.MiddleCenter
        btn.TextImageRelation = TextImageRelation.ImageBeforeText
        btn.Padding = New Padding(5, 0, 5, 0)
        btn.Cursor = Cursors.Hand
        btn.Height = Math.Max(28, altura)
        btn.Width = CalcularAnchoMinimoBoton(btn, anchoMinimo)
        If tip IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(tooltipTexto) Then
            tip.SetToolTip(btn, tooltipTexto)
        End If
    End Sub

    ''' <summary>
    ''' Normaliza un micro-botón icónico inline (+ / - / buscar / gestionar) sin texto para evitar recortes.
    ''' </summary>
    Public Shared Sub ConfigurarMicroBotonIcono(ByVal btn As Button,
                                                Optional ByVal ancho As Integer = 28,
                                                Optional ByVal alto As Integer = 26,
                                                Optional ByVal icono As Image = Nothing,
                                                Optional ByVal tip As ToolTip = Nothing,
                                                Optional ByVal tooltipTexto As String = Nothing)
        If btn Is Nothing Then Exit Sub
        btn.AutoSize = False
        btn.Text = String.Empty
        btn.BackgroundImage = Nothing
        If icono IsNot Nothing Then
            btn.Image = EscalarIcono16(icono)
        ElseIf btn.Image IsNot Nothing AndAlso (btn.Image.Width > 16 OrElse btn.Image.Height > 16) Then
            btn.Image = EscalarIcono16(btn.Image)
        End If
        btn.ImageAlign = ContentAlignment.MiddleCenter
        btn.TextImageRelation = TextImageRelation.Overlay
        btn.Padding = New Padding(0)
        btn.Cursor = Cursors.Hand
        btn.Size = New Size(Math.Max(26, ancho), Math.Max(24, alto))
        If tip IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(tooltipTexto) Then
            tip.SetToolTip(btn, tooltipTexto)
        End If
    End Sub

    ''' <summary>
    ''' Distribuye horizontalmente los botones indicados dentro de un contenedor sin solapamientos ni recortes,
    ''' expandiendo opcionalmente el ancho y alto del contenedor para ajustarse con holgura.
    ''' </summary>
    Public Shared Sub DistribuirFilaBotones(ByVal contenedor As Control,
                                            ByVal botonesEnOrden() As Button,
                                            Optional ByVal margenIzq As Integer = 10,
                                            Optional ByVal topY As Integer = -1,
                                            Optional ByVal gap As Integer = GapBotonesEstandar,
                                            Optional ByVal altura As Integer = AltoBotonEstandar,
                                            Optional ByVal margenDer As Integer = 10,
                                            Optional ByVal margenInf As Integer = 10,
                                            Optional ByVal expandirContenedor As Boolean = True,
                                            Optional ByVal preservarAnchoMayor As Boolean = False)
        If contenedor Is Nothing OrElse botonesEnOrden Is Nothing Then Exit Sub
        Dim visibles As New List(Of Button)()
        For Each b As Button In botonesEnOrden
            If b IsNot Nothing Then
                b.Anchor = AnchorStyles.Top Or AnchorStyles.Left
                b.Height = Math.Max(28, altura)
                Dim minW As Integer = CalcularAnchoMinimoBoton(b, 74)
                b.Width = If(preservarAnchoMayor, Math.Max(b.Width, minW), minW)
                If b.Visible Then visibles.Add(b)
            End If
        Next
        If visibles.Count = 0 Then Exit Sub

        Dim minTop As Integer = If(TypeOf contenedor Is GroupBox, 18, 8)
        Dim y As Integer = If(topY >= 0, Math.Max(minTop, topY), Math.Max(minTop, (contenedor.ClientSize.Height - altura) \ 2))
        Dim x As Integer = margenIzq
        For Each b As Button In visibles
            b.Location = New Point(x, y)
            x += b.Width + gap
        Next

        Dim anchoNecesario As Integer = (x - gap) + margenDer
        Dim altoNecesario As Integer = y + altura + margenInf
        If expandirContenedor Then
            If contenedor.Width < anchoNecesario Then contenedor.Width = anchoNecesario
            If contenedor.Height < altoNecesario Then contenedor.Height = altoNecesario
        End If
    End Sub

    ''' <summary>
    ''' Posiciona una fila de botones alineados a la derecha de una barra o panel acoplado y suscribe
    ''' re-disposición automática ante cambios de tamaño sin depender de Anchor.Right propenso a desbordes MDI.
    ''' </summary>
    Public Shared Sub VincularBarraDerecha(ByVal barra As Control,
                                           ByVal margenDer As Integer,
                                           ByVal topY As Integer,
                                           ByVal gap As Integer,
                                           ByVal altura As Integer,
                                           ByVal ParamArray botonesIzqADer() As Button)
        If barra Is Nothing OrElse botonesIzqADer Is Nothing OrElse botonesIzqADer.Length = 0 Then Exit Sub
        Dim aplicar As Action =
            Sub()
                If barra.IsDisposed Then Exit Sub
                Dim activos As New List(Of Button)()
                Dim totalW As Integer = 0
                For Each b As Button In botonesIzqADer
                    If b Is Nothing Then Continue For
                    b.Anchor = AnchorStyles.Top Or AnchorStyles.Left
                    b.Height = Math.Max(28, altura)
                    b.Width = CalcularAnchoMinimoBoton(b, 74)
                    If b.Visible Then
                        activos.Add(b)
                        totalW += b.Width
                    End If
                Next
                If activos.Count = 0 Then Exit Sub
                totalW += gap * (activos.Count - 1)
                Dim startX As Integer = Math.Max(8, barra.ClientSize.Width - margenDer - totalW)
                Dim x As Integer = startX
                For Each b As Button In activos
                    b.Location = New Point(x, topY)
                    x += b.Width + gap
                Next
            End Sub

        aplicar()
        If Not String.Equals(Convert.ToString(barra.Tag), "__UiBarraDerechaVinculada", StringComparison.Ordinal) Then
            AddHandler barra.SizeChanged, Sub() aplicar()
            If String.IsNullOrEmpty(Convert.ToString(barra.Tag)) Then
                barra.Tag = "__UiBarraDerechaVinculada"
            End If
        End If
    End Sub

    ''' <summary>
    ''' Ubica el título (Label) inmediatamente por encima del borde superior de un Panel sin superponer su borde,
    ''' ajustando la parte superior del Panel y controles asociados cuando no exista espacio previo suficiente.
    ''' </summary>
    Public Shared Sub AjustarTituloSobrePanel(ByVal lbl As Label,
                                              ByVal panelContenido As Control,
                                              Optional ByVal gapY As Integer = 2,
                                              Optional ByVal controlesDebajo() As Control = Nothing)
        If lbl Is Nothing OrElse panelContenido Is Nothing Then Exit Sub
        lbl.BackColor = Color.Transparent
        lbl.Left = panelContenido.Left + 2
        Dim topDeseado As Integer = panelContenido.Top - lbl.Height - gapY
        If topDeseado >= 4 Then
            lbl.Top = topDeseado
        Else
            lbl.Top = 4
            Dim nuevoPanelTop As Integer = lbl.Bottom + gapY
            Dim delta As Integer = nuevoPanelTop - panelContenido.Top
            If delta > 0 Then
                panelContenido.Top = nuevoPanelTop
                If controlesDebajo IsNot Nothing Then
                    For Each c As Control In controlesDebajo
                        If c Is Nothing Then Continue For
                        c.Top += delta
                        If (c.Anchor And AnchorStyles.Bottom) = AnchorStyles.Bottom AndAlso (c.Anchor And AnchorStyles.Top) = AnchorStyles.Top Then
                            c.Height = Math.Max(80, c.Height - delta)
                        End If
                    Next
                End If
            End If
        End If
    End Sub

    ''' <summary>
    ''' Garantiza separación vertical mínima entre un control superior y otro inferior evitando colisiones por escalado MDI/DPI.
    ''' </summary>
    Public Shared Sub SepararVertical(ByVal superior As Control,
                                        ByVal inferior As Control,
                                        Optional ByVal gapY As Integer = 8,
                                        Optional ByVal ajustarAltoInferiorPorAnclaje As Boolean = True)
        If superior Is Nothing OrElse inferior Is Nothing Then Exit Sub
        Dim minTop As Integer = superior.Bottom + gapY
        If inferior.Top < minTop Then
            Dim delta As Integer = minTop - inferior.Top
            inferior.Top = minTop
            If ajustarAltoInferiorPorAnclaje AndAlso (inferior.Anchor And AnchorStyles.Bottom) = AnchorStyles.Bottom AndAlso (inferior.Anchor And AnchorStyles.Top) = AnchorStyles.Top Then
                inferior.Height = Math.Max(80, inferior.Height - delta)
            End If
        ElseIf inferior.Top > minTop + 28 Then
            ' Mantiene holgura razonable sin dejar grietas excesivas tras reconstrucciones en código
            Dim exceso As Integer = inferior.Top - (minTop + 10)
            If exceso > 0 AndAlso (inferior.Anchor And AnchorStyles.Bottom) = AnchorStyles.Bottom AndAlso (inferior.Anchor And AnchorStyles.Top) = AnchorStyles.Top Then
                inferior.Top -= exceso
                inferior.Height += exceso
            End If
        End If
    End Sub

    ''' <summary>
    ''' Garantiza separación horizontal mínima respecto de un panel o árbol a la izquierda.
    ''' </summary>
    Public Shared Sub AlinearALaDerechaDe(ByVal izquierdo As Control,
                                            ByVal derecho As Control,
                                            Optional ByVal gapX As Integer = 12,
                                            Optional ByVal margenDerechoForm As Integer = 12)
        If izquierdo Is Nothing OrElse derecho Is Nothing OrElse derecho.Parent Is Nothing Then Exit Sub
        Dim minLeft As Integer = izquierdo.Right + gapX
        Dim derechoOriginal As Integer = derecho.Right
        If derecho.Left <> minLeft Then
            derecho.Left = minLeft
            If (derecho.Anchor And AnchorStyles.Right) = AnchorStyles.Right Then
                Dim nuevoAncho As Integer = Math.Max(120, Math.Min(derecho.Parent.ClientSize.Width - margenDerechoForm - minLeft, derechoOriginal - minLeft))
                If (derecho.Anchor And AnchorStyles.Left) = AnchorStyles.Left Then
                    derecho.Width = Math.Max(120, derecho.Parent.ClientSize.Width - margenDerechoForm - minLeft)
                Else
                    derecho.Width = nuevoAncho
                End If
            End If
        End If
    End Sub
End Class
