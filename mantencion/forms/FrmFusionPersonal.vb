Imports System.Drawing
Imports System.Text
Imports System.Windows.Forms

Public Class FrmFusionPersonal
    Inherits Form

    Private ReadOnly _svc As New FusionPersonalService()
    Private _todosCandidatos As New List(Of FusionPersonalService.PersonaCandidataInfo)()
    Private _rutPrincipalSel As String = String.Empty

    Private _decisionesCampos As New List(Of FusionPersonalService.CampoPersonalDecision)()
    Private _ordenesAnalizadas As New List(Of FusionPersonalService.OtRelacionFusionItem)()
    Private _categoriasAnalizadas As New List(Of FusionPersonalService.CategoriaRelacionResumen)()
    Private _conflictosAnalizados As New List(Of FusionPersonalService.ConflictoFusionItem)()
    Private _analisisVigente As Boolean = False

    Private _tabAsistente As TabControl
    Private _tpSeleccion As TabPage
    Private _tpEtapaA As TabPage
    Private _tpEtapaB As TabPage
    Private _tpEtapaC As TabPage
    Private _tpEtapaD As TabPage
    Private _tpEtapaE As TabPage
    Private _tpHistorial As TabPage

    ' Etapa 0 controles
    Private _txtFiltro As TextBox
    Private _cmbFiltroModo As ComboBox
    Private _btnRefrescar As Button
    Private _btnDetectarDup As Button
    Private _btnSelFiltrados As Button
    Private _btnDesmarcar As Button
    Private _btnLimpiarSel As Button
    Private _btnAntecedentes As Button
    Private _btnAnalizar As Button
    Private _lblPreguntaPrincipal As Label
    Private _grillaSeleccion As DataGridView

    ' Etapa A controles
    Private _grillaCampos As DataGridView

    ' Etapa B controles
    Private _grillaOt As DataGridView
    Private _btnIncTodasOt As Button
    Private _btnDesmTodasOt As Button
    Private _btnVerOtDetalle As Button
    Private _lblResumenOtTab As Label

    ' Etapa C controles
    Private _grillaCategorias As DataGridView

    ' Etapa D controles
    Private _grillaConflictos As DataGridView
    Private _opcCuentaConservarPrin As RadioButton
    Private _opcCuentaDesactSec As RadioButton
    Private _opcCuentaSinCambios As RadioButton

    ' Etapa E controles
    Private _txtResumenFinal As TextBox
    Private _txtMotivoFusion As TextBox
    Private _chkConfirmar As CheckBox
    Private _btnEjecutarFusion As Button

    ' Historial controles
    Private _grillaHistorial As DataGridView
    Private _btnRefrescarHist As Button
    Private _btnRevertirLote As Button
    Private _btnExportHistXlsx As Button
    Private _btnExportHistPdf As Button

    ' Navegación inferior
    Private _btnAnterior As Button
    Private _btnSiguiente As Button
    Private _btnSalir As Button
    Private _lblPaso As Label

    Public Sub New()
        InicializarComponentesWizard()
    End Sub

    Private Shared Function CrearBotonIcono(ByVal name As String, ByVal texto As String, ByVal img As Image, ByVal loc As Point, ByVal sz As Size) As Button
        Return New Button() With {
            .Name = name,
            .Text = texto,
            .Image = img,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextImageRelation = TextImageRelation.ImageBeforeText,
            .Location = loc,
            .Size = sz,
            .UseVisualStyleBackColor = True
        }
    End Function

    Private Sub InicializarComponentesWizard()
        Me.SuspendLayout()
        Me.Name = "FrmFusionPersonal"
        Me.Text = "Fusión Inteligente de Personal y Usuarios"
        Me.ClientSize = New Size(1020, 661)
        Me.MinimumSize = New Size(940, 580)
        Me.ControlBox = False
        Me.ShowIcon = False
        Me.WindowState = FormWindowState.Normal
        Me.BackColor = Color.FromArgb(229, 235, 235)

        ' Navegación inferior
        Dim pnlNav As New Panel() With {.Name = "pnlNavFusion", .Dock = DockStyle.Bottom, .Height = 48, .Width = Me.ClientSize.Width, .BackColor = Utilitarios.ColorFondoPanel, .BorderStyle = BorderStyle.FixedSingle}
        _btnAnterior = CrearBotonIcono("btnAnteriorFusion", "Anterior", My.Resources.Resources.action_remove, New Point(12, 9), New Size(112, 30))
        _btnSiguiente = CrearBotonIcono("btnSiguienteFusion", "Siguiente", My.Resources.Resources.add, New Point(132, 9), New Size(118, 30))
        _lblPaso = New Label() With {.Name = "lblPasoFusion", .Location = New Point(266, 16), .AutoSize = True, .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.0F, FontStyle.Bold), .Text = "Paso 1 de 6 — Selección de Personal"}
        _btnSalir = CrearBotonIcono("btnSalirFusion", "Salir", My.Resources.Resources.salir, New Point(892, 9), New Size(98, 30))
        AddHandler _btnAnterior.Click, AddressOf btnAnterior_Click
        AddHandler _btnSiguiente.Click, AddressOf btnSiguiente_Click
        AddHandler _btnSalir.Click, Sub() Me.Close()
        pnlNav.Controls.AddRange(New Control() {_btnAnterior, _btnSiguiente, _lblPaso, _btnSalir})
        UiLayoutHelper.VincularBarraDerecha(pnlNav, 12, 9, 8, UiLayoutHelper.AltoBotonEstandar, _btnSalir)

        _tabAsistente = New TabControl() With {.Dock = DockStyle.Fill}
        _tpSeleccion = New TabPage("Selección y Principal")
        _tpEtapaA = New TabPage("Etapa A: Datos Personales")
        _tpEtapaB = New TabPage("Etapa B: Órdenes de Trabajo")
        _tpEtapaC = New TabPage("Etapa C: Datos Asociados")
        _tpEtapaD = New TabPage("Etapa D: Conflictos y Cuentas")
        _tpEtapaE = New TabPage("Etapa E: Resumen y Fusión")
        _tpHistorial = New TabPage("Historial y Reversión")

        ConstruirTabSeleccion()
        ConstruirTabEtapaA()
        ConstruirTabEtapaB()
        ConstruirTabEtapaC()
        ConstruirTabEtapaD()
        ConstruirTabEtapaE()
        ConstruirTabHistorial()

        _tabAsistente.TabPages.AddRange(New TabPage() {_tpSeleccion, _tpEtapaA, _tpEtapaB, _tpEtapaC, _tpEtapaD, _tpEtapaE, _tpHistorial})
        AddHandler _tabAsistente.SelectedIndexChanged, AddressOf tabAsistente_SelectedIndexChanged

        Me.Controls.Add(_tabAsistente)
        Me.Controls.Add(pnlNav)
        Me.ResumeLayout(False)
    End Sub

    Private Sub ConstruirTabSeleccion()
        Dim pnlTop As New Panel() With {.Name = "pnlTopSelFusion", .Dock = DockStyle.Top, .Height = 88, .Width = Me.ClientSize.Width - 8, .Padding = New Padding(8)}
        Dim lblB As New Label() With {.Text = "Buscar:", .AutoSize = True, .Location = New Point(10, 14)}
        _txtFiltro = New TextBox() With {.Name = "txtFiltroFusion", .Location = New Point(64, 11), .Size = New Size(250, 22), .PlaceholderText = "RUT, nombre, apellido, correo, alias, usuario..."}
        AddHandler _txtFiltro.TextChanged, Sub() PoblarGrillaSeleccionFiltrada()

        Dim lblM As New Label() With {.Text = "Filtro:", .AutoSize = True, .Location = New Point(324, 14)}
        _cmbFiltroModo = New ComboBox() With {.Name = "cmbFiltroModoFusion", .Location = New Point(370, 11), .Size = New Size(205, 22), .DropDownStyle = ComboBoxStyle.DropDownList}
        _cmbFiltroModo.Items.AddRange(New Object() {"Todos (no fusionados)", "Solo activos", "Solo posibles duplicados", "Incluir ya fusionados"})
        _cmbFiltroModo.SelectedIndex = 0
        AddHandler _cmbFiltroModo.SelectedIndexChanged, Sub() PoblarGrillaSeleccionFiltrada()

        _btnRefrescar = CrearBotonIcono("btnRefrescarFusion", "Refrescar", My.Resources.Resources._16__Find_, New Point(584, 8), New Size(118, 30))
        _btnDetectarDup = CrearBotonIcono("btnDetectarDuplicados", "Detectar Duplicados", My.Resources.Resources.checklist, New Point(710, 8), New Size(182, 30))
        AddHandler _btnRefrescar.Click, Sub() CargarCandidatosDesdeBd()
        AddHandler _btnDetectarDup.Click, Sub()
                                              _cmbFiltroModo.SelectedIndex = 2
                                              PoblarGrillaSeleccionFiltrada()
                                          End Sub

        _btnSelFiltrados = CrearBotonIcono("btnSelFiltrados", "Sel. Filtrados", My.Resources.Resources.checklist, New Point(10, 46), New Size(140, 30))
        _btnDesmarcar = CrearBotonIcono("btnDesmarcarTodos", "Desmarcar Todos", My.Resources.Resources._16__Clear_, New Point(158, 46), New Size(150, 30))
        _btnLimpiarSel = CrearBotonIcono("btnLimpiarSelFusion", "Limpiar Sel.", My.Resources.Resources._16__Delete_, New Point(316, 46), New Size(124, 30))
        _btnAntecedentes = CrearBotonIcono("btnVerAntecedentes", "Ver Antecedentes", My.Resources.Resources.informe, New Point(448, 46), New Size(165, 30))
        _btnAnalizar = CrearBotonIcono("btnAnalizarFusion", "Analizar Fusión", My.Resources.Resources.operations, New Point(621, 46), New Size(165, 30))

        AddHandler _btnSelFiltrados.Click, AddressOf btnSelFiltrados_Click
        AddHandler _btnDesmarcar.Click, AddressOf btnDesmarcarTodos_Click
        AddHandler _btnLimpiarSel.Click, AddressOf btnDesmarcarTodos_Click
        AddHandler _btnAntecedentes.Click, AddressOf btnVerAntecedentes_Click
        AddHandler _btnAnalizar.Click, Sub() EjecutarAnalisisYAvanzar()

        pnlTop.Controls.AddRange(New Control() {lblB, _txtFiltro, lblM, _cmbFiltroModo, _btnRefrescar, _btnDetectarDup, _btnSelFiltrados, _btnDesmarcar, _btnLimpiarSel, _btnAntecedentes, _btnAnalizar})

        Dim pnlBottom As New Panel() With {.Dock = DockStyle.Bottom, .Height = 36, .BackColor = Color.FromArgb(240, 246, 247)}
        _lblPreguntaPrincipal = New Label() With {
            .Name = "lblPreguntaPrincipal",
            .Location = New Point(10, 9),
            .AutoSize = True,
            .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.5F, FontStyle.Bold),
            .ForeColor = Utilitarios.ColorPrimario,
            .Text = "¿Qué registro deseas conservar como principal? -> Seleccione 2 o más registros y marque uno en la columna 'Principal'."
        }
        pnlBottom.Controls.Add(_lblPreguntaPrincipal)

        _grillaSeleccion = New DataGridView() With {
            .Name = "grillaSeleccionPersonal",
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }
        AddHandler _grillaSeleccion.CurrentCellDirtyStateChanged, AddressOf GrillaCommitOnDirty
        AddHandler _grillaSeleccion.CellValueChanged, AddressOf grillaSeleccion_CellValueChanged
        AddHandler _grillaSeleccion.CellDoubleClick, Sub(s, e)
                                                         If e.RowIndex >= 0 Then MostrarAntecedentesFila(e.RowIndex)
                                                     End Sub

        _tpSeleccion.Controls.Add(_grillaSeleccion)
        _tpSeleccion.Controls.Add(pnlBottom)
        _tpSeleccion.Controls.Add(pnlTop)
    End Sub

    Private Sub ConstruirTabEtapaA()
        Dim lblTit As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 36,
            .Padding = New Padding(10, 10, 10, 4),
            .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.5F, FontStyle.Bold),
            .Text = "ETAPA A — Resolución de datos personales (elija la estrategia por campo; 'Revisar Manualmente' bloquea la fusión hasta definir un valor):"
        }
        _grillaCampos = New DataGridView() With {
            .Name = "grillaCamposPersonal",
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .RowHeadersVisible = False
        }
        _grillaCampos.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCampoCod", .HeaderText = "Campo", .Visible = False, .ReadOnly = True})
        _grillaCampos.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCampoEtiqueta", .HeaderText = "Atributo Personal", .ReadOnly = True, .Width = 170})
        _grillaCampos.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colValorPrin", .HeaderText = "Dato Principal", .ReadOnly = True, .Width = 200})
        _grillaCampos.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colValorSec", .HeaderText = "Datos Secundarios", .ReadOnly = True, .Width = 220})
        Dim colDec As New DataGridViewComboBoxColumn() With {
            .Name = "colDecisionCampo",
            .HeaderText = "Decisión",
            .Width = 175
        }
        colDec.Items.AddRange(New Object() {"Mantener Principal", "Tomar de Secundario", "Completar si Vacío", "Combinar", "Revisar Manualmente"})
        _grillaCampos.Columns.Add(colDec)
        _grillaCampos.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colValorFinal", .HeaderText = "Valor Final a Conservar", .ReadOnly = False, .Width = 215})

        AddHandler _grillaCampos.CurrentCellDirtyStateChanged, AddressOf GrillaCommitOnDirty
        AddHandler _grillaCampos.CellValueChanged, AddressOf grillaCampos_CellValueChanged

        _tpEtapaA.Controls.Add(_grillaCampos)
        _tpEtapaA.Controls.Add(lblTit)
    End Sub

    Private Sub ConstruirTabEtapaB()
        Dim pnlTop As New Panel() With {.Dock = DockStyle.Top, .Height = 76, .Padding = New Padding(8)}
        Dim lblQ As New Label() With {
            .Location = New Point(10, 8),
            .AutoSize = True,
            .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.5F, FontStyle.Bold),
            .Text = "ETAPA B — ¿Deseas incorporar las órdenes de trabajo asociadas a los registros seleccionados?"
        }
        _lblResumenOtTab = New Label() With {.Location = New Point(10, 44), .AutoSize = True, .Text = "0 OT detectadas."}
        _btnIncTodasOt = CrearBotonIcono("btnIncorporarTodasOt", "Incorporar Todas", My.Resources.Resources.checklist, New Point(440, 36), New Size(165, 29))
        _btnDesmTodasOt = CrearBotonIcono("btnDesmarcarTodasOt", "Desmarcar Todas", My.Resources.Resources._16__Clear_, New Point(613, 36), New Size(162, 29))
        _btnVerOtDetalle = CrearBotonIcono("btnConsultarDetalleOtFusion", "Consultar OT", My.Resources.Resources._16__Find_, New Point(783, 36), New Size(146, 29))

        AddHandler _btnIncTodasOt.Click, Sub() MarcarTodasOtEtapaB(True)
        AddHandler _btnDesmTodasOt.Click, Sub() MarcarTodasOtEtapaB(False)
        AddHandler _btnVerOtDetalle.Click, AddressOf btnVerOtDetalle_Click

        pnlTop.Controls.AddRange(New Control() {lblQ, _lblResumenOtTab, _btnIncTodasOt, _btnDesmTodasOt, _btnVerOtDetalle})

        _grillaOt = New DataGridView() With {
            .Name = "grillaOtFusion",
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }
        AddHandler _grillaOt.CurrentCellDirtyStateChanged, AddressOf GrillaCommitOnDirty
        AddHandler _grillaOt.CellDoubleClick, Sub(s, e)
                                                  If e.RowIndex >= 0 Then btnVerOtDetalle_Click(s, EventArgs.Empty)
                                              End Sub

        _tpEtapaB.Controls.Add(_grillaOt)
        _tpEtapaB.Controls.Add(pnlTop)
    End Sub

    Private Sub ConstruirTabEtapaC()
        Dim lblTit As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 36,
            .Padding = New Padding(10, 10, 10, 4),
            .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.5F, FontStyle.Bold),
            .Text = "ETAPA C — Datos asociados cruzados (cantidades reales encontradas en base de datos por categoría):"
        }
        _grillaCategorias = New DataGridView() With {
            .Name = "grillaCategoriasFusion",
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .RowHeadersVisible = False
        }
        AddHandler _grillaCategorias.CurrentCellDirtyStateChanged, AddressOf GrillaCommitOnDirty

        _tpEtapaC.Controls.Add(_grillaCategorias)
        _tpEtapaC.Controls.Add(lblTit)
    End Sub

    Private Sub ConstruirTabEtapaD()
        Dim pnlCuentas As New GroupBox() With {
            .Dock = DockStyle.Bottom,
            .Height = 128,
            .Text = "Resolución de Cuentas de Acceso (dbo.usuario) — Nunca copia contraseñas ni eleva permisos",
            .Padding = New Padding(10)
        }
        _opcCuentaConservarPrin = New RadioButton() With {.Name = "opcCuentaConservarPrin", .Text = "Conservar cuenta del Principal y desactivar cuentas secundarias (recomendado)", .AutoSize = True, .Location = New Point(16, 26), .Checked = True}
        _opcCuentaDesactSec = New RadioButton() With {.Name = "opcCuentaDesactSec", .Text = "Desactivar cuentas secundarias sin crear acceso nuevo", .AutoSize = True, .Location = New Point(16, 54)}
        _opcCuentaSinCambios = New RadioButton() With {.Name = "opcCuentaSinCambios", .Text = "Mantener cuentas de usuario sin cambios por ahora", .AutoSize = True, .Location = New Point(16, 82)}
        pnlCuentas.Controls.AddRange(New Control() {_opcCuentaConservarPrin, _opcCuentaDesactSec, _opcCuentaSinCambios})

        Dim lblTit As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 36,
            .Padding = New Padding(10, 10, 10, 4),
            .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.5F, FontStyle.Bold),
            .Text = "ETAPA D — Conflictos de integridad, duplicidad de relaciones y seguridad de cuentas:"
        }
        _grillaConflictos = New DataGridView() With {
            .Name = "grillaConflictosFusion",
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .RowHeadersVisible = False
        }

        _tpEtapaD.Controls.Add(_grillaConflictos)
        _tpEtapaD.Controls.Add(pnlCuentas)
        _tpEtapaD.Controls.Add(lblTit)
    End Sub

    Private Sub ConstruirTabEtapaE()
        Dim pnlAccion As New Panel() With {.Name = "pnlAccionEtapaE", .Dock = DockStyle.Bottom, .Height = 128, .Width = Me.ClientSize.Width - 8, .Padding = New Padding(10)}
        Dim lblMot As New Label() With {.Text = "Motivo de la fusión (obligatorio para auditoría):", .AutoSize = True, .Location = New Point(12, 10), .Font = Utilitarios.ObtenerFuenteCache("Segoe UI", 9.0F, FontStyle.Bold)}
        _txtMotivoFusion = New TextBox() With {.Name = "txtMotivoFusion", .Location = New Point(12, 32), .Size = New Size(720, 22), .MaxLength = 300, .PlaceholderText = "Ej. Consolidación de registro duplicado de técnico manteniendo historial de OT"}
        _chkConfirmar = New CheckBox() With {.Name = "chkConfirmarFusion", .Location = New Point(12, 66), .AutoSize = True, .Text = "Confirmo consolidar los registros seleccionados conservando equivalencia e historial reversible."}
        _btnEjecutarFusion = CrearBotonIcono("btnEjecutarFusion", "Ejecutar Fusión Transaccional", My.Resources.Resources.guardar_16x16, New Point(730, 62), New Size(242, 32))
        AddHandler _btnEjecutarFusion.Click, AddressOf btnEjecutarFusion_Click
        pnlAccion.Controls.AddRange(New Control() {lblMot, _txtMotivoFusion, _chkConfirmar, _btnEjecutarFusion})
        AddHandler pnlAccion.SizeChanged, Sub()
                                              If _txtMotivoFusion IsNot Nothing AndAlso Not _txtMotivoFusion.IsDisposed Then
                                                  _txtMotivoFusion.Width = Math.Max(260, pnlAccion.ClientSize.Width - 24)
                                              End If
                                          End Sub
        UiLayoutHelper.VincularBarraDerecha(pnlAccion, 12, 62, 8, 32, _btnEjecutarFusion)

        _txtResumenFinal = New TextBox() With {
            .Name = "txtResumenFinalFusion",
            .Dock = DockStyle.Fill,
            .Multiline = True,
            .ReadOnly = True,
            .ScrollBars = ScrollBars.Vertical,
            .Font = Utilitarios.ObtenerFuenteCache("Consolas", 9.5F, FontStyle.Regular),
            .BackColor = Color.White
        }

        _tpEtapaE.Controls.Add(_txtResumenFinal)
        _tpEtapaE.Controls.Add(pnlAccion)
    End Sub

    Private Sub ConstruirTabHistorial()
        Dim pnlTop As New Panel() With {.Dock = DockStyle.Top, .Height = 46, .Padding = New Padding(8)}
        _btnRefrescarHist = CrearBotonIcono("btnRefrescarHistorialFusion", "Refrescar", My.Resources.Resources._16__Find_, New Point(10, 8), New Size(124, 29))
        _btnRevertirLote = CrearBotonIcono("btnRevertirLoteFusion", "Revertir Lote Seleccionado", My.Resources.Resources._16__Delete_, New Point(142, 8), New Size(216, 29))
        _btnExportHistXlsx = CrearBotonIcono("btnExportarHistorialFusionXlsx", "Exportar XLSX", My.Resources.Resources.icono_excel1, New Point(366, 8), New Size(146, 29))
        _btnExportHistPdf = CrearBotonIcono("btnExportarHistorialFusionPdf", "Exportar PDF", My.Resources.Resources.icono_pdf, New Point(520, 8), New Size(142, 29))

        AddHandler _btnRefrescarHist.Click, Sub() RecargarHistorialLotes()
        AddHandler _btnRevertirLote.Click, AddressOf btnRevertirLote_Click
        AddHandler _btnExportHistXlsx.Click, AddressOf btnExportHistXlsx_Click
        AddHandler _btnExportHistPdf.Click, AddressOf btnExportHistPdf_Click

        pnlTop.Controls.AddRange(New Control() {_btnRefrescarHist, _btnRevertirLote, _btnExportHistXlsx, _btnExportHistPdf})

        _grillaHistorial = New DataGridView() With {
            .Name = "grillaHistorialFusion",
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .RowHeadersVisible = False
        }
        _tpHistorial.Controls.Add(_grillaHistorial)
        _tpHistorial.Controls.Add(pnlTop)
    End Sub

    Private Sub GrillaCommitOnDirty(ByVal sender As Object, ByVal e As EventArgs)
        Dim g = TryCast(sender, DataGridView)
        If g IsNot Nothing AndAlso g.IsCurrentCellDirty Then
            g.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub FrmFusionPersonal_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not Usuario.AutorizarModulo(Usuario.PermisoFusionPersonal, "Fusión Inteligente de Personal y Usuarios", Me) Then
            Me.Close()
            Exit Sub
        End If
        Me.DoubleBuffered = True
        Me.SuspendLayout()
        Try
            CargarCandidatosDesdeBd()
            RecargarHistorialLotes()
            Utilitarios.AplicarTemaModerno(Me)
            AjustarLayoutWizardFusion()
            ActualizarNavegacion()
        Catch ex As Exception
            RegistroErrores.MostrarYRegistrar(ex, "Fusión de Personal (Carga Inicial)", True, Me)
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    Private Sub AjustarLayoutWizardFusion()
        If _btnAnterior IsNot Nothing AndAlso _btnAnterior.Parent IsNot Nothing Then
            Dim pnlNav As Control = _btnAnterior.Parent
            UiLayoutHelper.DistribuirFilaBotones(pnlNav, New Button() {_btnAnterior, _btnSiguiente}, 12, 9, 8, UiLayoutHelper.AltoBotonEstandar, 10, 8, False)
            _lblPaso.Left = _btnSiguiente.Right + 14
            UiLayoutHelper.VincularBarraDerecha(pnlNav, 12, 9, 8, UiLayoutHelper.AltoBotonEstandar, _btnSalir)
        End If
        If _btnRefrescar IsNot Nothing AndAlso _btnRefrescar.Parent IsNot Nothing Then
            Dim pnlSelTop As Control = _btnRefrescar.Parent
            UiLayoutHelper.DistribuirFilaBotones(pnlSelTop, New Button() {_btnRefrescar, _btnDetectarDup}, _cmbFiltroModo.Right + 10, 7, 8, UiLayoutHelper.AltoBotonEstandar, 10, 6, False)
            UiLayoutHelper.DistribuirFilaBotones(pnlSelTop, New Button() {_btnSelFiltrados, _btnDesmarcar, _btnLimpiarSel, _btnAntecedentes, _btnAnalizar}, 10, 45, 8, UiLayoutHelper.AltoBotonEstandar, 10, 8, False)
        End If
        If _btnIncTodasOt IsNot Nothing AndAlso _btnIncTodasOt.Parent IsNot Nothing Then
            UiLayoutHelper.DistribuirFilaBotones(_btnIncTodasOt.Parent, New Button() {_btnIncTodasOt, _btnDesmTodasOt, _btnVerOtDetalle}, Math.Max(420, _lblResumenOtTab.Right + 16), 36, 8, UiLayoutHelper.AltoBotonEstandar, 10, 8, False)
        End If
        If _btnRefrescarHist IsNot Nothing AndAlso _btnRefrescarHist.Parent IsNot Nothing Then
            UiLayoutHelper.DistribuirFilaBotones(_btnRefrescarHist.Parent, New Button() {_btnRefrescarHist, _btnRevertirLote, _btnExportHistXlsx, _btnExportHistPdf}, 10, 8, 8, UiLayoutHelper.AltoBotonEstandar, 10, 8, False)
        End If
        If _btnEjecutarFusion IsNot Nothing AndAlso _btnEjecutarFusion.Parent IsNot Nothing Then
            UiLayoutHelper.VincularBarraDerecha(_btnEjecutarFusion.Parent, 12, 62, 8, 32, _btnEjecutarFusion)
        End If
    End Sub

    Private Sub CargarCandidatosDesdeBd()
        _todosCandidatos = _svc.CargarCandidatosFusion()
        _analisisVigente = False
        PoblarGrillaSeleccionFiltrada()
    End Sub

    Private Sub PoblarGrillaSeleccionFiltrada()
        Dim selActual As New HashSet(Of String)(StringComparer.Ordinal)
        For Each r As DataGridViewRow In _grillaSeleccion.Rows
            If Not r.IsNewRow AndAlso True.Equals(r.Cells(0).Value) Then
                selActual.Add(Convert.ToString(r.Cells("colRutAlmacenado").Value))
            End If
        Next

        _grillaSeleccion.Columns.Clear()
        _grillaSeleccion.Columns.Add(New DataGridViewCheckBoxColumn() With {.Name = "colSel", .HeaderText = "Sel.", .Width = 42})
        _grillaSeleccion.Columns.Add(New DataGridViewCheckBoxColumn() With {.Name = "colPrin", .HeaderText = "Principal", .Width = 65})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colIdInt", .HeaderText = "ID", .ReadOnly = True, .Width = 52})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colRutFmt", .HeaderText = "RUT", .ReadOnly = True, .Width = 92})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colNombres", .HeaderText = "Nombre", .ReadOnly = True, .Width = 115})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colApellidos", .HeaderText = "Apellidos", .ReadOnly = True, .Width = 140})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCorreo", .HeaderText = "Correo", .ReadOnly = True, .Width = 135})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colUsuario", .HeaderText = "Usuario", .ReadOnly = True, .Width = 88})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCargo", .HeaderText = "Cargo", .ReadOnly = True, .Width = 110})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colAlias", .HeaderText = "Especialidad/Alias", .ReadOnly = True, .Width = 100})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colPlanta", .HeaderText = "Planta", .ReadOnly = True, .Width = 100})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colSeccion", .HeaderText = "Sección", .ReadOnly = True, .Width = 100})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colEstado", .HeaderText = "Estado", .ReadOnly = True, .Width = 72})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCantOt", .HeaderText = "Cant. OT", .ReadOnly = True, .Width = 65})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCantRel", .HeaderText = "Relac.", .ReadOnly = True, .Width = 60})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colUltMov", .HeaderText = "Último Mov.", .ReadOnly = True, .Width = 85})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colDup", .HeaderText = "Coincidencias / RUT", .ReadOnly = True, .Width = 140})
        _grillaSeleccion.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colRutAlmacenado", .Visible = False, .ReadOnly = True})

        Dim q As String = If(_txtFiltro IsNot Nothing, _txtFiltro.Text.Trim(), String.Empty)
        Dim modo As Integer = If(_cmbFiltroModo IsNot Nothing, _cmbFiltroModo.SelectedIndex, 0)

        For Each p In _todosCandidatos
            If modo = 0 AndAlso p.Fusionado Then Continue For
            If modo = 1 AndAlso (Not p.Activo OrElse p.Fusionado) Then Continue For
            If modo = 2 AndAlso (p.Fusionado OrElse (String.IsNullOrWhiteSpace(p.PosibleDuplicado) AndAlso p.RutValido)) Then Continue For

            If Not String.IsNullOrEmpty(q) Then
                Dim haystack As String = String.Concat(p.RutNormalizado, " ", p.Nombres, " ", p.ApPaterno, " ", p.ApMaterno, " ", p.Email, " ", p.UsuarioCuenta, " ", p.AliasNombre, " ", p.CargoDesc, " ", p.PlantaDesc, " ", p.SeccionDesc)
                If haystack.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 Then Continue For
            End If

            Dim estadoTxt As String = If(p.Fusionado, "Fusionado -> " & p.RutFusionPrincipal, If(p.Activo, "Activo", "Inactivo"))
            Dim diagTxt As String = If(Not p.RutValido, If(String.IsNullOrEmpty(p.PosibleDuplicado), "DV inválido", "DV inválido; " & p.PosibleDuplicado), p.PosibleDuplicado)
            Dim esSel As Boolean = selActual.Contains(p.RutAlmacenado)
            Dim esPrin As Boolean = String.Equals(_rutPrincipalSel, p.RutAlmacenado, StringComparison.Ordinal) AndAlso esSel

            Dim idx As Integer = _grillaSeleccion.Rows.Add(
                esSel, esPrin, p.CodInterno, p.RutNormalizado & "-" & p.Dv,
                p.Nombres, p.ApPaterno & " " & p.ApMaterno, p.Email, p.UsuarioCuenta,
                p.CargoDesc, p.AliasNombre, p.PlantaDesc, p.SeccionDesc,
                estadoTxt, p.CantOtDistinct, p.CantRelacionesTotal, p.UltimoMovimiento, diagTxt, p.RutAlmacenado)

            If Not String.IsNullOrWhiteSpace(p.PosibleDuplicado) Then
                _grillaSeleccion.Rows(idx).DefaultCellStyle.BackColor = Color.FromArgb(255, 249, 230)
            End If
            If p.Fusionado Then
                _grillaSeleccion.Rows(idx).DefaultCellStyle.ForeColor = Color.DimGray
            End If
        Next
        ActualizarEtiquetaPrincipal()
    End Sub

    Private Sub grillaSeleccion_CellValueChanged(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Exit Sub
        Dim row = _grillaSeleccion.Rows(e.RowIndex)
        Dim rutRaw As String = Convert.ToString(row.Cells("colRutAlmacenado").Value)

        If e.ColumnIndex = 1 Then ' Radio exclusivo Principal
            If True.Equals(row.Cells(1).Value) Then
                _rutPrincipalSel = rutRaw
                row.Cells(0).Value = True
                For Each r As DataGridViewRow In _grillaSeleccion.Rows
                    If r.Index <> e.RowIndex AndAlso True.Equals(r.Cells(1).Value) Then
                        r.Cells(1).Value = False
                    End If
                Next
            ElseIf String.Equals(_rutPrincipalSel, rutRaw, StringComparison.Ordinal) Then
                _rutPrincipalSel = String.Empty
            End If
        ElseIf e.ColumnIndex = 0 Then
            If Not True.Equals(row.Cells(0).Value) AndAlso True.Equals(row.Cells(1).Value) Then
                row.Cells(1).Value = False
                _rutPrincipalSel = String.Empty
            End If
        End If
        _analisisVigente = False
        ActualizarEtiquetaPrincipal()
    End Sub

    Private Sub ActualizarEtiquetaPrincipal()
        Dim selCount As Integer = 0
        Dim prinObj As FusionPersonalService.PersonaCandidataInfo = Nothing
        For Each r As DataGridViewRow In _grillaSeleccion.Rows
            If Not r.IsNewRow AndAlso True.Equals(r.Cells(0).Value) Then selCount += 1
        Next
        If Not String.IsNullOrEmpty(_rutPrincipalSel) Then
            prinObj = _todosCandidatos.Find(Function(x) String.Equals(x.RutAlmacenado, _rutPrincipalSel, StringComparison.Ordinal))
        End If
        If prinObj IsNot Nothing Then
            _lblPreguntaPrincipal.Text = String.Format("¿Qué registro deseas conservar como principal? -> {0}-{1} ({2} {3}) | Seleccionados totales: {4}",
                                                       prinObj.RutNormalizado, prinObj.Dv, prinObj.Nombres, prinObj.ApPaterno, selCount)
        Else
            _lblPreguntaPrincipal.Text = String.Format("¿Qué registro deseas conservar como principal? -> Marque al menos 2 registros y elija uno en la columna 'Principal' (Seleccionados: {0}).", selCount)
        End If
    End Sub

    Private Sub btnSelFiltrados_Click(ByVal sender As Object, ByVal e As EventArgs)
        For Each r As DataGridViewRow In _grillaSeleccion.Rows
            If Not r.IsNewRow Then r.Cells(0).Value = True
        Next
        ActualizarEtiquetaPrincipal()
    End Sub

    Private Sub btnDesmarcarTodos_Click(ByVal sender As Object, ByVal e As EventArgs)
        _rutPrincipalSel = String.Empty
        For Each r As DataGridViewRow In _grillaSeleccion.Rows
            If Not r.IsNewRow Then
                r.Cells(0).Value = False
                r.Cells(1).Value = False
            End If
        Next
        _analisisVigente = False
        ActualizarEtiquetaPrincipal()
    End Sub

    Private Sub btnVerAntecedentes_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _grillaSeleccion.CurrentRow Is Nothing OrElse _grillaSeleccion.CurrentRow.IsNewRow Then
            MessageBox.Show(Me, "Seleccione una fila para consultar sus antecedentes.", "Fusión de Personal", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        MostrarAntecedentesFila(_grillaSeleccion.CurrentRow.Index)
    End Sub

    Private Sub MostrarAntecedentesFila(ByVal rowIndex As Integer)
        Dim rutRaw As String = Convert.ToString(_grillaSeleccion.Rows(rowIndex).Cells("colRutAlmacenado").Value)
        Dim p = _todosCandidatos.Find(Function(x) String.Equals(x.RutAlmacenado, rutRaw, StringComparison.Ordinal))
        If p Is Nothing Then Exit Sub
        Dim msg As String = String.Format(
            "RUT: {0}-{1} ({2}){9}" &
            "Nombre: {3} {4} {5}{9}" &
            "Alias: {6} | Correo: {7}{9}" &
            "Cargo: {8} | Planta: {10} | Sección: {11}{9}" &
            "Cuenta Usuario: {12} (Perfil: {13}, Estado: {14}){9}" &
            "OT participadas: {15:N0} | Total relaciones: {16:N0} | Último mov.: {17}{9}" &
            "Observación integridad: {18}",
            p.RutNormalizado, p.Dv, If(p.RutValido, "DV válido", "DV inválido"),
            p.Nombres, p.ApPaterno, p.ApMaterno, p.AliasNombre, p.Email, p.CargoDesc, Environment.NewLine,
            p.PlantaDesc, p.SeccionDesc,
            If(String.IsNullOrEmpty(p.UsuarioCuenta), "(Sin cuenta)", p.UsuarioCuenta), p.PerfilCuenta, p.EstadoCuenta,
            p.CantOtDistinct, p.CantRelacionesTotal, p.UltimoMovimiento, If(String.IsNullOrEmpty(p.PosibleDuplicado), "Sin alertas", p.PosibleDuplicado))
        MessageBox.Show(Me, msg, "Antecedentes del Registro", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Function ObtenerSeleccionActual(ByRef prin As FusionPersonalService.PersonaCandidataInfo, ByRef secundarios As List(Of FusionPersonalService.PersonaCandidataInfo), ByRef errorMsg As String) As Boolean
        prin = Nothing
        secundarios = New List(Of FusionPersonalService.PersonaCandidataInfo)()
        errorMsg = String.Empty
        Dim marcados As New List(Of FusionPersonalService.PersonaCandidataInfo)()

        For Each r As DataGridViewRow In _grillaSeleccion.Rows
            If Not r.IsNewRow AndAlso True.Equals(r.Cells(0).Value) Then
                Dim raw As String = Convert.ToString(r.Cells("colRutAlmacenado").Value)
                Dim info = _todosCandidatos.Find(Function(x) String.Equals(x.RutAlmacenado, raw, StringComparison.Ordinal))
                If info IsNot Nothing Then marcados.Add(info)
            End If
        Next

        If marcados.Count < 2 Then
            errorMsg = "Debe seleccionar al menos 2 registros (1 principal y al menos 1 secundario) para analizar o fusionar."
            Return False
        End If
        prin = marcados.Find(Function(x) String.Equals(x.RutAlmacenado, _rutPrincipalSel, StringComparison.Ordinal))
        If prin Is Nothing Then
            errorMsg = "Debe indicar cuál de los registros marcados conservará como Principal (columna 'Principal')."
            Return False
        End If
        For Each m In marcados
            If Not String.Equals(m.RutAlmacenado, prin.RutAlmacenado, StringComparison.Ordinal) Then
                secundarios.Add(m)
            End If
        Next
        Return secundarios.Count > 0
    End Function

    Private Sub EjecutarAnalisisYAvanzar()
        Dim prin As FusionPersonalService.PersonaCandidataInfo = Nothing
        Dim secs As List(Of FusionPersonalService.PersonaCandidataInfo) = Nothing
        Dim err As String = String.Empty
        If Not ObtenerSeleccionActual(prin, secs, err) Then
            MessageBox.Show(Me, err, "Validación de Fusión", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Try
            _decisionesCampos = _svc.ConstruirMatrizCamposPersonales(prin, secs)
            _svc.AnalizarRelacionesYOrdenes(prin, secs, _ordenesAnalizadas, _categoriasAnalizadas, _conflictosAnalizados)
            PoblarGrillasAnalisis()
            _analisisVigente = True
            _tabAsistente.SelectedTab = _tpEtapaA
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub PoblarGrillasAnalisis()
        ' Etapa A
        _grillaCampos.Rows.Clear()
        For Each d In _decisionesCampos
            _grillaCampos.Rows.Add(d.CampoTecnico, d.Etiqueta, d.ValorPrincipal, d.ValorSecundarioResumen, d.Decision, d.ValorFinalElegido)
        Next

        ' Etapa B
        _grillaOt.Columns.Clear()
        _grillaOt.Columns.Add(New DataGridViewCheckBoxColumn() With {.Name = "colOtInc", .HeaderText = "Inc.", .Width = 42})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtOrig", .HeaderText = "Origen", .ReadOnly = True, .Width = 105})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtNum", .HeaderText = "N° OT", .ReadOnly = True, .Width = 68})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtFec", .HeaderText = "Fecha", .ReadOnly = True, .Width = 82})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtMaq", .HeaderText = "Máquina", .ReadOnly = True, .Width = 140})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtPlanta", .HeaderText = "Planta", .ReadOnly = True, .Width = 95})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtSec", .HeaderText = "Sección", .ReadOnly = True, .Width = 95})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtEst", .HeaderText = "Estado", .ReadOnly = True, .Width = 68})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtTec", .HeaderText = "Técnico", .ReadOnly = True, .Width = 120})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtResp", .HeaderText = "Responsable", .ReadOnly = True, .Width = 92})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtSol", .HeaderText = "Solicitante", .ReadOnly = True, .Width = 92})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtHrs", .HeaderText = "Horas", .ReadOnly = True, .Width = 55})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtObs", .HeaderText = "Observaciones OT", .ReadOnly = True, .Width = 180})
        _grillaOt.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOtCruce", .HeaderText = "Estado Cruce", .ReadOnly = True, .Width = 165})
        For i As Integer = 0 To _ordenesAnalizadas.Count - 1
            Dim o = _ordenesAnalizadas(i)
            Dim cruceTxt As String = If(o.YaExisteEnPrincipal, "YA EXISTE EN PRINCIPAL (Sin duplicar)", "OK - Migrar al Principal")
            Dim idx As Integer = _grillaOt.Rows.Add(o.Incorporar, o.OrigenTabla, o.NumOt, o.FechaOt, o.Maquina, o.Planta, o.Seccion, o.EstadoOt, o.TecnicoOrigen, o.Responsable, o.Solicitante, o.HorasDetencion, o.ObservacionOt, cruceTxt)
            _grillaOt.Rows(idx).Tag = i
            If o.YaExisteEnPrincipal Then _grillaOt.Rows(idx).DefaultCellStyle.BackColor = Color.FromArgb(255, 244, 229)
        Next
        _lblResumenOtTab.Text = String.Format("{0:N0} órdenes de trabajo detectadas ({1:N0} compartidas que se consolidarán sin duplicar).",
                                              _ordenesAnalizadas.Count, _ordenesAnalizadas.FindAll(Function(x) x.YaExisteEnPrincipal).Count)

        ' Etapa C
        _grillaCategorias.Columns.Clear()
        _grillaCategorias.Columns.Add(New DataGridViewCheckBoxColumn() With {.Name = "colCatInc", .HeaderText = "Integrar", .Width = 65})
        _grillaCategorias.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCatCod", .Visible = False, .ReadOnly = True})
        _grillaCategorias.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCatDesc", .HeaderText = "Categoría / Tabla Relacionada", .ReadOnly = True, .Width = 340})
        _grillaCategorias.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCatCant", .HeaderText = "Registros Reales", .ReadOnly = True, .Width = 120})
        _grillaCategorias.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCatDup", .HeaderText = "Duplicados", .ReadOnly = True, .Width = 95})
        _grillaCategorias.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colCatObs", .HeaderText = "Regla Aplicada", .ReadOnly = True, .Width = 350})
        For Each cat In _categoriasAnalizadas
            _grillaCategorias.Rows.Add(cat.Incorporar, cat.CodigoCategoria, cat.DescripcionCategoria, cat.CantidadReal, cat.CantidadDuplicados, cat.Observacion)
        Next

        ' Etapa D
        _grillaConflictos.Columns.Clear()
        _grillaConflictos.Columns.Add("colSev", "Severidad")
        _grillaConflictos.Columns.Add("colCat", "Categoría")
        _grillaConflictos.Columns.Add("colDesc", "Detalle del Conflicto")
        _grillaConflictos.Columns(0).Width = 110
        _grillaConflictos.Columns(1).Width = 200
        _grillaConflictos.Columns(2).Width = 640
        If _conflictosAnalizados.Count = 0 Then
            _grillaConflictos.Rows.Add("OK", "Integridad", "No se detectaron conflictos bloqueantes ni inconsistencias graves.")
        Else
            For Each c In _conflictosAnalizados
                Dim rIdx As Integer = _grillaConflictos.Rows.Add(c.Severidad, c.Categoria, c.Descripcion)
                If c.EsBloqueante Then
                    _grillaConflictos.Rows(rIdx).DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226)
                Else
                    _grillaConflictos.Rows(rIdx).DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195)
                End If
            Next
        End If
        ActualizarResumenFinalEtapaE()
    End Sub

    Private Sub grillaCampos_CellValueChanged(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex <> 4 Then Exit Sub
        Dim row = _grillaCampos.Rows(e.RowIndex)
        Dim dec As String = Convert.ToString(row.Cells(4).Value)
        Dim vPrin As String = Convert.ToString(row.Cells(2).Value)
        Dim vSec As String = Convert.ToString(row.Cells(3).Value).Split("|"c)(0).Trim()
        Select Case dec
            Case "Mantener Principal"
                row.Cells(5).Value = vPrin
            Case "Tomar de Secundario"
                If Not String.IsNullOrEmpty(vSec) Then row.Cells(5).Value = vSec
            Case "Completar si Vacío"
                row.Cells(5).Value = If(String.IsNullOrWhiteSpace(vPrin), vSec, vPrin)
            Case "Combinar"
                If String.IsNullOrWhiteSpace(vPrin) Then
                    row.Cells(5).Value = vSec
                ElseIf String.IsNullOrWhiteSpace(vSec) OrElse String.Equals(vPrin, vSec, StringComparison.OrdinalIgnoreCase) Then
                    row.Cells(5).Value = vPrin
                Else
                    row.Cells(5).Value = vPrin & " / " & vSec
                End If
        End Select
        If e.RowIndex < _decisionesCampos.Count Then
            _decisionesCampos(e.RowIndex).Decision = dec
            _decisionesCampos(e.RowIndex).ValorFinalElegido = Convert.ToString(row.Cells(5).Value)
        End If
    End Sub

    Private Sub MarcarTodasOtEtapaB(ByVal marcar As Boolean)
        For Each r As DataGridViewRow In _grillaOt.Rows
            If Not r.IsNewRow Then r.Cells(0).Value = marcar
        Next
    End Sub

    Private Sub btnVerOtDetalle_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _grillaOt.CurrentRow Is Nothing OrElse _grillaOt.CurrentRow.IsNewRow Then Exit Sub
        Dim numOt As String = Convert.ToString(_grillaOt.CurrentRow.Cells("colOtNum").Value).Trim()
        If String.IsNullOrEmpty(numOt) Then Exit Sub
        Dim maq As String = Convert.ToString(_grillaOt.CurrentRow.Cells("colOtMaq").Value).Trim()
        OT.VisualizarOtPorNumero(Me, numOt, maq)
    End Sub

    Private Sub SincronizarDecisionesDesdeUi()
        For i As Integer = 0 To Math.Min(_grillaCampos.RowCount, _decisionesCampos.Count) - 1
            Dim r = _grillaCampos.Rows(i)
            _decisionesCampos(i).Decision = Convert.ToString(r.Cells(4).Value)
            _decisionesCampos(i).ValorFinalElegido = Convert.ToString(r.Cells(5).Value)
        Next
        For Each r As DataGridViewRow In _grillaOt.Rows
            If r.Tag IsNot Nothing Then
                Dim idx As Integer = CInt(r.Tag)
                If idx >= 0 AndAlso idx < _ordenesAnalizadas.Count Then
                    _ordenesAnalizadas(idx).Incorporar = True.Equals(r.Cells(0).Value)
                End If
            End If
        Next
        For i As Integer = 0 To Math.Min(_grillaCategorias.RowCount, _categoriasAnalizadas.Count) - 1
            _categoriasAnalizadas(i).Incorporar = True.Equals(_grillaCategorias.Rows(i).Cells(0).Value)
        Next
    End Sub

    Private Sub ActualizarResumenFinalEtapaE()
        Dim prin As FusionPersonalService.PersonaCandidataInfo = Nothing
        Dim secs As List(Of FusionPersonalService.PersonaCandidataInfo) = Nothing
        Dim err As String = String.Empty
        If Not ObtenerSeleccionActual(prin, secs, err) Then
            _txtResumenFinal.Text = "Complete primero la selección y el análisis."
            Exit Sub
        End If
        SincronizarDecisionesDesdeUi()

        Dim sb As New StringBuilder()
        sb.AppendLine("RESUMEN DE CONSOLIDACIÓN PREVIA A EJECUCIÓN")
        sb.AppendLine("==========================================================")
        sb.AppendFormat("Registro Principal:  [{0}-{1}] {2} {3} (Usuario: {4}){5}", prin.RutNormalizado, prin.Dv, prin.Nombres, prin.ApPaterno, If(String.IsNullOrEmpty(prin.UsuarioCuenta), "-", prin.UsuarioCuenta), Environment.NewLine)
        sb.AppendFormat("Registros Secundarios ({0}):{1}", secs.Count, Environment.NewLine)
        For Each s In secs
            sb.AppendFormat("  • [{0}-{1}] {2} {3} (Usuario: {4}, OT: {5}){6}", s.RutNormalizado, s.Dv, s.Nombres, s.ApPaterno, If(String.IsNullOrEmpty(s.UsuarioCuenta), "-", s.UsuarioCuenta), s.CantOtDistinct, Environment.NewLine)
        Next
        sb.AppendLine()
        Dim otInc As Integer = _ordenesAnalizadas.FindAll(Function(o) o.Incorporar).Count
        Dim otDup As Integer = _ordenesAnalizadas.FindAll(Function(o) o.Incorporar AndAlso o.YaExisteEnPrincipal).Count
        sb.AppendFormat("Órdenes de trabajo seleccionadas: {0:N0} (de ellas {1:N0} compartidas se deduplicarán sin inflar KPIs){2}", otInc, otDup, Environment.NewLine)
        sb.AppendLine("Categorías seleccionadas:")
        Dim totRel As Integer = 0
        For Each c In _categoriasAnalizadas
            If c.Incorporar Then
                sb.AppendFormat("  [X] {0}: {1:N0} registro(s){2}", c.DescripcionCategoria, c.CantidadReal, Environment.NewLine)
                totRel += c.CantidadReal
            End If
        Next
        sb.AppendFormat("Total referencias involucradas: {0:N0}{1}", totRel, Environment.NewLine)
        sb.AppendFormat("Conflictos bloqueantes detectados: {0}{1}", _conflictosAnalizados.FindAll(Function(c) c.EsBloqueante).Count, Environment.NewLine)
        sb.AppendFormat("Cuentas de acceso: {0}{1}",
                        If(_opcCuentaConservarPrin.Checked, "Conservar principal y desactivar secundarias (sin copiar claves)",
                           If(_opcCuentaDesactSec.Checked, "Desactivar cuentas secundarias", "Sin cambios en cuentas")), Environment.NewLine)
        _txtResumenFinal.Text = sb.ToString()
    End Sub

    Private Sub btnEjecutarFusion_Click(ByVal sender As Object, ByVal e As EventArgs)
        If Not Usuario.TienePermisoModulo(Usuario.PermisoFusionPersonal) Then
            MessageBox.Show(Me, "No posee permisos para ejecutar la fusión.", "Seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim prin As FusionPersonalService.PersonaCandidataInfo = Nothing
        Dim secs As List(Of FusionPersonalService.PersonaCandidataInfo) = Nothing
        Dim err As String = String.Empty
        If Not ObtenerSeleccionActual(prin, secs, err) OrElse Not _analisisVigente Then
            MessageBox.Show(Me, "Ejecute el análisis de fusión desde el Paso 1 antes de confirmar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        SincronizarDecisionesDesdeUi()

        If _conflictosAnalizados.Exists(Function(c) c.EsBloqueante) Then
            MessageBox.Show(Me, "Existen conflictos BLOQUEANTES en la Etapa D (registros ya fusionados). Resuélvalos antes de continuar.", "Conflicto Bloqueante", MessageBoxButtons.OK, MessageBoxIcon.Error)
            _tabAsistente.SelectedTab = _tpEtapaD
            Exit Sub
        End If

        If _decisionesCampos.Exists(Function(d) String.Equals(d.Decision, "Revisar Manualmente", StringComparison.OrdinalIgnoreCase)) Then
            MessageBox.Show(Me, "En la Etapa A existen campos marcados como 'Revisar Manualmente'. Defina su valor o elija otra estrategia.", "Revisión Pendiente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            _tabAsistente.SelectedTab = _tpEtapaA
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(_txtMotivoFusion.Text) Then
            MessageBox.Show(Me, "Debe especificar el motivo de la fusión para dejar constancia en auditoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            _txtMotivoFusion.Focus()
            Exit Sub
        End If
        If Not _chkConfirmar.Checked Then
            MessageBox.Show(Me, "Debe marcar la casilla de confirmación explícita antes de aplicar la fusión.", "Confirmación Requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            _chkConfirmar.Focus()
            Exit Sub
        End If

        If MessageBox.Show(Me, "¿Confirma ejecutar transaccionalmente la fusión sobre la base de datos? Se generará respaldo de equivalencias reversible.", "Confirmar Fusión", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Exit Sub
        End If

        Dim req As New FusionPersonalService.SolicitudFusionPersonal() With {
            .RutPrincipalAlmacenado = prin.RutAlmacenado,
            .Motivo = _txtMotivoFusion.Text.Trim(),
            .DecisionesCampos = _decisionesCampos,
            .OrdenesSeleccionadas = _ordenesAnalizadas,
            .AccionCuentasUsuario = If(_opcCuentaConservarPrin.Checked,
                                       FusionPersonalService.OpcionCuentaUsuario.ConservarPrincipalYDesactivarSecundarias,
                                       If(_opcCuentaDesactSec.Checked,
                                          FusionPersonalService.OpcionCuentaUsuario.DesactivarTodasSecundarias,
                                          FusionPersonalService.OpcionCuentaUsuario.NoModificarCuentas))
        }
        For Each s In secs
            req.RutsSecundariosAlmacenados.Add(s.RutAlmacenado)
        Next
        For Each c In _categoriasAnalizadas
            If c.Incorporar Then req.CategoriasSeleccionadas.Add(c.CodigoCategoria)
        Next

        Me.Cursor = Cursors.WaitCursor
        Try
            Dim res = _svc.EjecutarFusionTransaccional(req)
            If res.Exito Then
                MessageBox.Show(Me, res.Mensaje, "Fusión Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information)
                _chkConfirmar.Checked = False
                _txtMotivoFusion.Clear()
                _rutPrincipalSel = String.Empty
                CargarCandidatosDesdeBd()
                RecargarHistorialLotes()
                _tabAsistente.SelectedTab = _tpHistorial
            Else
                MessageBox.Show(Me, res.Mensaje, "Fusión Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub RecargarHistorialLotes()
        _grillaHistorial.DataSource = _svc.ObtenerHistorialLotes()
        Utilitarios.AjustarColumnasGrilla(_grillaHistorial)
    End Sub

    Private Sub btnRevertirLote_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _grillaHistorial.CurrentRow Is Nothing OrElse _grillaHistorial.CurrentRow.IsNewRow Then
            MessageBox.Show(Me, "Seleccione un lote en estado APLICADA para revertir.", "Reversión", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim idLote As Integer = Utilitarios.SafeInt(_grillaHistorial.CurrentRow.Cells(0).Value, 0)
        Dim estado As String = Convert.ToString(_grillaHistorial.CurrentRow.Cells(4).Value).Trim()
        If Not String.Equals(estado, "APLICADA", StringComparison.OrdinalIgnoreCase) Then
            MessageBox.Show(Me, "El lote seleccionado ya se encuentra en estado '" & estado & "'.", "Reversión", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If MessageBox.Show(Me, String.Format("¿Está seguro de revertir íntegramente el Lote #{0}?", idLote), "Confirmar Reversión", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            Exit Sub
        End If
        Dim res = _svc.RevertirLoteFusion(idLote)
        MessageBox.Show(Me, res.Mensaje, If(res.Exito, "Reversión Exitosa", "Error en Reversión"), MessageBoxButtons.OK, If(res.Exito, MessageBoxIcon.Information, MessageBoxIcon.Warning))
        If res.Exito Then
            CargarCandidatosDesdeBd()
            RecargarHistorialLotes()
        End If
    End Sub

    Private Sub btnExportHistXlsx_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _grillaHistorial.RowCount = 0 Then
            MessageBox.Show(Me, "No hay lotes en el historial para exportar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Utilitarios.ExportarGrillaAExcelNativo(_grillaHistorial, "Historial_Fusion_Personal", "HISTORIAL DE FUSIÓN DE PERSONAL Y USUARIOS", String.Format("Lotes registrados: {0:N0}", _grillaHistorial.RowCount))
    End Sub

    Private Sub btnExportHistPdf_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _grillaHistorial.RowCount = 0 Then
            MessageBox.Show(Me, "No hay lotes en el historial para exportar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Dim rutaPdf As String = Utilitarios.SolicitarRutaGuardadoPdf("Historial_Fusion_Personal")
        If String.IsNullOrEmpty(rutaPdf) Then Exit Sub
        Dim kpis As New List(Of KeyValuePair(Of String, String)) From {
            New KeyValuePair(Of String, String)("Lotes Registrados", _grillaHistorial.RowCount.ToString("N0"))
        }
        If ExportadorPdfCorporativo.ExportarGrillaAPdfCorporativo(_grillaHistorial, rutaPdf, "HISTORIAL DE FUSIÓN DE PERSONAL Y USUARIOS", "Auditoría y Trazabilidad de Consolidaciones", True, kpis) Then
            If MessageBox.Show(Me, "Archivo PDF generado exitosamente en:" & Environment.NewLine & rutaPdf & Environment.NewLine & Environment.NewLine & "¿Desea abrir el documento PDF ahora?", "Exportación PDF Exitosa", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                Utilitarios.AbrirDocumento(rutaPdf)
            End If
        Else
            MessageBox.Show(Me, "No fue posible generar el archivo PDF del historial.", "Exportar PDF", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub tabAsistente_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)
        If _tabAsistente.SelectedTab Is _tpEtapaE Then
            ActualizarResumenFinalEtapaE()
        End If
        ActualizarNavegacion()
    End Sub

    Private Sub btnAnterior_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _tabAsistente.SelectedIndex > 0 Then
            _tabAsistente.SelectedIndex -= 1
        End If
    End Sub

    Private Sub btnSiguiente_Click(ByVal sender As Object, ByVal e As EventArgs)
        If _tabAsistente.SelectedIndex = 0 Then
            EjecutarAnalisisYAvanzar()
        ElseIf _tabAsistente.SelectedIndex < _tabAsistente.TabCount - 1 Then
            _tabAsistente.SelectedIndex += 1
        End If
    End Sub

    Private Sub ActualizarNavegacion()
        Dim idx As Integer = _tabAsistente.SelectedIndex
        _btnAnterior.Enabled = (idx > 0)
        _btnSiguiente.Enabled = (idx < _tabAsistente.TabCount - 2)
        Dim nombres() As String = {"Selección y Registro Principal", "Etapa A — Datos Personales", "Etapa B — Órdenes de Trabajo", "Etapa C — Datos Asociados", "Etapa D — Conflictos y Cuentas", "Etapa E — Resumen y Confirmación", "Historial de Lotes y Reversión"}
        If idx >= 0 AndAlso idx < nombres.Length Then
            _lblPaso.Text = String.Format("Paso {0} de 6 — {1}", Math.Min(idx + 1, 6), nombres(idx))
        End If
    End Sub
End Class
