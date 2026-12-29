using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using Xunit;

namespace mantencion.Tests
{
    [Collection("SerialWinForms")]
    public class UiFormsAndButtonsTests
    {
        [Fact]
        public void All40Forms_HaveNoClippedButtonsOrDeadOverlaysOffline()
        {
            string repoRoot = TestHelpers.FindRepoRoot();
            string prevConn = TestHelpers.GetCachedConnString();
            TestHelpers.RunInSta(() =>
            {
                try
                {
                    mantencion.Usuario.LimpiarSesion();
                    mantencion.Usuario.UsuarioAutenticado = true;
                    mantencion.Usuario.EsAdministrador = true;

                    var asm = typeof(mantencion.principal).Assembly;
                    var formTypes = asm.GetTypes()
                        .Where(t => typeof(Form).IsAssignableFrom(t) && !t.IsAbstract)
                        .OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    Assert.Equal(42, formTypes.Count);
                    Assert.All(formTypes, f => Assert.NotEqual("FrmInfOtCR", f.Name, StringComparer.OrdinalIgnoreCase));

                    string[] mdiFormNames = {
                        "frm_OT", "FrmPersonal", "FrmPlantas", "FrmSeccion", "FrmMp",
                        "FrmAdminUsuarios", "FrmInfOT", "FrmAdminTareasNodo", "FrmResumenes",
                        "FrmInfMantPrev", "FrmInfMantPrevCiclosMaq", "FrmAdminAuditoria",
                        "FrmCargo", "FrmCalendarioTurno", "FrmAdminNodos", "FrmDatosTecnicos",
                        "FrmDatosTecnicosNodo", "FrmFusionPersonal"
                    };
                    var mdiSet = new HashSet<string>(mdiFormNames, StringComparer.OrdinalIgnoreCase);

                    int totalButtons = 0;
                    var issues = new List<string>();
                    string[] allowEmptyOffline = {
                        "btnGestionPerfiles", "btnAgrDatosTecnicos", "btnEliminarDatoTecnico",
                        "btnAgrFila", "btnDelFila", "btn_agr_tareas", "btn_Limpiar_tabla",
                        "btn_buscar_personal_mp", "btnAgrfilaOt", "btnDelFilaOt", "btn_buscar_per",
                        "btn_limpiar", "btnAgrTareas",
                        // Botones inicializados con texto completo durante Load() en modo conectado:
                        "btnSalirUser", "btnLimpiarUser", "btnDelUsuario", "btnActUsuario", "btnIngUsuario",
                        "btn_buscar_tarea", "btnSalir", "btnElimTarea", "btnGuardar",
                        "btn_guardar_turno", "btn_salir_turnos", "btn_agregar_personal",
                        "btnBuscarDatos", "btnNuevoDato", "btnLimpiar",
                        "btnBuscarDatoTecnico", "btnGuardarDatos", "btnLimpiarDatos", "btnExportarExcel", "btnExportarPdf", "btnSalirDatos",
                        "btnBuscarMp", "btnExpExcel", "btnExpPdf", "btnGantt", "btn_Limpiar", "btnSalirInfMp",
                        "btnBuscarCiclos", "btnExpListado", "btnExpPdfListado", "btnExpGantt",
                        "btnBuscarOt", "btnExcExcel", "btnPdf", "btnSalirInfOt"
                    };
                    var emptyOfflineSet = new HashSet<string>(allowEmptyOffline, StringComparer.OrdinalIgnoreCase);

                    foreach (Type ft in formTypes)
                    {
                        ConstructorInfo ctor = ft.GetConstructor(Type.EmptyTypes);
                        if (ctor == null) continue;
                        using var frm = (Form)ctor.Invoke(null);
                        mantencion.Utilitarios.AplicarTemaModerno(frm);
                        frm.CreateControl();
                        frm.PerformLayout();

                        if (mdiSet.Contains(ft.Name) && frm.WindowState != FormWindowState.Normal)
                        {
                            issues.Add($"{ft.Name}: default WindowState={frm.WindowState}, expected Normal");
                        }

                        if (ft.Name == "FrmDetalleOtEstado" && frm.Text != "Detalle OT por Estado")
                        {
                            issues.Add($"FrmDetalleOtEstado.Text expected 'Detalle OT por Estado', got '{frm.Text}'");
                        }

                        if (ft.Name == "FrmDetalleOt")
                        {
                            foreach (Label lbl in TestHelpers.AllControls(frm).OfType<Label>())
                            {
                                if (Regex.IsMatch(lbl.Text ?? "", @"^Label\d+$"))
                                    issues.Add($"FrmDetalleOt.{lbl.Name} still has design placeholder '{lbl.Text}'");
                            }
                        }

                        foreach (Control container in new Control[] { frm }.Concat(TestHelpers.AllControls(frm).Where(c => c is GroupBox || c is Panel)))
                        {
                            var leaves = container.Controls.Cast<Control>()
                                .Where(c => c.Visible && (c is Button || c is CheckBox || c is RadioButton || c is DateTimePicker || c is ComboBox || c is TextBox || c is Label))
                                .ToList();
                            for (int i = 0; i < leaves.Count; i++)
                            {
                                Rectangle r1 = leaves[i].Bounds;
                                for (int j = i + 1; j < leaves.Count; j++)
                                {
                                    Rectangle r2 = leaves[j].Bounds;
                                    Rectangle inter = Rectangle.Intersect(r1, r2);
                                    if (inter.Width > 4 && inter.Height > 4)
                                    {
                                        if (leaves[i] is Button || leaves[j] is Button)
                                            issues.Add($"{ft.Name}.{container.Name} button overlap: {leaves[i].Name} ({r1}) <-> {leaves[j].Name} ({r2})");
                                    }
                                }
                            }
                        }

                        foreach (Button btn in TestHelpers.AllControls(frm).OfType<Button>())
                        {
                            totalButtons++;
                            string txt = btn.Text ?? "";
                            Size pref = btn.GetPreferredSize(Size.Empty);
                            bool hasImg = btn.Image != null;
                            bool clipW = txt.Trim().Length > 0 && btn.Width < pref.Width;
                            bool clipH = txt.Trim().Length > 0 && btn.Height < pref.Height;
                            bool noIcon = txt.Trim().Length > 3 && !hasImg;
                            bool leadTrail = txt != txt.Trim();
                            bool missingText = string.IsNullOrWhiteSpace(txt) && !emptyOfflineSet.Contains(btn.Name);
                            if (clipW || clipH || noIcon || leadTrail || missingText)
                                issues.Add($"{ft.Name}.{btn.Name} ('{txt}'): {btn.Width}x{btn.Height} vs pref {pref.Width}x{pref.Height} img={hasImg} clipW={clipW} clipH={clipH} noIcon={noIcon} spaces={leadTrail} missingText={missingText}");
                        }
                    }

                    Assert.True(totalButtons >= 150, $"Expected >=150 buttons, got {totalButtons}");
                    Assert.True(issues.Count == 0, "UI issues:\n" + string.Join("\n", issues));

                    string cfgSrc = File.ReadAllText(Path.Combine(repoRoot, @"mantencion\forms\FrmConfiguracionServidor.vb"));
                    Assert.DoesNotContain("SrvMagicInfo", cfgSrc, StringComparison.OrdinalIgnoreCase);
                    Assert.DoesNotContain("mantencion_debug", cfgSrc, StringComparison.OrdinalIgnoreCase);
                }
                finally
                {
                    mantencion.Usuario.LimpiarSesion();
                    TestHelpers.SetMemoryConnString(prevConn);
                }
            });
        }

