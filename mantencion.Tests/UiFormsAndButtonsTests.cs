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
                                        // Allow AutoSize labels intentionally adjacent to controls only if zero text collision, otherwise flag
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
                            if (clipW || clipH || noIcon || leadTrail)
                                issues.Add($"{ft.Name}.{btn.Name} ('{txt}'): {btn.Width}x{btn.Height} vs pref {pref.Width}x{pref.Height} img={hasImg} clipW={clipW} clipH={clipH} noIcon={noIcon} spaces={leadTrail}");
                        }
                    }

                    Assert.True(totalButtons >= 130, $"Expected >=130 buttons, got {totalButtons}");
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
                    using (var logFrm = new mantencion.Login())
                    {
                        logFrm.StartPosition = FormStartPosition.Manual;
                        logFrm.Location = new Point(-4000, -4000);
                        logFrm.Show();
                        Application.DoEvents();
                        Assert.Empty(logFrm.Controls.Find("cmbEntornoDestino", true));
                        Assert.Empty(logFrm.Controls.Find("btnConfigServidor", true));
                        Assert.Empty(logFrm.Controls.Find("lblDestinoConexion", true));
                        Assert.Single(logFrm.Controls.Find("User", true));
                        Assert.Single(logFrm.Controls.Find("Password", true));
                        logFrm.Close();
                    }

                    using (var ac = new mantencion.FrmAcercaDe())
                    {
                        ac.StartPosition = FormStartPosition.Manual;
                        ac.Location = new Point(-4000, -4000);
                        ac.Show();
                        Application.DoEvents();
                        string expectedVer = mantencion.Utilitarios.ObtenerVersionAplicacion();
                        Assert.Equal("v" + expectedVer, ac.Controls.Find("lblValorVersion", true)[0].Text);
                        Assert.Contains("11.0", ac.Controls.Find("lblValorCompilacion", true)[0].Text);
                        ac.Close();
                    }

                    using (var ini = new mantencion.Inicio())
                    {
                        ini.StartPosition = FormStartPosition.Manual;
                        ini.Location = new Point(-4000, -4000);
                        ini.Show();
                        Application.DoEvents();
                        string expectedVer = mantencion.Utilitarios.ObtenerVersionAplicacion();
                        Assert.Equal($"Versión {expectedVer} (.NET 11)", ini.Controls.Find("Version", true)[0].Text);
                        ini.Close();
                    }

                    using (var p = new mantencion.principal())
                    {
                        p.StartPosition = FormStartPosition.Manual;
                        p.Location = new Point(-4000, -4000);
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

                using var gForm = new mantencion.FrmCartaGantt();
                gForm.StartPosition = FormStartPosition.Manual;
                gForm.Location = new Point(-4000, -4000);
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
    }
}
