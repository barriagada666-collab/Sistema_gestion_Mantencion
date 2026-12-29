Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

''' <summary>
''' Renderizador GDI+ corporativo de alta velocidad para todos los TreeView del sistema (Opción 1: Jerarquía Ejecutiva sin badges).
''' Características: tamaños y pesos tipográficos escalonados según nivel jerárquico, mayor espaciado, doble búfer nativo sin parpadeo,
''' eliminación de líneas punteadas heredadas y resaltado cromático diferenciado para Selección, Check activo, Hover y Búsqueda.
''' </summary>
Public NotInheritable Class TreeViewModernoRenderer

    Private Const TVM_SETEXTENDEDSTYLE As Integer = &H112C
    Private Const TVS_EX_DOUBLEBUFFER As Integer = &H4

    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Private Shared Function SendMessage(ByVal hWnd As IntPtr, ByVal msg As Integer, ByVal wParam As IntPtr, ByVal lParam As IntPtr) As IntPtr
    End Function

    Private Class TreeVisualState
        Public HoveredNode As TreeNode = Nothing
        Public TextPadLeft As Integer = 4
        Public ChevOffsetNoCheck As Integer = -11
        Public ChevOffsetWithCheck As Integer = -27
        Public CheckOffsetWithCheck As Integer = -10
    End Class

    Private Shared ReadOnly _estados As New ConditionalWeakTable(Of TreeView, TreeVisualState)()

    ' Fuentes cacheadas por nivel jerárquico (0 = Empresa, 1 = Planta, 2 = Sección, 3 = Máquina, 4+ = Componente)
    Private Shared ReadOnly _fontBase As New Font("Segoe UI", 9.25F, FontStyle.Regular)
    Private Shared ReadOnly _fontNivel0 As New Font("Segoe UI", 10.5F, FontStyle.Bold)
    Private Shared ReadOnly _fontNivel1 As New Font("Segoe UI", 9.75F, FontStyle.Bold)
    Private Shared ReadOnly _fontNivel2 As New Font("Segoe UI", 9.0F, FontStyle.Bold)
    Private Shared ReadOnly _fontNivel3Reg As New Font("Segoe UI", 8.5F, FontStyle.Regular)
    Private Shared ReadOnly _fontNivel3Bold As New Font("Segoe UI", 8.5F, FontStyle.Bold)
    Private Shared ReadOnly _fontNivel4Reg As New Font("Segoe UI", 8.0F, FontStyle.Regular)
    Private Shared ReadOnly _fontNivel4Bold As New Font("Segoe UI", 8.0F, FontStyle.Bold)

    ' Colores cacheados alineados con la paleta institucional (#0F2D44 · #025E87 · #0191B3 · #66C9D3)
    Private Shared ReadOnly _colRootFondo As Color = Color.FromArgb(238, 245, 248)      ' #EEF5F8
    Private Shared ReadOnly _colRootBorde As Color = Color.FromArgb(207, 227, 236)      ' #CFE3EC
    Private Shared ReadOnly _colCheckFondo As Color = Color.FromArgb(227, 245, 248)     ' #E3F5F8
    Private Shared ReadOnly _colHoverFondo As Color = Color.FromArgb(240, 246, 250)     ' #F0F6FA
    Private Shared ReadOnly _colDisabledFondo As Color = Color.FromArgb(241, 245, 249)  ' #F1F5F9
    Private Shared ReadOnly _colNivel2Texto As Color = Color.FromArgb(14, 116, 144)     ' #0E7490
    Private Shared ReadOnly _colNivel3Texto As Color = Color.FromArgb(30, 41, 59)       ' #1E293B
    Private Shared ReadOnly _colNivel4Texto As Color = Color.FromArgb(100, 116, 139)    ' #64748B
    Private Shared ReadOnly _colCheckBordeOff As Color = Color.FromArgb(148, 163, 184)  ' #94A3B8
    Private Shared ReadOnly _colDisabledTexto As Color = Color.FromArgb(148, 163, 184)  ' #94A3B8

    ' Pinceles y lápices cacheados (cero asignaciones GDI en cada repintado)
    Private Shared ReadOnly _brWhite As New SolidBrush(Color.White)
    Private Shared ReadOnly _brRootFondo As New SolidBrush(_colRootFondo)
    Private Shared ReadOnly _brCheckFondo As New SolidBrush(_colCheckFondo)
    Private Shared ReadOnly _brHoverFondo As New SolidBrush(_colHoverFondo)
    Private Shared ReadOnly _brSearchFondo As New SolidBrush(Utilitarios.ColorBotonHover)
    Private Shared ReadOnly _brDisabledFondo As New SolidBrush(_colDisabledFondo)
    Private Shared ReadOnly _brSeleccion As New SolidBrush(Utilitarios.ColorPrimario)
    Private Shared ReadOnly _brSecundario As New SolidBrush(Utilitarios.ColorSecundario)
    Private Shared ReadOnly _brAcento As New SolidBrush(Utilitarios.ColorAcento)

    Private Shared ReadOnly _penRootBorde As New Pen(_colRootBorde, 1.0F)
    Private Shared ReadOnly _penSearchBorde As New Pen(Utilitarios.ColorSecundario, 1.0F)
    Private Shared ReadOnly _penCheckBordeOff As New Pen(_colCheckBordeOff, 1.3F)
    Private Shared ReadOnly _penCheckBordeWhite As New Pen(Color.White, 1.3F)
    Private Shared ReadOnly _penCheckBordeAcento As New Pen(Utilitarios.ColorAcento, 1.3F)
    Private Shared ReadOnly _penCheckFillBorde As New Pen(Utilitarios.ColorSecundario, 1.3F)
    Private Shared ReadOnly _penTickWhite As New Pen(Color.White, 1.9F) With {
        .StartCap = LineCap.Round,
        .EndCap = LineCap.Round,
        .LineJoin = LineJoin.Round
    }
    Private Shared ReadOnly _penChevAzul As New Pen(Utilitarios.ColorPrimario, 1.65F) With {
        .StartCap = LineCap.Round,
        .EndCap = LineCap.Round
    }
    Private Shared ReadOnly _penChevBlanco As New Pen(Color.White, 1.65F) With {
        .StartCap = LineCap.Round,
        .EndCap = LineCap.Round
    }
    Private Shared ReadOnly _penChevGris As New Pen(_colDisabledTexto, 1.65F) With {
        .StartCap = LineCap.Round,
        .EndCap = LineCap.Round
    }

    Private Sub New()
    End Sub

    Public Shared Sub Configurar(ByVal tv As TreeView)
        If tv Is Nothing OrElse tv.IsDisposed Then Exit Sub

        Dim existente As TreeVisualState = Nothing
        Dim primeraVez As Boolean = Not _estados.TryGetValue(tv, existente)
        If primeraVez Then
            _estados.Add(tv, New TreeVisualState())
        End If

        Utilitarios.HabilitarDobleBuffer(tv)
        If tv.Font Is Nothing OrElse Math.Abs(tv.Font.Size - _fontBase.Size) > 0.1F OrElse
           Not String.Equals(tv.Font.FontFamily.Name, _fontBase.FontFamily.Name, StringComparison.OrdinalIgnoreCase) Then
            tv.Font = _fontBase
        End If

        tv.HideSelection = False
        tv.ShowLines = False
        tv.ShowPlusMinus = True
        tv.ShowRootLines = True
        tv.FullRowSelect = True
        tv.HotTracking = False
        tv.ShowNodeToolTips = True
        tv.BackColor = Color.White
        tv.ForeColor = Utilitarios.ColorTextoPrincipal
        tv.LineColor = Utilitarios.ColorGrisAzulado
        tv.BorderStyle = BorderStyle.FixedSingle
        tv.Indent = 15
        tv.ItemHeight = 26
        tv.DrawMode = TreeViewDrawMode.OwnerDrawAll

        If tv.IsHandleCreated Then
            AplicarEstiloDobleBufferNativo(tv)
        End If

        If primeraVez Then
            AddHandler tv.HandleCreated, AddressOf AlCrearHandle
            AddHandler tv.DrawNode, AddressOf AlDibujarNodo
            AddHandler tv.MouseMove, AddressOf AlMoverMouse
            AddHandler tv.MouseLeave, AddressOf AlSalirMouse
            AddHandler tv.SizeChanged, AddressOf AlCambiarTamano
            AddHandler tv.EnabledChanged, AddressOf AlCambiarHabilitado
        End If
    End Sub

    Private Shared Sub AplicarEstiloDobleBufferNativo(ByVal tv As TreeView)
        Try
            If tv IsNot Nothing AndAlso tv.IsHandleCreated AndAlso Not tv.IsDisposed Then
                SendMessage(tv.Handle, TVM_SETEXTENDEDSTYLE, CType(TVS_EX_DOUBLEBUFFER, IntPtr), CType(TVS_EX_DOUBLEBUFFER, IntPtr))
            End If
        Catch
        End Try
    End Sub

    Private Shared Sub AlCrearHandle(ByVal sender As Object, ByVal e As EventArgs)
        Dim tv = TryCast(sender, TreeView)
        If tv IsNot Nothing Then AplicarEstiloDobleBufferNativo(tv)
    End Sub

    Private Shared Sub AlCambiarTamano(ByVal sender As Object, ByVal e As EventArgs)
        Dim tv = TryCast(sender, TreeView)
        If tv IsNot Nothing AndAlso Not tv.IsDisposed Then tv.Invalidate()
    End Sub

    Private Shared Sub AlCambiarHabilitado(ByVal sender As Object, ByVal e As EventArgs)
        Dim tv = TryCast(sender, TreeView)
        If tv IsNot Nothing AndAlso Not tv.IsDisposed Then tv.Invalidate()
    End Sub

    Private Shared Sub AlSalirMouse(ByVal sender As Object, ByVal e As EventArgs)
        Dim tv = TryCast(sender, TreeView)
        If tv Is Nothing OrElse tv.IsDisposed Then Exit Sub
        Dim st As TreeVisualState = Nothing
        If _estados.TryGetValue(tv, st) AndAlso st.HoveredNode IsNot Nothing Then
            Dim prev As TreeNode = st.HoveredNode
            st.HoveredNode = Nothing
            InvalidarFilaNodo(tv, prev)
        End If
    End Sub

    Private Shared Sub AlMoverMouse(ByVal sender As Object, ByVal e As MouseEventArgs)
        Dim tv = TryCast(sender, TreeView)
        If tv Is Nothing OrElse tv.IsDisposed OrElse Not tv.Enabled Then Exit Sub
        Dim st As TreeVisualState = Nothing
        If Not _estados.TryGetValue(tv, st) Then Exit Sub

        Dim ht As TreeViewHitTestInfo = tv.HitTest(e.Location)
        Dim nuevo As TreeNode = ht.Node
        If nuevo IsNot Nothing AndAlso String.Equals(nuevo.Name, Nodo.NODO_CARGA_PENDIENTE_KEY, StringComparison.Ordinal) Then
            nuevo = Nothing
        End If

        If Not Object.ReferenceEquals(nuevo, st.HoveredNode) Then
            Dim prev As TreeNode = st.HoveredNode
            st.HoveredNode = nuevo
            InvalidarFilaNodo(tv, prev)
            InvalidarFilaNodo(tv, nuevo)
        End If
    End Sub

    Private Shared Sub InvalidarFilaNodo(ByVal tv As TreeView, ByVal n As TreeNode)
        If tv Is Nothing OrElse n Is Nothing OrElse tv.IsDisposed OrElse n.TreeView IsNot tv Then Exit Sub
        If Not n.IsVisible Then Exit Sub
        Dim b As Rectangle = n.Bounds
        If b.Height <= 0 Then b.Height = tv.ItemHeight
        tv.Invalidate(New Rectangle(0, b.Y, tv.ClientSize.Width, Math.Max(b.Height, tv.ItemHeight) + 2))
    End Sub

    Private Shared Function ObtenerFuenteNivel(ByVal nivel As Integer, ByVal destacado As Boolean) As Font
        Select Case nivel
            Case 0
                Return _fontNivel0
            Case 1
                Return _fontNivel1
            Case 2
                Return _fontNivel2
            Case 3
                Return If(destacado, _fontNivel3Bold, _fontNivel3Reg)
            Case Else
                Return If(destacado, _fontNivel4Bold, _fontNivel4Reg)
        End Select
    End Function

    Private Shared Function ObtenerColorTextoNormal(ByVal nivel As Integer) As Color
        Select Case nivel
            Case 0
                Return Utilitarios.ColorDeepNavy
            Case 1
                Return Utilitarios.ColorPrimario
            Case 2
                Return _colNivel2Texto
            Case 3
                Return _colNivel3Texto
            Case Else
                Return _colNivel4Texto
        End Select
    End Function

    Private Shared Function CrearRutaRedondeada(ByVal r As Rectangle, ByVal radio As Integer) As GraphicsPath
        Dim gp As New GraphicsPath()
        Dim d As Integer = Math.Max(2, radio * 2)
        If d > r.Width Then d = r.Width
        If d > r.Height Then d = r.Height
        gp.AddArc(r.X, r.Y, d, d, 180, 90)
        gp.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        gp.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        gp.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        gp.CloseFigure()
        Return gp
    End Function

    Private Shared Sub AlDibujarNodo(ByVal sender As Object, ByVal e As DrawTreeNodeEventArgs)
        Dim tv = TryCast(sender, TreeView)
        Dim n As TreeNode = e.Node
        If tv Is Nothing OrElse n Is Nothing Then Exit Sub
        If e.Bounds.Width <= 0 OrElse e.Bounds.Height <= 0 Then Exit Sub

        Dim g As Graphics = e.Graphics
        Dim habilitado As Boolean = tv.Enabled
        Dim esPlaceholder As Boolean = String.Equals(n.Name, Nodo.NODO_CARGA_PENDIENTE_KEY, StringComparison.Ordinal)

        Dim rowBounds As New Rectangle(0, e.Bounds.Y, tv.ClientSize.Width, e.Bounds.Height)
        g.FillRectangle(_brWhite, rowBounds)
        If esPlaceholder Then Exit Sub

        Dim st As TreeVisualState = Nothing
        _estados.TryGetValue(tv, st)

        Dim nivel As Integer = n.Level
        Dim esSel As Boolean = (n Is tv.SelectedNode) OrElse ((e.State And TreeNodeStates.Selected) <> 0)
        Dim esChk As Boolean = tv.CheckBoxes AndAlso n.Checked
        Dim esBusqueda As Boolean = (Not esSel AndAlso n.BackColor = Utilitarios.ColorBotonHover)
        Dim esHover As Boolean = (habilitado AndAlso Not esSel AndAlso st IsNot Nothing AndAlso n Is st.HoveredNode)

        Dim pillRect As New Rectangle(2, e.Bounds.Y + 1, Math.Max(24, tv.ClientSize.Width - 4), Math.Max(14, e.Bounds.Height - 2))
        Dim prevSmooth As SmoothingMode = g.SmoothingMode
        Dim prevHint As TextRenderingHint = g.TextRenderingHint
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

        Try
            ' 1. Fondo y borde redondeado según estado (Opción 1 sin badges)
            Dim brFondo As SolidBrush = Nothing
            Dim penBorde As Pen = Nothing
            Dim brAccentIzq As SolidBrush = Nothing

            If Not habilitado Then
                If esSel OrElse esChk Then
                    brFondo = _brDisabledFondo
                End If
            ElseIf esSel Then
                brFondo = _brSeleccion
                brAccentIzq = _brAcento
            ElseIf esChk Then
                brFondo = _brCheckFondo
                brAccentIzq = _brSecundario
            ElseIf esBusqueda Then
                brFondo = _brSearchFondo
                penBorde = _penSearchBorde
            ElseIf esHover Then
                brFondo = _brHoverFondo
            ElseIf nivel = 0 Then
                brFondo = _brRootFondo
                penBorde = _penRootBorde
            End If

            If brFondo IsNot Nothing Then
                Using gp As GraphicsPath = CrearRutaRedondeada(pillRect, 5)
                    g.FillPath(brFondo, gp)
                    If penBorde IsNot Nothing Then
                        g.DrawPath(penBorde, gp)
                    End If
                End Using
            End If

            If brAccentIzq IsNot Nothing AndAlso pillRect.Height >= 10 Then
                g.FillRectangle(brAccentIzq, pillRect.X + 2, pillRect.Y + 4, 3, pillRect.Height - 8)
            End If

            ' 2. Geometría exacta sincronizada con hit-test nativo de WinForms (n.Bounds.Left)
            Dim textLeftNative As Integer = n.Bounds.Left
            Dim midY As Integer = e.Bounds.Y + (e.Bounds.Height \ 2)
            Dim tieneHijos As Boolean = (n.Nodes.Count > 0)

            ' 2A. Chevrón de expansión/colapso (limpio, sin líneas punteadas)
            Dim chevCx As Integer = textLeftNative + If(tv.CheckBoxes, -25, -11)
            If tieneHijos AndAlso chevCx >= 4 AndAlso chevCx <= tv.ClientSize.Width - 8 Then
                Dim pChev As Pen = If(Not habilitado, _penChevGris, If(esSel, _penChevBlanco, _penChevAzul))
                If n.IsExpanded Then
                    g.DrawLine(pChev, chevCx - 3, midY - 2, chevCx, midY + 2)
                    g.DrawLine(pChev, chevCx, midY + 2, chevCx + 3, midY - 2)
                Else
                    g.DrawLine(pChev, chevCx - 2, midY - 3, chevCx + 2, midY)
                    g.DrawLine(pChev, chevCx + 2, midY, chevCx - 2, midY + 3)
                End If
            End If

            ' 2B. Casilla de verificación redondeada (CheckBox activo = Turquesa #0191B3 con visto blanco)
            If tv.CheckBoxes Then
                Dim chkCx As Integer = textLeftNative - 10
                Const chkTam As Integer = 14
                Dim chkRect As New Rectangle(chkCx - (chkTam \ 2), midY - (chkTam \ 2), chkTam, chkTam)
                If chkRect.Right >= 6 AndAlso chkRect.Left <= tv.ClientSize.Width - 6 Then
                    Using gpChk As GraphicsPath = CrearRutaRedondeada(chkRect, 3)
                        If esChk Then
                            g.FillPath(If(habilitado, _brSecundario, _brDisabledFondo), gpChk)
                            g.DrawPath(If(Not habilitado, _penCheckBordeOff, If(esSel, _penCheckBordeAcento, _penCheckFillBorde)), gpChk)
                            g.DrawLine(_penTickWhite, chkRect.X + 3, midY, chkRect.X + 6, midY + 3)
                            g.DrawLine(_penTickWhite, chkRect.X + 6, midY + 3, chkRect.X + 11, midY - 3)
                        Else
                            g.FillPath(_brWhite, gpChk)
                            g.DrawPath(If(esSel AndAlso habilitado, _penCheckBordeWhite, _penCheckBordeOff), gpChk)
                        End If
                    End Using
                End If
            End If

            ' 3. Texto jerárquico con tamaño y color según nivel (SIN recorte ni badges)
            Dim destacadoTexto As Boolean = (esSel OrElse esChk OrElse esBusqueda)
            Dim fuenteTexto As Font = ObtenerFuenteNivel(nivel, destacadoTexto)
            Dim colorTexto As Color
            If Not habilitado Then
                colorTexto = _colDisabledTexto
            ElseIf esSel Then
                colorTexto = Color.White
            ElseIf esChk Then
                colorTexto = Utilitarios.ColorDeepNavy
            ElseIf esBusqueda Then
                colorTexto = Utilitarios.ColorPrimario
            Else
                colorTexto = ObtenerColorTextoNormal(nivel)
            End If

            Dim textX As Integer = Math.Max(6, textLeftNative)
            Dim textW As Integer = Math.Max(12, pillRect.Right - textX - 4)
            Dim textRect As New Rectangle(textX, pillRect.Y, textW, pillRect.Height)
            TextRenderer.DrawText(g,
                                    n.Text,
                                    fuenteTexto,
                                    textRect,
                                    colorTexto,
                                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        Finally
            g.SmoothingMode = prevSmooth
            g.TextRenderingHint = prevHint
        End Try
    End Sub

    ''' <summary>
    ''' Devuelve la geometría exacta esperada de Chevrón y CheckBox para un nodo visible (útil en diagnósticos y pruebas).
    ''' </summary>
    Public Shared Function ObtenerGeometriaNodo(ByVal tv As TreeView, ByVal n As TreeNode) As (ChevRect As Rectangle, ChkRect As Rectangle, PillRect As Rectangle)
        If tv Is Nothing OrElse n Is Nothing Then Return (Rectangle.Empty, Rectangle.Empty, Rectangle.Empty)
        Dim nb As Rectangle = n.Bounds
        Dim midY As Integer = nb.Y + (nb.Height \ 2)
        Dim chevCx As Integer = nb.Left + If(tv.CheckBoxes, -25, -11)
        Dim chevRect As New Rectangle(chevCx - 6, midY - 6, 12, 12)
        Dim chkRect As Rectangle = Rectangle.Empty
        If tv.CheckBoxes Then
            Dim chkCx As Integer = nb.Left - 10
            chkRect = New Rectangle(chkCx - 7, midY - 7, 14, 14)
        End If
        Dim pillRect As New Rectangle(2, nb.Y + 1, Math.Max(24, tv.ClientSize.Width - 4), Math.Max(14, nb.Height - 2))
        Return (chevRect, chkRect, pillRect)
    End Function
End Class