        [Fact]
        public void LoginAndShell_RenderCleanlyAndEnforceRoleMenus()
        {
            TestHelpers.RunInSta(() =>
            {
                try
                {
                    mantencion.Usuario.LimpiarSesion();
                    using (var logFrm = TestHelpers.PrepareOffscreen(new mantencion.Login()))
                    {
                        logFrm.Show();
                        Application.DoEvents();
                        Assert.Empty(logFrm.Controls.Find("cmbEntornoDestino", true));
                        Assert.Empty(logFrm.Controls.Find("btnConfigServidor", true));
                        Assert.Empty(logFrm.Controls.Find("lblDestinoConexion", true));
                        Assert.Single(logFrm.Controls.Find("User", true));
                        Assert.Single(logFrm.Controls.Find("Password", true));
                        logFrm.Close();
                    }

                    using (var ac = TestHelpers.PrepareOffscreen(new mantencion.FrmAcercaDe()))
                    {
                        ac.Show();
                        Application.DoEvents();
                        string expectedVer = mantencion.Utilitarios.ObtenerVersionAplicacion();
                        Assert.Equal("v" + expectedVer, ac.Controls.Find("lblValorVersion", true)[0].Text);
                        Assert.Contains("11.0", ac.Controls.Find("lblValorCompilacion", true)[0].Text);
                        ac.Close();
                    }

                    using (var ini = TestHelpers.PrepareOffscreen(new mantencion.Inicio()))
                    {
                        ini.Show();
                        Application.DoEvents();
                        string expectedVer = mantencion.Utilitarios.ObtenerVersionAplicacion();
                        Assert.Equal($"Versión {expectedVer} (.NET 11)", ini.Controls.Find("Version", true)[0].Text);
                        ini.Close();
                    }

                    using (var p = TestHelpers.PrepareOffscreen(new mantencion.principal(), new Size(1280, 760)))
                    {
                        mantencion.Usuario.UsuarioAutenticado = true;
                        mantencion.Usuario.EsAdministrador = true;
                        p.Show();
                        Application.DoEvents();

                        var mnuCfg = p.MainMenuStrip.Items.Find("ConfigurarServidorToolStripMenuItem", true).FirstOrDefault();
                        var mnuAcerca = p.MainMenuStrip.Items.Find("AcercaDeToolStripMenuItem", true).FirstOrDefault();
                        Assert.NotNull(mnuCfg);
                        Assert.True(mnuCfg.Available && mnuCfg.Enabled);
                        Assert.NotNull(mnuAcerca);
                        Assert.True(mnuAcerca.Visible);

                        StatusStrip ss = p.Controls.OfType<StatusStrip>().FirstOrDefault();
                        Assert.NotNull(ss);
                        Assert.Contains(ss.Items.Cast<ToolStripItem>(), i => i.Text.Contains("v" + mantencion.Utilitarios.ObtenerVersionAplicacion()));

                        mantencion.Usuario.EsAdministrador = false;
                        p.ActualizarPermisosMenuAdministrador();
                        Assert.False(mnuCfg.Available || mnuCfg.Enabled);
                        Assert.True(mnuAcerca.Visible);
                        p.Close();
                    }
                }
                finally
                {
                    mantencion.Usuario.LimpiarSesion();
                }
            });
        }

