Option Strict Off
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms
Imports Microsoft.Data.SqlClient

Public Class FrmResumenes
    Private Shared ReadOnly _fontResumenBold As New Font("Segoe UI", 9.0F, FontStyle.Bold)
    Private Shared ReadOnly _fontKpiValor As New Font("Segoe UI", 13.5F, FontStyle.Bold)
    Private Shared ReadOnly _fontKpiSub As New Font("Segoe UI", 7.8F, FontStyle.Regular)
    Private Shared ReadOnly _fontKpiTit As New Font("Segoe UI", 8.0F, FontStyle.Bold)

    Private _toolTipResumen As ToolTip
    Private _cargandoCombos As Boolean = False
    Private _cargandoArbol As Boolean = False
    Private _idNodoSelect As String = String.Empty
    Private _nodoAnterior As String = String.Empty
    Private _configuradoDashboard As Boolean = False
    Private _ultimoResultado As EstadisticasService.DashboardResultado
    Private _ultimoFiltro As EstadisticasService.DashboardFiltro

    ' Controles de Filtros Globales (Panel1)
    Private _lblPlanta As Label
    Private _cmbPlanta As ComboBox
    Private _lblSeccion As Label
    Private _cmbSeccion As ComboBox
    Private _lblMaquina As Label
    Private _cmbMaquina As ComboBox
    Private _lblTecnico As Label
    Private _cmbTecnico As ComboBox
    Private _lblEstado As Label
    Private _cmbEstado As ComboBox
    Private _lblTipoMant As Label
    Private _cmbTipoMant As ComboBox
    Private _chkComparar As CheckBox

    ' Controles de Barra de Acciones (Panel2)
    Private _lblPeriodoConsultado As Label
    Private _btnLimpiarFiltros As Button

    ' KPIs adicionales (total 8 KPIs ejecutivos en 4x2)
    Private _pnlCard7 As Panel
    Private _lblTitKpi7 As Label
    Private _lblKpiMp As Label
    Private _pnlCard8 As Panel
    Private _lblTitKpi8 As Label
    Private _lblKpiDetenciones As Label

    ' Subtítulos con variación comparativa e indicadores
    Private _lblSubTotal As Label
    Private _lblSubCumplOt As Label
    Private _lblSubAtrasadas As Label
    Private _lblSubMp As Label
    Private _lblSubDetenciones As Label
    Private _lblSubMaquinas As Label
    Private _lblSubSecciones As Label
    Private _lblSubTecnicos As Label

    ' Nuevas pestañas ejecutivas y controles vectoriales GDI+
    Private _tabGraficos As TabPage
    Private _tblGraficos As TableLayoutPanel
    Private _grafEstados As PanelGraficosGdi
    Private _grafEvolucionMensual As PanelGraficosGdi
    Private _grafDetenciones As PanelGraficosGdi
    Private _grafPreventivo As PanelGraficosGdi
    Private _grafSecciones As PanelGraficosGdi
    Private _grafCausas As PanelGraficosGdi

    Private _tabSeccionesCarga As TabPage
    Private _grillaSecciones As DataGridView
    Private _grillaCargaTecnicos As DataGridView
    Private _grillaAtrasadas As DataGridView

    Private _tabDetencionesMp As TabPage
    Private _grillaDetenciones As DataGridView
    Private _grillaMpResumen As DataGridView
    Private _grillaMpDetalle As DataGridView

    Private _grpCausasFalla As GroupBox
    Private _grillaCausasFalla As DataGridView

    Public Sub New()
        InitializeComponent()
        ConfigurarDashboardEnCodigo()
    End Sub

    Public ReadOnly Property UltimoResultadoDashboard As EstadisticasService.DashboardResultado
        Get
            Return _ultimoResultado
        End Get
    End Property

    Public Shared Sub InvalidarCacheJerarquia()
        EstadisticasService.InvalidarCacheJerarquia()
    End Sub

    Private Shared Function EscalarIcono(ByVal src As Image, ByVal w As Integer, ByVal h As Integer) As Image
        If src Is Nothing Then Return Nothing
        Return New Bitmap(src, New Size(w, h))
    End Function

    Private Sub ConfigurarDashboardEnCodigo()
        If _configuradoDashboard Then Return
        _configuradoDashboard = True

        Me.Text = "Dashboard Estadístico de Mantención"
        Me.ClientSize = New Size(1240, 760)
        Me.MinimumSize = New Size(1160, 680)
        Me.WindowState = FormWindowState.Normal
        Me.KeyPreview = True
        Me.DoubleBuffered = True

        ' Ocultar controles legados superpuestos sin perder compatibilidad con Designer
        Label9.Visible = False
        Label10.Visible = False
        grpDesglose.Visible = False

        ' Panel árbol izquierdo
        txtBuscarNodo.Location = New Point(12, 10)
        txtBuscarNodo.Size = New Size(218, 23)
        arbol7.Location = New Point(12, 38)
        arbol7.Size = New Size(218, Me.ClientSize.Height - 50)
        arbol7.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        arbol7.CheckBoxes = True

        ' Panel 1: Filtros Globales Sincronizados
        Panel1.Location = New Point(238, 8)
        Panel1.Size = New Size(Me.ClientSize.Width - 250, 72)
        Panel1.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Panel1.BackColor = Utilitarios.ColorFondoPanel
        Panel1.BorderStyle = BorderStyle.FixedSingle

        Label1.Text = "Desde:"
        Label1.AutoSize = True
        Label1.Location = New Point(8, 11)
        fecha_ini_resumen.Location = New Point(54, 8)
        fecha_ini_resumen.Size = New Size(98, 23)
        fecha_ini_resumen.Format = DateTimePickerFormat.Short

        Label2.Text = "Hasta:"
        Label2.AutoSize = True
        Label2.Location = New Point(160, 11)
        fecha_fin_resumen.Location = New Point(204, 8)
        fecha_fin_resumen.Size = New Size(98, 23)
        fecha_fin_resumen.Format = DateTimePickerFormat.Short

        _lblPlanta = New Label() With {.Text = "Planta:", .AutoSize = True, .Location = New Point(312, 11), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Utilitarios.ColorTextoPrincipal}
        _cmbPlanta = New ComboBox() With {.Name = "cmbPlantaFiltro", .Location = New Point(362, 8), .Size = New Size(152, 23), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 8.5F)}
        _lblSeccion = New Label() With {.Text = "Sección:", .AutoSize = True, .Location = New Point(524, 11), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Utilitarios.ColorTextoPrincipal}
        _cmbSeccion = New ComboBox() With {.Name = "cmbSeccionFiltro", .Location = New Point(582, 8), .Size = New Size(154, 23), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 8.5F)}
        _lblMaquina = New Label() With {.Text = "Máquina:", .AutoSize = True, .Location = New Point(746, 11), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Utilitarios.ColorTextoPrincipal}
        _cmbMaquina = New ComboBox() With {.Name = "cmbMaquinaFiltro", .Location = New Point(808, 8), .Size = New Size(174, 23), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 8.5F), .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right}

        _lblTecnico = New Label() With {.Text = "Técnico:", .AutoSize = True, .Location = New Point(8, 43), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Utilitarios.ColorTextoPrincipal}
        _cmbTecnico = New ComboBox() With {.Name = "cmbTecnicoFiltro", .Location = New Point(62, 40), .Size = New Size(176, 23), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 8.5F)}
        _lblEstado = New Label() With {.Text = "Estado:", .AutoSize = True, .Location = New Point(248, 43), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Utilitarios.ColorTextoPrincipal}
        _cmbEstado = New ComboBox() With {.Name = "cmbEstadoFiltro", .Location = New Point(298, 40), .Size = New Size(134, 23), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 8.5F)}
        _lblTipoMant = New Label() With {.Text = "Tipo Mant.:", .AutoSize = True, .Location = New Point(442, 43), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Utilitarios.ColorTextoPrincipal}
        _cmbTipoMant = New ComboBox() With {.Name = "cmbTipoMantFiltro", .Location = New Point(516, 40), .Size = New Size(156, 23), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = New Font("Segoe UI", 8.5F)}
        _chkComparar = New CheckBox() With {.Name = "chkCompararPeriodo", .Text = "Comparar período anterior", .AutoSize = True, .Location = New Point(684, 42), .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold), .ForeColor = Utilitarios.ColorPrimario}

        Panel1.Controls.AddRange(New Control() {
            _lblPlanta, _cmbPlanta, _lblSeccion, _cmbSeccion, _lblMaquina, _cmbMaquina,
            _lblTecnico, _cmbTecnico, _lblEstado, _cmbEstado, _lblTipoMant, _cmbTipoMant, _chkComparar
        })

        AddHandler _cmbPlanta.SelectedIndexChanged, AddressOf cmbPlanta_SelectedIndexChanged
        AddHandler _cmbSeccion.SelectedIndexChanged, AddressOf cmbSeccion_SelectedIndexChanged
        AddHandler _chkComparar.CheckedChanged, AddressOf filtroControl_AutoRefresh
        AddHandler _cmbEstado.SelectedIndexChanged, AddressOf filtroControl_AutoRefresh
        AddHandler _cmbTipoMant.SelectedIndexChanged, AddressOf filtroControl_AutoRefresh
        AddHandler _cmbTecnico.SelectedIndexChanged, AddressOf filtroControl_AutoRefresh
        AddHandler _cmbMaquina.SelectedIndexChanged, AddressOf filtroControl_AutoRefresh

        ' Panel 2: Período Consultado + Botones Ejecutivos
        Panel2.Location = New Point(238, 84)
        Panel2.Size = New Size(Me.ClientSize.Width - 250, 44)
        Panel2.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Panel2.BackColor = Color.White
        Panel2.BorderStyle = BorderStyle.FixedSingle

        Dim pw As Integer = Panel2.ClientSize.Width
        _lblPeriodoConsultado = New Label() With {
            .Name = "lblPeriodoConsultado",
            .Text = "Seleccione los filtros y presione Aplicar para consultar.",
            .Font = New Font("Segoe UI", 8.25F, FontStyle.Bold),
            .ForeColor = Utilitarios.ColorDeepNavy,
            .Location = New Point(8, 4),
            .Size = New Size(pw - 498, 34),
            .TextAlign = ContentAlignment.MiddleLeft,
            .AutoEllipsis = True,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }

        btnBuscarRes.Text = "Aplicar"
        btnBuscarRes.Size = New Size(102, 32)
        btnBuscarRes.Location = New Point(pw - 484, 5)
        btnBuscarRes.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBuscarRes.BackgroundImage = Nothing
        btnBuscarRes.Image = EscalarIcono(My.Resources.Resources.icono_buscar1, 16, 16)
        btnBuscarRes.ImageAlign = ContentAlignment.MiddleLeft
        btnBuscarRes.TextImageRelation = TextImageRelation.ImageBeforeText
        btnBuscarRes.Font = _fontResumenBold

        _btnLimpiarFiltros = New Button() With {
            .Name = "btnLimpiarFiltros",
            .Text = "Limpiar",
            .Size = New Size(98, 32),
            .Location = New Point(pw - 376, 5),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .Image = EscalarIcono(My.Resources.Resources._16__Clear_, 16, 16),
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .Font = _fontResumenBold,
            .UseVisualStyleBackColor = True
        }
        AddHandler _btnLimpiarFiltros.Click, AddressOf btnLimpiarFiltros_Click

        btn_exp_excel_res.Text = "XLSX"
        btn_exp_excel_res.Size = New Size(86, 32)
        btn_exp_excel_res.Location = New Point(pw - 272, 5)
        btn_exp_excel_res.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btn_exp_excel_res.BackgroundImage = Nothing
        btn_exp_excel_res.Image = EscalarIcono(My.Resources.Resources.icono_excel1, 16, 16)
        btn_exp_excel_res.ImageAlign = ContentAlignment.MiddleLeft
        btn_exp_excel_res.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_exp_excel_res.Font = _fontResumenBold

        btn_exp_pdf_res.Text = "PDF"
        btn_exp_pdf_res.Size = New Size(82, 32)
        btn_exp_pdf_res.Location = New Point(pw - 180, 5)
        btn_exp_pdf_res.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btn_exp_pdf_res.BackgroundImage = Nothing
        btn_exp_pdf_res.Image = EscalarIcono(My.Resources.Resources.icono_pdf, 16, 16)
        btn_exp_pdf_res.ImageAlign = ContentAlignment.MiddleLeft
        btn_exp_pdf_res.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_exp_pdf_res.Font = _fontResumenBold

        btnSalirRes.Text = "Salir"
        btnSalirRes.Size = New Size(86, 32)
        btnSalirRes.Location = New Point(pw - 92, 5)
        btnSalirRes.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSalirRes.BackgroundImage = Nothing
        btnSalirRes.Image = EscalarIcono(My.Resources.Resources.salir, 16, 16)
        btnSalirRes.ImageAlign = ContentAlignment.MiddleLeft
        btnSalirRes.TextImageRelation = TextImageRelation.ImageBeforeText
        btnSalirRes.Font = _fontResumenBold

        Panel2.Controls.Add(_lblPeriodoConsultado)
        Panel2.Controls.Add(_btnLimpiarFiltros)

        ' Reconstruir pnlKpis -> 4 columnas x 2 filas = 8 tarjetas ejecutivas clicables
        pnlKpis.Location = New Point(238, 132)
        pnlKpis.Size = New Size(Me.ClientSize.Width - 250, 152)
        pnlKpis.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlKpis.BackColor = Color.Transparent
        pnlKpis.BorderStyle = BorderStyle.None

        _pnlCard7 = New Panel() With {.Name = "pnlCard7"}
        _lblTitKpi7 = New Label() With {.Name = "lblTitKpi7"}
        _lblKpiMp = New Label() With {.Name = "lblKpiMp"}
        _pnlCard8 = New Panel() With {.Name = "pnlCard8"}
        _lblTitKpi8 = New Label() With {.Name = "lblTitKpi8"}
        _lblKpiDetenciones = New Label() With {.Name = "lblKpiDetenciones"}

        _lblSubTotal = New Label()
        _lblSubCumplOt = New Label()
        _lblSubAtrasadas = New Label()
        _lblSubMp = New Label()
        _lblSubDetenciones = New Label()
        _lblSubMaquinas = New Label()
        _lblSubSecciones = New Label()
        _lblSubTecnicos = New Label()

        tblKpis.SuspendLayout()
        tblKpis.Controls.Clear()
        tblKpis.ColumnStyles.Clear()
        tblKpis.RowStyles.Clear()
        tblKpis.ColumnCount = 4
        tblKpis.RowCount = 2
        For c As Integer = 0 To 3
            tblKpis.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        Next
        tblKpis.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tblKpis.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        ConfigurarTarjetaKpi(pnlCard1, lblTitKpi1, lblKpiTotal, _lblSubTotal, "KPI 1: ÓRDENES DE TRABAJO", Utilitarios.ColorDeepNavy, "total")
        ConfigurarTarjetaKpi(pnlCard2, lblTitKpi2, lblKpiCerradas, _lblSubCumplOt, "KPI 2: CUMPLIMIENTO OT", Color.FromArgb(22, 163, 74), "cumplimiento_ot")
        ConfigurarTarjetaKpi(pnlCard3, lblTitKpi3, lblKpiAbiertas, _lblSubAtrasadas, "KPI 3: OT ATRASADAS (>7D)", Color.FromArgb(185, 28, 28), "atrasadas")
        ConfigurarTarjetaKpi(_pnlCard7, _lblTitKpi7, _lblKpiMp, _lblSubMp, "KPI 4: MANT. PREVENTIVA", Utilitarios.ColorPrimario, "preventiva")
        ConfigurarTarjetaKpi(_pnlCard8, _lblTitKpi8, _lblKpiDetenciones, _lblSubDetenciones, "KPI 5: DETENCIONES NETAS", Color.FromArgb(180, 83, 9), "detenciones")
        ConfigurarTarjetaKpi(pnlCard4, lblTitKpi4, lblKpiTopMaquina, _lblSubMaquinas, "KPI 6: REND. MÁQUINAS", Utilitarios.ColorDeepNavy, "maquinas")
        ConfigurarTarjetaKpi(pnlCard5, lblTitKpi5, lblKpiTopComponente, _lblSubSecciones, "KPI 7: POR SECCIÓN", Utilitarios.ColorSecundario, "secciones")
        ConfigurarTarjetaKpi(pnlCard6, lblTitKpi6, lblKpiTopTecnico, _lblSubTecnicos, "KPI 8: CARGA TÉCNICOS", Utilitarios.ColorPrimario, "carga_tecnicos")

        tblKpis.Controls.Add(pnlCard1, 0, 0)
        tblKpis.Controls.Add(pnlCard2, 1, 0)
        tblKpis.Controls.Add(pnlCard3, 2, 0)
        tblKpis.Controls.Add(_pnlCard7, 3, 0)
        tblKpis.Controls.Add(_pnlCard8, 0, 1)
        tblKpis.Controls.Add(pnlCard4, 1, 1)
        tblKpis.Controls.Add(pnlCard5, 2, 1)
        tblKpis.Controls.Add(pnlCard6, 3, 1)
        tblKpis.ResumeLayout()

        ' Pestañas del Dashboard
        tabResumenes.Location = New Point(238, 288)
        tabResumenes.Size = New Size(Me.ClientSize.Width - 250, Me.ClientSize.Height - 298)
        tabResumenes.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        ConfigurarPestanaGraficos()
        ConfigurarPestanaSeccionesCarga()
        ConfigurarPestanaDetencionesPreventiva()
        MejorarPestanaOperacionalConCausas()

        tabResumenes.TabPages.Insert(0, _tabGraficos)
        tabResumenes.TabPages.Insert(1, _tabSeccionesCarga)
        tabResumenes.TabPages.Insert(2, _tabDetencionesMp)
        tabResumenes.SelectedIndex = 0

        ' Configurar grillas adicionales con clic derecho donde aplique
        AddHandler grillaTopMaquinas.CellDoubleClick, AddressOf grillaTopMaquinas_CellDoubleClick
        AddHandler grillaTopComponentes.CellDoubleClick, AddressOf grillaTopComponentes_CellDoubleClick
        AddHandler grillaOtPorMes.CellDoubleClick, AddressOf grillaOtPorMes_CellDoubleClick
        AddHandler _grillaSecciones.CellDoubleClick, AddressOf grillaSecciones_CellDoubleClick
        AddHandler _grillaCargaTecnicos.CellDoubleClick, AddressOf grillaCargaTecnicos_CellDoubleClick
        AddHandler _grillaAtrasadas.CellDoubleClick, AddressOf grillaAtrasadas_CellDoubleClick
        AddHandler _grillaDetenciones.CellDoubleClick, AddressOf grillaDetenciones_CellDoubleClick
        AddHandler _grillaMpResumen.CellDoubleClick, AddressOf grillaMpResumen_CellDoubleClick
        AddHandler _grillaCausasFalla.CellDoubleClick, AddressOf grillaCausasFalla_CellDoubleClick
    End Sub

    Private Sub ConfigurarTarjetaKpi(ByVal card As Panel,
                                      ByVal lblTitulo As Label,
                                      ByVal lblValor As Label,
                                      ByVal lblSub As Label,
                                      ByVal titulo As String,
                                      ByVal colorValor As Color,
                                      ByVal claveDrillDown As String)
        card.SuspendLayout()
        card.Controls.Clear()
        card.Dock = DockStyle.Fill
        card.Margin = New Padding(3)
        card.BackColor = Color.White
        card.BorderStyle = BorderStyle.FixedSingle
        card.Cursor = Cursors.Hand
        card.Tag = claveDrillDown

        lblTitulo.Dock = DockStyle.Top
        lblTitulo.Height = 18
        lblTitulo.BackColor = Utilitarios.ColorFondoPanel
        lblTitulo.ForeColor = Utilitarios.ColorPrimario
        lblTitulo.Font = _fontKpiTit
        lblTitulo.Text = titulo
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter
        lblTitulo.Cursor = Cursors.Hand
        lblTitulo.Tag = claveDrillDown

        lblSub.Dock = DockStyle.Bottom
        lblSub.Height = 17
        lblSub.ForeColor = Utilitarios.ColorTextoAtenuado
        lblSub.Font = _fontKpiSub
        lblSub.Text = "-"
        lblSub.TextAlign = ContentAlignment.MiddleCenter
        lblSub.AutoEllipsis = True
        lblSub.Cursor = Cursors.Hand
        lblSub.Tag = claveDrillDown

        lblValor.Dock = DockStyle.Fill
        lblValor.ForeColor = colorValor
        lblValor.Font = _fontKpiValor
        lblValor.Text = "0"
        lblValor.TextAlign = ContentAlignment.MiddleCenter
        lblValor.AutoEllipsis = True
        lblValor.Cursor = Cursors.Hand
        lblValor.Tag = claveDrillDown

        card.Controls.Add(lblValor)
        card.Controls.Add(lblSub)
        card.Controls.Add(lblTitulo)

        AddHandler card.Click, AddressOf TarjetaKpi_Click
        AddHandler lblTitulo.Click, AddressOf TarjetaKpi_Click
        AddHandler lblValor.Click, AddressOf TarjetaKpi_Click
        AddHandler lblSub.Click, AddressOf TarjetaKpi_Click
        card.ResumeLayout()
    End Sub

    Private Sub ConfigurarPestanaGraficos()
        _tabGraficos = New TabPage("  Gráficos Ejecutivos  ") With {
            .BackColor = Utilitarios.ColorFondoForm,
            .Padding = New Padding(6)
        }
        _tblGraficos = New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 2
        }
        For c As Integer = 0 To 2
            _tblGraficos.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33F))
        Next
        _tblGraficos.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        _tblGraficos.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        _grafEstados = CrearGraficoPanel("1. OT por Estado", PanelGraficosGdi.TipoGrafico.DonutSimple, "total")
        _grafEvolucionMensual = CrearGraficoPanel("2. Evolución Mensual de OTs", PanelGraficosGdi.TipoGrafico.ColumnasEvolucion, "mensual")
        _grafDetenciones = CrearGraficoPanel("3. Detenciones por Máquina (Hrs Netas)", PanelGraficosGdi.TipoGrafico.BarrasHorizontales, "detenciones")
        _grafPreventivo = CrearGraficoPanel("4. Cumplimiento Preventivo", PanelGraficosGdi.TipoGrafico.DonutSimple, "preventiva")
        _grafSecciones = CrearGraficoPanel("5. OT por Sección", PanelGraficosGdi.TipoGrafico.BarrasHorizontales, "secciones")
        _grafCausas = CrearGraficoPanel("6. Principales Causas de Falla", PanelGraficosGdi.TipoGrafico.BarrasHorizontales, "causas")

        _tblGraficos.Controls.Add(_grafEstados, 0, 0)
        _tblGraficos.Controls.Add(_grafEvolucionMensual, 1, 0)
        _tblGraficos.Controls.Add(_grafDetenciones, 2, 0)
        _tblGraficos.Controls.Add(_grafPreventivo, 0, 1)
        _tblGraficos.Controls.Add(_grafSecciones, 1, 1)
        _tblGraficos.Controls.Add(_grafCausas, 2, 1)

        _tabGraficos.Controls.Add(_tblGraficos)
    End Sub

    Private Function CrearGraficoPanel(ByVal titulo As String, ByVal tipo As PanelGraficosGdi.TipoGrafico, ByVal tagDrill As String) As PanelGraficosGdi
        Dim g As New PanelGraficosGdi() With {
            .Dock = DockStyle.Fill,
            .Margin = New Padding(4),
            .Titulo = titulo,
            .Tipo = tipo,
            .Cursor = Cursors.Hand,
            .Tag = tagDrill
        }
        AddHandler g.Click, AddressOf Grafico_Click
        Return g
    End Function

    Private Sub ConfigurarPestanaSeccionesCarga()
        _tabSeccionesCarga = New TabPage("  Secciones, Carga y Atrasadas  ") With {
            .BackColor = Utilitarios.ColorFondoForm,
            .Padding = New Padding(6)
        }
        Dim tbl As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1
        }
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.0F))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.0F))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 36.0F))
        tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        _grillaSecciones = CrearGrillaEnGrupo(tbl, 0, 0, "Distribución por Sección")
        _grillaCargaTecnicos = CrearGrillaEnGrupo(tbl, 1, 0, "Carga de Trabajo (Técnicos y Horas)")
        _grillaAtrasadas = CrearGrillaEnGrupo(tbl, 2, 0, "OT Atrasadas (>7 días sin cierre)")

        OT.ConfigurarMenuContextualOt(_grillaAtrasadas, Me, True)
        _tabSeccionesCarga.Controls.Add(tbl)
    End Sub

    Private Sub ConfigurarPestanaDetencionesPreventiva()
        _tabDetencionesMp = New TabPage("  Detenciones y Preventiva  ") With {
            .BackColor = Utilitarios.ColorFondoForm,
            .Padding = New Padding(6)
        }
        Dim tbl As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 1
        }
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35.0F))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
        tbl.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.0F))
        tbl.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        _grillaDetenciones = CrearGrillaEnGrupo(tbl, 0, 0, "Detenciones por Máquina (Horas Netas)")
        _grillaMpResumen = CrearGrillaEnGrupo(tbl, 1, 0, "Resumen Cumplimiento Preventivo")
        _grillaMpDetalle = CrearGrillaEnGrupo(tbl, 2, 0, "Ciclos Preventivos del Período")

        _tabDetencionesMp.Controls.Add(tbl)
    End Sub

    Private Sub MejorarPestanaOperacionalConCausas()
        tblOperacional.SuspendLayout()
        tblOperacional.Controls.Clear()
        tblOperacional.ColumnStyles.Clear()
        tblOperacional.RowStyles.Clear()
        tblOperacional.ColumnCount = 2
        tblOperacional.RowCount = 2
        tblOperacional.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblOperacional.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        tblOperacional.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
        tblOperacional.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

        _grpCausasFalla = New GroupBox() With {
            .Dock = DockStyle.Fill,
            .Font = grpTipoFalla.Font,
            .ForeColor = grpTipoFalla.ForeColor,
            .Text = "Principales Causas / Modos de Falla"
        }
        _grillaCausasFalla = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .BackgroundColor = Utilitarios.ColorFondoPanel,
            .EnableHeadersVisualStyles = False
        }
        _grpCausasFalla.Controls.Add(_grillaCausasFalla)

        tblOperacional.Controls.Add(grpTipoFalla, 0, 0)
        tblOperacional.Controls.Add(_grpCausasFalla, 1, 0)
        tblOperacional.Controls.Add(grpTurno, 0, 1)
        tblOperacional.Controls.Add(grpTotales, 1, 1)
        tblOperacional.ResumeLayout()
    End Sub

    Private Shared Function CrearGrillaEnGrupo(ByVal tbl As TableLayoutPanel, ByVal col As Integer, ByVal row As Integer, ByVal titulo As String) As DataGridView
        Dim grp As New GroupBox() With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Utilitarios.ColorPrimario,
            .Text = titulo
        }
        Dim dgv As New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .BackgroundColor = Utilitarios.ColorFondoPanel,
            .EnableHeadersVisualStyles = False
        }
        grp.Controls.Add(dgv)
        tbl.Controls.Add(grp, col, row)
        Return dgv
    End Function

    Public Function ObtenerNodosObjetivo() As List(Of TreeNode)
        Dim lista As New List(Of TreeNode)()
        If arbol7 Is Nothing Then Return lista
        RecolectarNodosRaizCheckeados(arbol7.Nodes, lista)
        If lista.Count = 0 AndAlso arbol7.SelectedNode IsNot Nothing Then
            lista.Add(arbol7.SelectedNode)
        End If
        Return lista
    End Function

    Private Sub RecolectarNodosRaizCheckeados(ByVal nodos As TreeNodeCollection, ByVal lista As List(Of TreeNode))
        For Each tn As TreeNode In nodos
            If tn.Name = Nodo.NODO_CARGA_PENDIENTE_KEY Then Continue For
            If tn.Checked Then
                lista.Add(tn)
            Else
                RecolectarNodosRaizCheckeados(tn.Nodes, lista)
            End If
        Next
    End Sub

    Private Sub arbol7_AfterCheck(ByVal sender As Object, ByVal e As TreeViewEventArgs) Handles arbol7.AfterCheck
        If _cargandoArbol Then Return
        If e.Action = TreeViewAction.Unknown Then Exit Sub
        RemoveHandler arbol7.AfterCheck, AddressOf arbol7_AfterCheck
        Try
            If e.Node IsNot Nothing Then
                MarcarHijos(e.Node, e.Node.Checked)
            End If
        Finally
            AddHandler arbol7.AfterCheck, AddressOf arbol7_AfterCheck
        End Try
    End Sub

    Private Sub MarcarHijos(ByVal nodoPadre As TreeNode, ByVal estado As Boolean)
        For Each hijo As TreeNode In nodoPadre.Nodes
            hijo.Checked = estado
            MarcarHijos(hijo, estado)
        Next
    End Sub

    Private Sub FrmResumenes_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoResumenOt OrElse Usuario.PermisoInformes, "Dashboard Estadístico de OT", Me) Then
            Me.Close()
            Exit Sub
        End If

        Me.SuspendLayout()
        Try
            _toolTipResumen = New ToolTip()
            _toolTipResumen.SetToolTip(btnBuscarRes, "Aplicar filtros y actualizar indicadores y gráficos (F5)")
            _toolTipResumen.SetToolTip(_btnLimpiarFiltros, "Restablecer filtros globales y volver al período por defecto")
            _toolTipResumen.SetToolTip(btn_exp_excel_res, "Exportar informe ejecutivo unificado a Excel (.xlsx)")
            _toolTipResumen.SetToolTip(btn_exp_pdf_res, "Exportar informe ejecutivo estandarizado a PDF (A4)")
            _toolTipResumen.SetToolTip(btnSalirRes, "Cerrar Dashboard Estadístico")
            _toolTipResumen.SetToolTip(pnlCard1, "Clic para ver todas las OT consolidadas del período")
            _toolTipResumen.SetToolTip(pnlCard2, "Clic para ver las OT terminadas y detalle de cumplimiento")
            _toolTipResumen.SetToolTip(pnlCard3, "Clic para ver las OT atrasadas (+7 días sin cierre)")
            _toolTipResumen.SetToolTip(_pnlCard7, "Clic para ver todos los ciclos de mantención preventiva")
            _toolTipResumen.SetToolTip(_pnlCard8, "Clic para ver detenciones netas por máquina")
            _toolTipResumen.SetToolTip(pnlCard4, "Clic para ver rendimiento completo de máquinas")
            _toolTipResumen.SetToolTip(pnlCard5, "Clic para ver distribución por sección")
            _toolTipResumen.SetToolTip(pnlCard6, "Clic para ver carga detallada por técnico")

            fecha_ini_resumen.Value = DateTime.Today.AddDays(-30)
            fecha_fin_resumen.Value = DateTime.Today

            CargarArbolJerarquia()
            CargarCombosGlobales()

            For Each gr As DataGridView In New DataGridView() {
                grillaTopMaquinas, grillaTopComponentes, grillaOtCerradaPorTec, grillaOtRecibidaPor,
                grillaOtPorTipoFalla, _grillaCausasFalla, grillaOtPorTurno, grillaTotalesPeriodo,
                grillaOtPorDia, grillaOtPorMes, _grillaSecciones, _grillaCargaTecnicos,
                _grillaAtrasadas, _grillaDetenciones, _grillaMpResumen, _grillaMpDetalle
            }
                FormatoGrillas.AplicarEstiloModerno(gr)
            Next

            Utilitarios.AplicarTemaModerno(Me)
        Finally
            Me.ResumeLayout()
        End Try

        ' Ejecutar primera carga real con los últimos 30 días
        EjecutarConsultaDashboard()
    End Sub

    Private Sub CargarArbolJerarquia()
        _cargandoArbol = True
        Try
            arbol7.BeginUpdate()
            arbol7.Nodes.Clear()
            Dim nodoRaiz As New TreeNode("Cambiaso Hnos. S.A.C.") With {.Tag = 1, .Name = "1"}
            arbol7.Nodes.Add(nodoRaiz)
            Dim fn As New Nodo()
            fn.CRG_NODO_HIJO_TODOS(nodoRaiz)
            AddHandler arbol7.BeforeExpand, AddressOf Nodo.AlExpandirNodoDiferido
            nodoRaiz.Expand()
            If arbol7.Nodes.Count > 0 Then
                arbol7.SelectedNode = arbol7.Nodes(0)
            End If
        Catch ex As Exception
            RegistroErrores.RegistrarError(ex, "Cargar árbol jerárquico en Dashboard")
        Finally
            arbol7.EndUpdate()
            _cargandoArbol = False
        End Try
    End Sub

    Private Sub CargarCombosGlobales()
        _cargandoCombos = True
        Try
            _cmbPlanta.DataSource = EstadisticasService.ListarPlantasActivas()
            _cmbPlanta.DisplayMember = "desc_nodo"
            _cmbPlanta.ValueMember = "idnodo"
            _cmbPlanta.SelectedValue = 0

            _cmbSeccion.DataSource = EstadisticasService.ListarSeccionesPorPlanta(0)
            _cmbSeccion.DisplayMember = "desc_nodo"
            _cmbSeccion.ValueMember = "idnodo"
            _cmbSeccion.SelectedValue = 0

            _cmbMaquina.DataSource = EstadisticasService.ListarMaquinasPorSeccion(0, 0)
            _cmbMaquina.DisplayMember = "desc_nodo"
            _cmbMaquina.ValueMember = "idnodo"
            _cmbMaquina.SelectedValue = 0

            _cmbTecnico.DataSource = EstadisticasService.ListarTecnicosFiltro()
            _cmbTecnico.DisplayMember = "nombre"
            _cmbTecnico.ValueMember = "clave"
            _cmbTecnico.SelectedValue = String.Empty

            _cmbEstado.Items.Clear()
            _cmbEstado.Items.AddRange(New Object() {"Todos", "Pendientes", "En Ejecución", "Terminadas", "Atrasadas", "Anuladas"})
            _cmbEstado.SelectedIndex = 0

            _cmbTipoMant.Items.Clear()
            _cmbTipoMant.Items.AddRange(New Object() {"Todos", "CO - Correctiva", "PR - Preventiva", "OP - Operacional", "OTR - Otros Trabajos"})
            _cmbTipoMant.SelectedIndex = 0
        Catch ex As Exception
            RegistroErrores.RegistrarError(ex, "Cargar combos globales Dashboard")
        Finally
            _cargandoCombos = False
        End Try
    End Sub

    Private Sub cmbPlanta_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)
        If _cargandoCombos Then Exit Sub
        _cargandoCombos = True
        Try
            Dim idPl As Integer = Utilitarios.SafeInt(_cmbPlanta.SelectedValue, 0)
            _cmbSeccion.DataSource = EstadisticasService.ListarSeccionesPorPlanta(idPl)
            _cmbSeccion.DisplayMember = "desc_nodo"
            _cmbSeccion.ValueMember = "idnodo"
            _cmbSeccion.SelectedValue = 0

            _cmbMaquina.DataSource = EstadisticasService.ListarMaquinasPorSeccion(idPl, 0)
            _cmbMaquina.DisplayMember = "desc_nodo"
            _cmbMaquina.ValueMember = "idnodo"
            _cmbMaquina.SelectedValue = 0
        Finally
            _cargandoCombos = False
        End Try
        EjecutarConsultaDashboard()
    End Sub

    Private Sub cmbSeccion_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)
        If _cargandoCombos Then Exit Sub
        _cargandoCombos = True
        Try
            Dim idPl As Integer = Utilitarios.SafeInt(_cmbPlanta.SelectedValue, 0)
            Dim idSec As Integer = Utilitarios.SafeInt(_cmbSeccion.SelectedValue, 0)
            _cmbMaquina.DataSource = EstadisticasService.ListarMaquinasPorSeccion(idPl, idSec)
            _cmbMaquina.DisplayMember = "desc_nodo"
            _cmbMaquina.ValueMember = "idnodo"
            _cmbMaquina.SelectedValue = 0
        Finally
            _cargandoCombos = False
        End Try
        EjecutarConsultaDashboard()
    End Sub

    Private Sub filtroControl_AutoRefresh(ByVal sender As Object, ByVal e As EventArgs)
        If _cargandoCombos Then Exit Sub
        EjecutarConsultaDashboard()
    End Sub

    Private Function ConstruirFiltroDesdeUi() As EstadisticasService.DashboardFiltro
        Dim f As New EstadisticasService.DashboardFiltro With {
            .FechaDesde = fecha_ini_resumen.Value.Date,
            .FechaHasta = fecha_fin_resumen.Value.Date,
            .PlantaIdNodo = Utilitarios.SafeInt(_cmbPlanta.SelectedValue, 0),
            .SeccionIdNodo = Utilitarios.SafeInt(_cmbSeccion.SelectedValue, 0),
            .MaquinaIdNodo = Utilitarios.SafeInt(_cmbMaquina.SelectedValue, 0),
            .TecnicoClave = Convert.ToString(_cmbTecnico.SelectedValue),
            .EstadoFiltro = Convert.ToString(_cmbEstado.SelectedItem),
            .TipoMantenimiento = Convert.ToString(_cmbTipoMant.SelectedItem),
            .CompararPeriodo = _chkComparar.Checked
        }

        ' Si los combos están en "Todas", respetar nodos checkeados en el árbol
        If f.PlantaIdNodo = 0 AndAlso f.SeccionIdNodo = 0 AndAlso f.MaquinaIdNodo = 0 Then
            Dim nodos As List(Of TreeNode) = ObtenerNodosObjetivo()
            For Each tn In nodos
                Dim nid As Integer = Utilitarios.SafeInt(If(String.IsNullOrWhiteSpace(tn.Name), tn.Tag, tn.Name), 0)
                If nid > 0 Then f.NodosArbolIds.Add(nid)
            Next
        End If

        Return f
    End Function

    Private Sub EjecutarConsultaDashboard()
        If fecha_fin_resumen.Value.Date < fecha_ini_resumen.Value.Date Then
            MsgBox("La fecha 'Hasta' no puede ser anterior a la fecha 'Desde'.", MsgBoxStyle.Exclamation, "Validación de Fechas")
            Exit Sub
        End If

        Try
            Me.Cursor = Cursors.WaitCursor
            Dim sw = System.Diagnostics.Stopwatch.StartNew()
            Dim svc As New EstadisticasService()
            _ultimoFiltro = ConstruirFiltroDesdeUi()
            _ultimoResultado = svc.ConsultarDashboard(_ultimoFiltro)
            sw.Stop()

            MostrarResultadoEnDashboard(_ultimoResultado, sw.ElapsedMilliseconds)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Consultar Dashboard Estadístico")
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub MostrarResultadoEnDashboard(ByVal res As EstadisticasService.DashboardResultado, ByVal elapsedMs As Long)
        If res Is Nothing Then Exit Sub
        Dim k = res.Kpis
        Dim ka = res.KpisAnterior

        Dim periodoFull As String = res.PeriodoConsultadoTexto
        If Not String.IsNullOrWhiteSpace(res.PeriodoComparadoTexto) Then
            periodoFull &= "   |   " & res.PeriodoComparadoTexto
        End If
        periodoFull &= String.Format("   [{0} ms]", elapsedMs)
        _lblPeriodoConsultado.Text = periodoFull

        ' Tarjetas KPI 1..8 con variación comparativa
        lblKpiTotal.Text = k.TotalOts.ToString("N0")
        _lblSubTotal.Text = String.Format("Pend: {0} | Ejec: {1} | Term: {2} | Anul: {3}{4}",
                                          k.Pendientes, k.EnEjecucion, k.Terminadas, k.Anuladas,
                                          FormatearDeltaInt(k.TotalOts, If(ka IsNot Nothing, CType(ka.TotalOts, Integer?), Nothing)))

        lblKpiCerradas.Text = k.PorcentajeCumplimientoOt.ToString("0.0", CultureInfo.InvariantCulture) & " %"
        Dim baseOt As Integer = Math.Max(0, k.TotalOts - k.Anuladas)
        _lblSubCumplOt.Text = String.Format("Terminadas: {0:N0} / {1:N0}{2}",
                                            k.Terminadas, baseOt,
                                            FormatearDeltaPct(k.PorcentajeCumplimientoOt, If(ka IsNot Nothing, CType(ka.PorcentajeCumplimientoOt, Double?), Nothing)))

        lblKpiAbiertas.Text = String.Format("{0:N0} ({1:0.0}%)", k.OtsAtrasadas, k.PorcentajeAtrasadas)
        _lblSubAtrasadas.Text = String.Format("Prom: {0:0.0}d | Máx: {1}d{2}",
                                              k.AntiguedadPromedioDias, k.AntiguedadMaximaDias,
                                              FormatearDeltaInt(k.OtsAtrasadas, If(ka IsNot Nothing, CType(ka.OtsAtrasadas, Integer?), Nothing)))

        _lblKpiMp.Text = k.PorcentajeCumplimientoMp.ToString("0.0", CultureInfo.InvariantCulture) & " %"
        _lblSubMp.Text = String.Format("Cumpl: {0} | Pend: {1} | Venc: {2}{3}",
                                       k.MpCumplidas, k.MpPendientes, k.MpVencidas,
                                       FormatearDeltaPct(k.PorcentajeCumplimientoMp, If(ka IsNot Nothing, CType(ka.PorcentajeCumplimientoMp, Double?), Nothing)))

        _lblKpiDetenciones.Text = k.HorasDetencionNetas.ToString("N1") & " hrs"
        _lblSubDetenciones.Text = String.Format("Eventos: {0} | Prom: {1:0.0}h | Crít: {2}",
                                                k.EventosDetencion, k.PromedioDuracionDetencion, k.MaquinasCriticasDetencion)

        lblKpiTopMaquina.Text = If(k.TopMaquinaOts > 0, String.Format("{0} ({1})", Acortar(k.TopMaquinaNombre, 18), k.TopMaquinaOts), "Sin OT")
        _lblSubMaquinas.Text = String.Format("Intervenidas: {0} | Con falla: {1}", k.MaquinasIntervenidas, k.OtCorrectivasConFalla)

        lblKpiTopComponente.Text = String.Format("{0} Secciones", k.SeccionesConActividad)
        _lblSubSecciones.Text = String.Format("Top comp: {0} ({1})", Acortar(k.TopComponenteNombre, 22), k.TopComponenteOts)

        lblKpiTopTecnico.Text = If(k.TecnicosParticipantes > 0, String.Format("{0} Técnicos", k.TecnicosParticipantes), "0 Técnicos")
        _lblSubTecnicos.Text = String.Format("Top: {0} ({1}) | {2:N0} hrs", Acortar(k.TopTecnicoNombre, 14), k.TopTecnicoCantidad, k.HorasTrabajoRegistradas)

        ' Cargar grillas existentes y nuevas
        VincularGrilla(grillaTopMaquinas, res.DtTopMaquinas)
        VincularGrilla(grillaTopComponentes, res.DtTopComponentes)
        VincularGrilla(grillaOtCerradaPorTec, res.DtCerradasPorTec)
        VincularGrilla(grillaOtRecibidaPor, res.DtRecibidasPor)
        VincularGrilla(grillaOtPorTipoFalla, res.DtTipoFalla)
        VincularGrilla(_grillaCausasFalla, res.DtCausasFalla)
        VincularGrilla(grillaOtPorTurno, res.DtTurnos)
        VincularGrilla(grillaTotalesPeriodo, res.DtEstados)
        VincularGrilla(grillaOtPorDia, res.DtPorDia)
        VincularGrilla(grillaOtPorMes, res.DtPorMes)

        VincularGrilla(_grillaSecciones, res.DtSecciones)
        VincularGrilla(_grillaCargaTecnicos, res.DtCargaTecnicos)
        VincularGrilla(_grillaAtrasadas, res.DtAtrasadasDetalle)
        VincularGrilla(_grillaDetenciones, res.DtDetencionesMaquina)
        VincularGrilla(_grillaMpResumen, res.DtPreventivaResumen)
        VincularGrilla(_grillaMpDetalle, res.DtPreventivaDetalle)

        ' Cargar 6 gráficos vectoriales limpios
        _grafEstados.CargarDesdeTabla(res.DtEstados, 0, 1, "1. OT por Estado", PanelGraficosGdi.TipoGrafico.DonutSimple, 5, "", True)
        _grafEvolucionMensual.CargarDesdeTabla(res.DtPorMes, 0, 1, "2. Evolución Mensual de OTs", PanelGraficosGdi.TipoGrafico.ColumnasEvolucion, 12, "", True)
        _grafDetenciones.CargarDesdeTabla(res.DtDetencionesMaquina, 0, 2, "3. Detenciones por Máquina (Hrs Netas)", PanelGraficosGdi.TipoGrafico.BarrasHorizontales, 8, " h", False)
        _grafPreventivo.CargarDesdeTabla(res.DtPreventivaResumen, 0, 1, "4. Cumplimiento Preventivo", PanelGraficosGdi.TipoGrafico.DonutSimple, 4, "", True)
        _grafSecciones.CargarDesdeTabla(res.DtSecciones, 0, 1, "5. OT por Sección", PanelGraficosGdi.TipoGrafico.BarrasHorizontales, 8, "", False)
        _grafCausas.CargarDesdeTabla(res.DtCausasFalla, 0, 1, "6. Principales Causas de Falla", PanelGraficosGdi.TipoGrafico.BarrasHorizontales, 8, "", False)
    End Sub

    Private Shared Sub VincularGrilla(ByVal grilla As DataGridView, ByVal dt As DataTable)
        If grilla Is Nothing Then Exit Sub
        grilla.DataSource = Nothing
        grilla.DataSource = dt
        FormatoGrillas.AplicarEstiloModerno(grilla)
        Utilitarios.AplicarFormatoFechasEnGrilla(grilla)
        If grilla.Columns.Count > 0 Then
            grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        End If
    End Sub

    Private Shared Function FormatearDeltaInt(ByVal actual As Integer, ByVal anterior As Integer?) As String
        If Not anterior.HasValue Then Return String.Empty
        Dim diff As Integer = actual - anterior.Value
        Dim signo As String = If(diff > 0, "+", String.Empty)
        Return String.Format(" | vs ant: {0}{1}", signo, diff)
    End Function

    Private Shared Function FormatearDeltaPct(ByVal actual As Double, ByVal anterior As Double?) As String
        If Not anterior.HasValue Then Return String.Empty
        Dim diff As Double = Math.Round(actual - anterior.Value, 1)
        Dim signo As String = If(diff > 0, "+", String.Empty)
        Return String.Format(" | {0}{1:0.0}pp", signo, diff)
    End Function

    Private Shared Function Acortar(ByVal s As String, ByVal maxLen As Integer) As String
        If String.IsNullOrEmpty(s) OrElse s.Length <= maxLen Then Return If(s, "-")
        Return s.Substring(0, maxLen - 1) & "…"
    End Function

    Private Sub btnBuscarRes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBuscarRes.Click
        EjecutarConsultaDashboard()
    End Sub

    Private Sub btnLimpiarFiltros_Click(ByVal sender As Object, ByVal e As EventArgs)
        _cargandoCombos = True
        _cargandoArbol = True
        Try
            fecha_ini_resumen.Value = DateTime.Today.AddDays(-30)
            fecha_fin_resumen.Value = DateTime.Today
            _cmbPlanta.SelectedValue = 0
            _cmbSeccion.DataSource = EstadisticasService.ListarSeccionesPorPlanta(0)
            _cmbSeccion.DisplayMember = "desc_nodo"
            _cmbSeccion.ValueMember = "idnodo"
            _cmbSeccion.SelectedValue = 0

            _cmbMaquina.DataSource = EstadisticasService.ListarMaquinasPorSeccion(0, 0)
            _cmbMaquina.DisplayMember = "desc_nodo"
            _cmbMaquina.ValueMember = "idnodo"
            _cmbMaquina.SelectedValue = 0

            _cmbTecnico.SelectedValue = String.Empty
            _cmbEstado.SelectedIndex = 0
            _cmbTipoMant.SelectedIndex = 0
            _chkComparar.Checked = False

            For Each tn As TreeNode In arbol7.Nodes
                tn.Checked = False
                MarcarHijos(tn, False)
            Next
            If arbol7.Nodes.Count > 0 Then
                arbol7.SelectedNode = arbol7.Nodes(0)
            End If
        Finally
            _cargandoArbol = False
            _cargandoCombos = False
        End Try
        EjecutarConsultaDashboard()
    End Sub

    Private Sub TarjetaKpi_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim ctrl As Control = TryCast(sender, Control)
        Dim clave As String = If(ctrl IsNot Nothing, Convert.ToString(ctrl.Tag), String.Empty)
        AbrirDrillDownPorClave(clave)
    End Sub

    Private Sub Grafico_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim g As PanelGraficosGdi = TryCast(sender, PanelGraficosGdi)
        Dim clave As String = If(g IsNot Nothing, Convert.ToString(g.Tag), String.Empty)
        AbrirDrillDownPorClave(clave)
    End Sub

    Private Sub AbrirDrillDownPorClave(ByVal clave As String, Optional ByVal criterioTexto As String = "")
        If _ultimoResultado Is Nothing Then
            MsgBox("Ejecute una consulta primero para explorar el detalle.", MsgBoxStyle.Information, "Dashboard Estadístico")
            Exit Sub
        End If

        Dim titulo As String = "Detalle Dashboard"
        Dim dtOrigen As DataTable = Nothing

        Select Case clave
            Case "total"
                titulo = "Órdenes de Trabajo Consolidadas"
                dtOrigen = _ultimoResultado.DtOtsDeduplicadas
            Case "cumplimiento_ot"
                titulo = "Órdenes de Trabajo Terminadas (Cumplimiento)"
                dtOrigen = FiltrarTablaOts("Estado = 'Terminada'")
            Case "atrasadas"
                titulo = "OT Atrasadas (>7 días sin cierre)"
                dtOrigen = _ultimoResultado.DtAtrasadasDetalle
            Case "preventiva"
                titulo = "Ciclos de Mantención Preventiva"
                dtOrigen = _ultimoResultado.DtPreventivaDetalle
            Case "detenciones"
                titulo = "Detenciones Netas por Máquina"
                dtOrigen = _ultimoResultado.DtDetencionesMaquina
            Case "maquinas"
                titulo = "Rendimiento por Máquina"
                dtOrigen = _ultimoResultado.DtTopMaquinas
            Case "secciones"
                titulo = "Distribución por Sección"
                dtOrigen = _ultimoResultado.DtSecciones
            Case "carga_tecnicos"
                titulo = "Carga de Trabajo por Técnico"
                dtOrigen = _ultimoResultado.DtCargaTecnicos
            Case "causas"
                titulo = "Causas y Modos de Falla"
                dtOrigen = _ultimoResultado.DtCausasFalla
            Case "mensual"
                titulo = "Evolución Mensual de Órdenes"
                dtOrigen = _ultimoResultado.DtPorMes
            Case "componentes"
                titulo = "Componentes / Partes Intervenidas"
                dtOrigen = _ultimoResultado.DtTopComponentes
            Case Else
                dtOrigen = _ultimoResultado.DtOtsDeduplicadas
        End Select

        If dtOrigen Is Nothing OrElse dtOrigen.Rows.Count = 0 Then
            MsgBox("No hay registros detallados disponibles para este indicador en el período seleccionado.", MsgBoxStyle.Information, titulo)
            Exit Sub
        End If

        Dim inf As New Informes()
        Dim kpisHeader = inf.ConstruirListaKpisResumen(_ultimoResultado)
        Using frm As New FrmDrillDownDashboard(titulo, _ultimoResultado.PeriodoConsultadoTexto, dtOrigen, kpisHeader)
            frm.ShowDialog(Me)
        End Using
    End Sub

    Private Function FiltrarTablaOts(ByVal expresion As String) As DataTable
        If _ultimoResultado Is Nothing OrElse _ultimoResultado.DtOtsDeduplicadas Is Nothing Then Return Nothing
        Dim dt As DataTable = _ultimoResultado.DtOtsDeduplicadas.Clone()
        For Each r As DataRow In _ultimoResultado.DtOtsDeduplicadas.Select(expresion)
            dt.ImportRow(r)
        Next
        Return dt
    End Function

    Private Sub FrmResumenes_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F5 Then
            EjecutarConsultaDashboard()
            e.Handled = True
        ElseIf e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub FrmResumenes_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _toolTipResumen IsNot Nothing Then
            _toolTipResumen.Dispose()
            _toolTipResumen = Nothing
        End If
        InvalidarCacheJerarquia()
    End Sub

    Private Sub btnSalirRes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSalirRes.Click
        Me.Close()
    End Sub

    Private Sub arbol7_AfterSelect(ByVal sender As System.Object, ByVal e As System.Windows.Forms.TreeViewEventArgs) Handles arbol7.AfterSelect
        If e.Node IsNot Nothing Then
            e.Node.SelectedImageIndex = e.Node.ImageIndex
        End If
    End Sub

    Private Sub txtBuscarNodo_KeyUp(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles txtBuscarNodo.KeyUp
        Dim fn As New Nodo()
        fn.BuscarYSeleccionarNodoArbol(arbol7, txtBuscarNodo, e, _idNodoSelect, _nodoAnterior, 2)
    End Sub

    Private Sub txtBuscarNodo_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBuscarNodo.TextChanged
        Dim fn As New Nodo()
        fn.BuscarYSeleccionarNodoArbol(arbol7, txtBuscarNodo, Nothing, _idNodoSelect, _nodoAnterior, 2)
    End Sub

    Private Sub arbol7_BeforeSelect(ByVal sender As Object, ByVal e As System.Windows.Forms.TreeViewCancelEventArgs) Handles arbol7.BeforeSelect
        If e.Node Is Nothing Then Exit Sub
    End Sub

    Private Sub btn_exp_excel_res_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_exp_excel_res.Click
        Try
            Dim informe As New Informes
            informe.expInfEstadistica(fecha_ini_resumen.Value, fecha_fin_resumen.Value)
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Exportar Excel desde Dashboard Estadístico")
        End Try
    End Sub

    Private Sub btn_exp_pdf_res_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_exp_pdf_res.Click
        Try
            If _ultimoResultado Is Nothing Then
                MsgBox("Debe ejecutar una búsqueda estadística antes de exportar a PDF.", MsgBoxStyle.Exclamation, "Validación")
                Exit Sub
            End If

            Dim rutaPdf As String = Utilitarios.SolicitarRutaGuardadoPdf("Estadisticas")
            If String.IsNullOrEmpty(rutaPdf) Then Exit Sub

            Me.Cursor = Cursors.WaitCursor
            Dim informe As New Informes()
            If informe.ExportarDashboardAPdf(_ultimoResultado, rutaPdf, False) Then
                Me.Cursor = Cursors.Default
                If MsgBox("Informe ejecutivo PDF generado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento ahora?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Exportación PDF Exitosa") = MsgBoxResult.Yes Then
                    Utilitarios.AbrirDocumento(rutaPdf)
                End If
            Else
                Me.Cursor = Cursors.Default
                MsgBox("No fue posible generar el documento PDF.", MsgBoxStyle.Exclamation, "Exportar PDF")
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Default
            RegistroErrores.MostrarYRegistrar(ex, "Exportar PDF desde Dashboard Estadístico")
        End Try
    End Sub

    Private Sub opc_totales_estado_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles opc_totales_estado.CheckedChanged, opc_por_mes.CheckedChanged
        If opc_totales_estado.Checked Then
            grillaTotalesPeriodo.Visible = True
        Else
            grillaOtPorMes.Visible = True
        End If
    End Sub

    Private Sub AbrirOtsPorFiltroColumna(ByVal grilla As DataGridView, ByVal e As DataGridViewCellEventArgs, ByVal colTabla As String, ByVal tituloPrefix As String, Optional ByVal extraCond As String = "")
        If e.RowIndex < 0 OrElse grilla Is Nothing OrElse grilla.Rows(e.RowIndex).IsNewRow Then Exit Sub
        If _ultimoResultado Is Nothing OrElse _ultimoResultado.DtOtsDeduplicadas Is Nothing Then Exit Sub
        Try
            Dim valor As String = Convert.ToString(grilla.Rows(e.RowIndex).Cells(If(grilla.Columns.Count > 1 AndAlso grilla.Columns(0).HeaderText = "Ranking", 1, 0)).Value).Trim()
            If String.IsNullOrEmpty(valor) Then Exit Sub
            Dim esc As String = valor.Replace("'", "''")
            Dim filtro As String = String.Format("[{0}] = '{1}'", colTabla, esc)
            If Not String.IsNullOrWhiteSpace(extraCond) Then
                filtro = filtro & " AND " & extraCond
            End If
            Dim dtFilt As DataTable = FiltrarTablaOts(filtro)
            If dtFilt Is Nothing OrElse dtFilt.Rows.Count = 0 Then
                dtFilt = _ultimoResultado.DtOtsDeduplicadas
            End If
            Dim inf As New Informes()
            Using frm As New FrmDrillDownDashboard(tituloPrefix & ": " & valor, _ultimoResultado.PeriodoConsultadoTexto, dtFilt, inf.ConstruirListaKpisResumen(_ultimoResultado))
                frm.ShowDialog(Me)
            End Using
        Catch ex As Exception
            RegistroErrores.RegistrarError(ex, "Abrir detalle desde grilla Dashboard")
        End Try
    End Sub

    Private Sub grillaTopMaquinas_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        AbrirOtsPorFiltroColumna(grillaTopMaquinas, e, "Máquina", "OTs en Máquina")
    End Sub

    Private Sub grillaTopComponentes_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        AbrirDrillDownPorClave("componentes")
    End Sub

    Private Sub grillaSecciones_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        AbrirOtsPorFiltroColumna(_grillaSecciones, e, "Sección", "OTs en Sección")
    End Sub

    Private Sub grillaCargaTecnicos_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        AbrirDrillDownPorClave("carga_tecnicos")
    End Sub

    Private Sub grillaAtrasadas_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Exit Sub
        Dim numOt As Integer = Utilitarios.SafeInt(_grillaAtrasadas.Rows(e.RowIndex).Cells("N° OT").Value, 0)
        If numOt > 0 Then
            OT.AbrirOtParaEdicion(Me, numOt.ToString())
        Else
            AbrirDrillDownPorClave("atrasadas")
        End If
    End Sub

    Private Sub grillaDetenciones_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        AbrirOtsPorFiltroColumna(_grillaDetenciones, e, "Máquina", "OTs con Detención en")
    End Sub

    Private Sub grillaMpResumen_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        AbrirDrillDownPorClave("preventiva")
    End Sub

    Private Sub grillaCausasFalla_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        AbrirDrillDownPorClave("causas")
    End Sub

    Private Sub grillaOtPorMes_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        AbrirDrillDownPorClave("mensual")
    End Sub

    Private Sub grillaOtRecibidaPor_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaOtRecibidaPor.CellDoubleClick
        AbrirOtsPorFiltroColumna(grillaOtRecibidaPor, e, "Recibido Por", "OTs Recibidas Por")
    End Sub

    Private Sub grillaOtCerradaPorTec_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaOtCerradaPorTec.CellDoubleClick
        AbrirOtsPorFiltroColumna(grillaOtCerradaPorTec, e, "Cerrada Por", "OTs Cerradas Por")
    End Sub

    Private Sub grillaOtPorTipoFalla_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaOtPorTipoFalla.CellDoubleClick
        AbrirOtsPorFiltroColumna(grillaOtPorTipoFalla, e, "Tipo Trabajo", "OTs por Tipo de Trabajo")
    End Sub

    Private Sub grillaOtPorTurno_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaOtPorTurno.CellDoubleClick
        AbrirDrillDownPorClave("total")
    End Sub

    Private Sub grillaOtPorDia_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaOtPorDia.CellDoubleClick
        AbrirDrillDownPorClave("total")
    End Sub

    Private Sub grillaTotalesPeriodo_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles grillaTotalesPeriodo.CellDoubleClick
        If e.RowIndex < 0 OrElse grillaTotalesPeriodo.Rows(e.RowIndex).IsNewRow Then Exit Sub
        Dim est As String = Convert.ToString(grillaTotalesPeriodo.Rows(e.RowIndex).Cells(0).Value).Trim()
        If est.StartsWith("Total", StringComparison.OrdinalIgnoreCase) Then
            AbrirDrillDownPorClave("total")
        Else
            AbrirOtsPorFiltroColumna(grillaTotalesPeriodo, e, "Estado", "OTs con Estado")
        End If
    End Sub
End Class