        [Fact]
        public void CartaGantt_ColorOnly_SortSync_MultiYearStress_AndLandscapePdf()
        {
            TestHelpers.RunInSta(() =>
            {
                mantencion.Usuario.LimpiarSesion();
                mantencion.Usuario.UsuarioAutenticado = true;
                mantencion.Usuario.PermisoInformes = true;
                try
                {
                    var regs = new List<mantencion.FrmCartaGantt.RegistroCicloGantt>
                {
                    new mantencion.FrmCartaGantt.RegistroCicloGantt
                    {
                        IdMant = 10, IdCiclo = 2, IdNodo = 2558, Seccion = "SELLADO",
                        ItemMaquina = "ZETA", Estado = "Pendiente", Observacion = "OBS Z",
                        FechaInicio = new DateTime(2023, 1, 1, 8, 0, 0), FechaTermino = new DateTime(2023, 1, 1, 12, 0, 0), Duracion = 4
                    },
                    new mantencion.FrmCartaGantt.RegistroCicloGantt
                    {
                        IdMant = 5, IdCiclo = 1, IdNodo = 2558, Seccion = "SELLADO",
                        ItemMaquina = "ALFA", Estado = "Terminado", Observacion = "OBS A",
                        FechaInicio = new DateTime(2026, 1, 10, 8, 0, 0), FechaTermino = new DateTime(2026, 1, 10, 12, 0, 0), Duracion = 3
                    }
                };

                using var gForm = TestHelpers.PrepareOffscreen(new mantencion.FrmCartaGantt());
                gForm.EstablecerDatosGantt(regs, 2558, consultarTareasEnBd: false);
                gForm.Show();
                Application.DoEvents();

                var dgvInfo = (DataGridView)gForm.Controls.Find("grillaInfoGantt", true)[0];
                var dgvGraf = (DataGridView)gForm.Controls.Find("grillaGraficoGantt", true)[0];
                Assert.True(dgvGraf.Columns.Count >= 1000, $"Expected >=1000 daily cols, got {dgvGraf.Columns.Count}");

                foreach (DataGridViewRow r in dgvGraf.Rows)
                {
                    foreach (DataGridViewCell cell in r.Cells)
                    {
                        Assert.True(cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()));
                    }
                }

                dgvInfo.Sort(dgvInfo.Columns["item"], ListSortDirection.Ascending);
                Application.DoEvents();
                var tagInf0 = dgvInfo.Rows[0].Tag as mantencion.FrmCartaGantt.RegistroCicloGantt;
                var tagGraf0 = dgvGraf.Rows[0].Tag as mantencion.FrmCartaGantt.RegistroCicloGantt;
                Assert.NotNull(tagInf0);
                Assert.Same(tagInf0, tagGraf0);
                Assert.Equal("ALFA", tagInf0.ItemMaquina);

                string pdfOut = Path.Combine(Path.GetTempPath(), $"gantt_unit_{Guid.NewGuid():N}.pdf");
                try
                {
                    bool pdfOk = mantencion.Utilitarios.ExportarGrillaAPdf(dgvInfo, pdfOut, "Prueba Carta Gantt", "Subtitulo");
                    Assert.True(pdfOk && File.Exists(pdfOut));
                    using var reader = new PdfReader(pdfOut);
                    var rect = reader.GetPageSizeWithRotation(1);
                    Assert.True(reader.NumberOfPages >= 1 && rect.Width > rect.Height);
                }
                finally
                {
                    if (File.Exists(pdfOut)) File.Delete(pdfOut);
                    gForm.Close();
                }
                }
                finally
                {
                    mantencion.Usuario.LimpiarSesion();
                }
            });
        }

        [Fact]
        public void TreeViewModerno_Op1SinBadge_HitTestAlignmentAndHierarchyRender()
        {
            TestHelpers.RunInSta(() =>
            {
                using var frm = TestHelpers.PrepareOffscreen(new Form(), new Size(260, 420));
                var tvChk = new TreeView { CheckBoxes = true, Dock = DockStyle.Left, Width = 220 };
                frm.Controls.Add(tvChk);

                var r0 = new TreeNode("Cambiaso Hnos. S.A.C.") { Name = "1" };
                var r1a = new TreeNode("CASA MATRIZ") { Name = "2094" };
                var r1b = new TreeNode("PLANTA PE") { Name = "2" };
                var r2 = new TreeNode("SELLADO") { Name = "6" };
                var r3 = new TreeNode("AMUTEC 6 (132)") { Name = "2855" };
                var r4 = new TreeNode("MORDAZA SELLADO") { Name = "4102" };
                r3.Nodes.Add(r4);
                r2.Nodes.Add(r3);
                r1b.Nodes.Add(r2);
                r0.Nodes.Add(r1a);
                r0.Nodes.Add(r1b);
                tvChk.Nodes.Add(r0);

                mantencion.Utilitarios.AplicarTemaModerno(frm);
                frm.Show();
                r0.Expand();
                r1b.Expand();
                r2.Expand();
                r3.Expand();
                r1b.Checked = true;
                r2.Checked = true;
                tvChk.SelectedNode = r3;
                Application.DoEvents();

                Assert.Equal(TreeViewDrawMode.OwnerDrawAll, tvChk.DrawMode);
                Assert.False(tvChk.ShowLines);
                Assert.Equal(26, tvChk.ItemHeight);
                Assert.Equal(15, tvChk.Indent);

                // Validar que chevron y checkbox dibujados coincidan exactamente con el HitTest nativo de WinForms
                var geomR1b = mantencion.TreeViewModernoRenderer.ObtenerGeometriaNodo(tvChk, r1b);
                var htChev = tvChk.HitTest(geomR1b.ChevRect.X + geomR1b.ChevRect.Width / 2, geomR1b.ChevRect.Y + geomR1b.ChevRect.Height / 2);
                var htChk = tvChk.HitTest(geomR1b.ChkRect.X + geomR1b.ChkRect.Width / 2, geomR1b.ChkRect.Y + geomR1b.ChkRect.Height / 2);
                Assert.Equal(TreeViewHitTestLocations.PlusMinus, htChev.Location);
                Assert.Equal(TreeViewHitTestLocations.StateImage, htChk.Location);

                // También validar sin CheckBoxes (arbol3/arbol1/arbol4/arbol6/arbol9)
                using var frmNoChk = TestHelpers.PrepareOffscreen(new Form(), new Size(260, 260));
                var tvNoChk = new TreeView { CheckBoxes = false, Dock = DockStyle.Left, Width = 220 };
                frmNoChk.Controls.Add(tvNoChk);
                var rn0 = new TreeNode("Cambiaso Hnos. S.A.C.");
                var rn1 = new TreeNode("PLANTA PE");
                rn0.Nodes.Add(rn1);
                tvNoChk.Nodes.Add(rn0);
                mantencion.Utilitarios.AplicarTemaModerno(frmNoChk);
                frmNoChk.Show();
                rn0.Expand();
                Application.DoEvents();
                var geomRn0 = mantencion.TreeViewModernoRenderer.ObtenerGeometriaNodo(tvNoChk, rn0);
                var htChevNoChk = tvNoChk.HitTest(geomRn0.ChevRect.X + geomRn0.ChevRect.Width / 2, geomRn0.ChevRect.Y + geomRn0.ChevRect.Height / 2);
                Assert.Equal(TreeViewHitTestLocations.PlusMinus, htChevNoChk.Location);

                // Renderizado real a PNG temporal y validación cromática de Selección (#025E87) y Check (#E3F5F8)
                using var bmp = new Bitmap(tvChk.Width, tvChk.Height);
                tvChk.DrawToBitmap(bmp, new Rectangle(0, 0, tvChk.Width, tvChk.Height));
                var geomSel = mantencion.TreeViewModernoRenderer.ObtenerGeometriaNodo(tvChk, r3);
                Color selBgSample = bmp.GetPixel(geomSel.PillRect.Right - 10, geomSel.PillRect.Y + 5);
                Assert.Equal(mantencion.Utilitarios.ColorPrimario.ToArgb(), selBgSample.ToArgb());
                Color chkBgSample = bmp.GetPixel(geomR1b.PillRect.Right - 10, geomR1b.PillRect.Y + 5);
                Assert.Equal(Color.FromArgb(227, 245, 248).ToArgb(), chkBgSample.ToArgb());

                string previewPath = Path.Combine(Path.GetTempPath(), $"tree_op1_sin_badge_{Guid.NewGuid():N}.png");
                try
                {
                    bmp.Save(previewPath, System.Drawing.Imaging.ImageFormat.Png);
                    Assert.True(File.Exists(previewPath) && new FileInfo(previewPath).Length > 0);
                }
                finally
                {
                    try { if (File.Exists(previewPath)) File.Delete(previewPath); } catch { }
                    frmNoChk.Close();
                    frm.Close();
                }
            });
        }
    }
}
