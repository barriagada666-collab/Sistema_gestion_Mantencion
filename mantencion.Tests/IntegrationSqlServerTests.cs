using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Xunit;

namespace mantencion.Tests
{
    [Collection("SerialWinForms")]
    [Trait("Category", "RequiresSqlServer")]
    public class IntegrationSqlServerTests
    {
        [Fact]
        public void EndToEnd_LiveSqlServer_Performance_Crud_Mdi_ContextMenus_ZeroErrorLogs()
        {
            string prevConn = TestHelpers.GetCachedConnString();
            string logPath = mantencion.RegistroErrores.ObtenerRutaLogActual();
            long logBefore = File.Exists(logPath) ? new FileInfo(logPath).Length : 0;

            TestHelpers.RunInSta(() =>
            {
                try
                {
                    TestHelpers.SetMemoryConnString(TestHelpers.DebugConn);

                    // 1. Live SQL Server & TreeView & Summary Queries Benchmark
                    var probe = mantencion.Conexion.ProbarConexion(TestHelpers.DebugConn);
                    Assert.True(probe.Exito, probe.Mensaje);

                    var nodo = new mantencion.Nodo();
                    var rootCold = new TreeNode("Cambiaso") { Name = "1" };
                    var sw = Stopwatch.StartNew();
                    nodo.CRG_NODO_HIJO(ref rootCold);
                    sw.Stop();
                    long coldMs = sw.ElapsedMilliseconds;
                    Assert.True(rootCold.Nodes.Count > 0);
                    Assert.True(coldMs < 3000, $"Cold tree load exceeded budget: {coldMs} ms");

                    var rootWarm = new TreeNode("Cambiaso") { Name = "1" };
                    sw.Restart();
                    nodo.CRG_NODO_HIJO(ref rootWarm);
                    sw.Stop();
                    Assert.True(rootWarm.Nodes.Count > 0 && sw.ElapsedMilliseconds <= coldMs + 200);

                    sw.Restart();
                    for (int i = 0; i < 10; i++)
                    {
                        using DataSet ds = nodo.CRG_NODOS_DST();
                        Assert.True(ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 100);
                    }
                    sw.Stop();
                    Assert.True(sw.ElapsedMilliseconds < 4000, $"10x CRG_NODOS_DST too slow: {sw.ElapsedMilliseconds} ms");

                    var ot = new mantencion.OT();
                    sw.Restart();
                    using (var dtInfOtBox = new DataTable())
                    {
                        DataTable dtInfOt = dtInfOtBox;
                        ot.infOtConNodos("1", new DateTime(2025, 1, 1), new DateTime(2026, 12, 1), ref dtInfOt);
                        sw.Stop();
                        Assert.True(dtInfOt.Rows.Count > 0);
                        Assert.True(sw.ElapsedMilliseconds < 5000, $"OT.infOtConNodos exceeded budget: {sw.ElapsedMilliseconds} ms");
                    }

                    for (int opc = 1; opc <= 6; opc++)
                    {
                        using var dsResBox = new DataSet();
                        DataSet dsRes = dsResBox;
                        ot.CrgDetalleResumenOt("", new DateTime(2025, 1, 1), new DateTime(2026, 12, 1), opc, "", "", DateTime.Today, "", "1", ref dsRes);
                        Assert.NotNull(dsRes);
                    }

                    // 2. Personal CRUD + DV='K' + Int32 overflow + Batch ops + Rollback
                    mantencion.Usuario.LimpiarSesion();
                    mantencion.Usuario.UsuarioAutenticado = true;
                    mantencion.Usuario.PermisoPersonal = true;
                    mantencion.Usuario.NombreUsuarioActual = "QA_XUNIT";

                    var per = new mantencion.Personal();
                    DataTable dtInit = per.CrgPersonalCompleto();
                    int initialCount = dtInit.Rows.Count;
                    Assert.True(initialCount > 50);

                    int planta1 = dtInit.AsEnumerable().Where(r => r["idcentro"] != DBNull.Value).Select(r => Convert.ToInt32(r["idcentro"])).Distinct().OrderBy(x => x).First();
                    int planta2 = dtInit.AsEnumerable().Where(r => r["idcentro"] != DBNull.Value).Select(r => Convert.ToInt32(r["idcentro"])).Distinct().OrderBy(x => x).Last();
                    int sec1 = dtInit.AsEnumerable().Where(r => r["idseccion"] != DBNull.Value).Select(r => Convert.ToInt32(r["idseccion"])).Distinct().OrderBy(x => x).First();
                    int cargo1 = dtInit.AsEnumerable().Where(r => r["idcargo"] != DBNull.Value).Select(r => Convert.ToInt32(r["idcargo"])).Distinct().OrderBy(x => x).First();
                    string rutProtegido = dtInit.AsEnumerable()
                        .Where(r => string.Equals(Convert.ToString(r["Usuario"])?.Trim(), "Sí", StringComparison.OrdinalIgnoreCase))
                        .Select(r => Convert.ToString(r["RUT"]).Trim())
                        .First();

                    string[] qaRuts = { "99000109", "99000110", "99000111" };
                    string[] dvs = { "K", "3", "1" };

                    void CleanupQaRuts()
                    {
                        using var cnx = new SqlConnection(TestHelpers.DebugConn);
                        cnx.Open();
                        foreach (string r in qaRuts)
                        {
                            using var cmd = new SqlCommand("DELETE FROM personal WHERE rut=@r", cnx);
                            cmd.Parameters.AddWithValue("@r", r);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    CleanupQaRuts();
                    try
                    {
                        int codResp = -1;
                        string resp = "";
                        string dvK = "K";
                        per.IngPersonal("99000109", ref dvK, "9999999999", "QA", "TEST", "DEMO", "QAX1",
                            new DateTime(1990, 1, 1), "0", "qa@demo.cl", planta1.ToString(), sec1.ToString(), cargo1.ToString(),
                            "QA_XUNIT", true, "Demo", DateTime.Today, "0", ref codResp, ref resp);
                        Assert.Equal(0, codResp);

                        for (int i = 0; i < 3; i++)
                        {
                            string dvCur = dvs[i];
                            per.IngPersonal(qaRuts[i], ref dvCur, (99010 + i).ToString(), "QA " + i, "TEST", "DEMO", "QAX_" + i,
                                new DateTime(1990, 1, 1), "0", "qa@demo.cl", planta1.ToString(), sec1.ToString(), cargo1.ToString(),
                                "QA_XUNIT", true, "Demo", DateTime.Today, "0", ref codResp, ref resp);
                            Assert.Equal(1, codResp);
                        }

                        string dvUpd = "K";
                        per.UpdPersonal("99000109", ref dvUpd, "99010", "QA EDIT K", "TEST", "DEMO", "QAX_0",
                            new DateTime(1990, 1, 1), "0", "qa@demo.cl", planta2.ToString(), sec1.ToString(), cargo1.ToString(),
                            "QA_XUNIT", true, "Demo", DateTime.Today, "0", ref codResp, ref resp);
                        Assert.Equal(1, codResp);

                        per.DelPersonal(rutProtegido, "QA_XUNIT", ref codResp, ref resp);
                        Assert.Equal(0, codResp);

                        int af = 0;
                        Assert.True(per.ActualizarEstadoLote(qaRuts, false, "QA_XUNIT", ref af, ref resp) && af == 3);
                        Assert.True(per.ActualizarEstadoLote(qaRuts, true, "QA_XUNIT", ref af, ref resp) && af == 3);
                        Assert.True(per.ReasignarLaboralLote(qaRuts, planta2, sec1, cargo1, "QA_XUNIT", ref af, ref resp) && af == 3);

                        int elim = 0;
                        var omitidos = new List<string>();
                        Assert.True(per.EliminarPersonalLote(new[] { "99000109", "99000110", "99000111", rutProtegido }, "QA_XUNIT", ref elim, ref omitidos, ref resp));
                        Assert.Equal(3, elim);
                        Assert.Single(omitidos);
                        Assert.Equal(initialCount, per.CrgPersonalCompleto().Rows.Count);
                    }
                    finally
                    {
                        CleanupQaRuts();
                    }

                    // 3. DateTimePickers [Ayer..Hoy], Lazy TreeView, MDI context menu Ver/Editar OT & 6 FrmDetalleOt*
                    mantencion.Usuario.LimpiarSesion();
                    mantencion.Usuario.UsuarioAutenticado = true;
                    mantencion.Usuario.EsAdministrador = true;
                    mantencion.Usuario.NombreUsuarioActual = "QA_XUNIT";

                    DateTime expectedStart = DateTime.Today.AddDays(-1);
                    DateTime expectedEnd = DateTime.Today;
                    foreach (var spec in new (Func<Form> ctor, string startName, string endName, DateTime expIni)[] {
                        (() => new mantencion.FrmInfOT(), "fecha_ini_inf_ot", "fecha_fin_inf_ot", expectedStart),
                        (() => new mantencion.FrmInfMantPrev(), "f_ini_inf_mp", "f_fin_inf_mp", expectedStart),
                        (() => new mantencion.FrmInfMantPrevCiclosMaq(), "fecha_ini_inf_mp", "fecha_fin_inf_mp", expectedStart),
                        (() => new mantencion.FrmResumenes(), "fecha_ini_resumen", "fecha_fin_resumen", DateTime.Today.AddDays(-30)),
                        (() => new mantencion.FrmAdminAuditoria(), "fecha_ini_aud", "fecha_fin_aud", expectedStart),
                        (() => new mantencion.FrmCalendarioTurno(), "fecha_desde", "fecha_hasta", expectedStart)
                    })
                    {
                        using Form f = TestHelpers.PrepareOffscreen(spec.ctor());
                        f.Show();
                        Application.DoEvents();
                        var d1 = (DateTimePicker)f.Controls.Find(spec.startName, true)[0];
                        var d2 = (DateTimePicker)f.Controls.Find(spec.endName, true)[0];
                        Assert.Equal(spec.expIni, d1.Value.Date);
                        Assert.Equal(expectedEnd, d2.Value.Date);
                        f.Close();
                    }

                    // Lazy TreeView <500 nodes + AMUTEC search
                    using (var fOt = TestHelpers.PrepareOffscreen(new mantencion.FrmInfOT()))
                    {
                        fOt.Show();
                        Application.DoEvents();
                        var tv = (TreeView)fOt.Controls.Find("arbol5", true)[0];
                        int initCnt = TestHelpers.CountTreeNodes(tv.Nodes);
                        Assert.InRange(initCnt, 6, 499);
                        var txt = (TextBox)fOt.Controls.Find("txtBuscarNodo5", true)[0];
                        txt.Text = "AMUTEC";
                        Application.DoEvents();
                        Assert.NotNull(tv.SelectedNode);
                        Assert.Contains("AMUTEC", tv.SelectedNode.Text, StringComparison.OrdinalIgnoreCase);
                        fOt.Close();
                    }

                    // Right-click ContextMenu + FrmDetalleOt* unified helper
                    string numOtReal;
                    using (var c = new SqlConnection(TestHelpers.DebugConn))
                    {
                        c.Open();
                        using var cmd = new SqlCommand("SELECT TOP 1 CONVERT(varchar(20), num_ot) FROM orden_trabajo ORDER BY num_ot DESC", c);
                        numOtReal = Convert.ToString(cmd.ExecuteScalar())?.Trim() ?? "";
                    }
                    Assert.False(string.IsNullOrEmpty(numOtReal));

                    object myForms = typeof(mantencion.FrmInfOT).Assembly
                        .GetType("mantencion.My.MyProject", true)
                        .GetProperty("Forms", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
                        .GetValue(null);
                    var pMdi = (mantencion.principal)myForms.GetType().GetProperty("principal").GetValue(myForms);
                    var infOt = (mantencion.FrmInfOT)myForms.GetType().GetProperty("FrmInfOT").GetValue(myForms);
                    var frmOt = (mantencion.frm_OT)myForms.GetType().GetProperty("frm_OT").GetValue(myForms);

                    mantencion.Usuario.EsAdministrador = false;
                    mantencion.Usuario.PermisoInformes = true;
                    mantencion.Usuario.PermisoModificarOt = false;
                    mantencion.Usuario.PermisoEliminarOt = false;

                    TestHelpers.PrepareOffscreen(pMdi, new Size(1280, 760));
                    pMdi.Show();
                    pMdi.AbrirAmbienteMdi(infOt);
                    Application.DoEvents();

                    var grilla = (DataGridView)infOt.Controls.Find("grillaInfOt", true)[0];
                    var cms = grilla.ContextMenuStrip;
                    Assert.NotNull(cms);
                    var miEd = cms.Items.Find("miEditarOt", false).FirstOrDefault() as ToolStripMenuItem;
                    grilla.Columns.Clear();
                    grilla.Columns.Add("N° OT", "N° OT");
                    grilla.Columns.Add("Seccion", "Seccion");
                    grilla.Columns.Add("Item/Maquina", "Item/Maquina");
                    grilla.Rows.Add(numOtReal, "PLANTA QA", "MAQ QA");
                    grilla.CurrentCell = grilla.Rows[0].Cells[0];
                    cms.Show(new Point(-4000, -4000));
                    Application.DoEvents();
                    Assert.False(miEd.Enabled);
                    cms.Close();

                    mantencion.Usuario.PermisoModificarOt = true;
                    cms.Show(new Point(-4000, -4000));
                    Application.DoEvents();
                    Assert.True(miEd.Enabled);
                    miEd.PerformClick();
                    Application.DoEvents();
                    Assert.Same(frmOt, pMdi.ActiveMdiChild);
                    Assert.Equal(numOtReal, frmOt.ot_cargada_actual);
                    pMdi.Close();

                    foreach (var spec in new (Form frm, string gridName)[] {
                        (new mantencion.FrmDetalleOTDia(), "grillaOtDetalleDia"),
                        (new mantencion.FrmDetalleOtEstado(), "grillaDetalleOtEstado"),
                        (new mantencion.FrmDetalleOtPendientes(), "grillaDetalleOtPend"),
                        (new mantencion.FrmDetalleOTPorTecnico(), "grillaDetalleOtTecnicos"),
                        (new mantencion.FrmDetalleOtTipoFalla(), "grillaOtTipoFalla"),
                        (new mantencion.FrmDetalleOtTurno(), "grillaOtDetalleTurno")
                    })
                    {
                        TestHelpers.PrepareOffscreen(spec.frm);
                        spec.frm.Show();
                        Application.DoEvents();
                        var gDet = (DataGridView)spec.frm.Controls.Find(spec.gridName, true)[0];
                        Assert.NotNull(gDet.ContextMenuStrip);
                        Assert.Equal("cmsAccionesOt", gDet.ContextMenuStrip.Name);
                        spec.frm.Close();
                        spec.frm.Dispose();
                    }

                    // 4. Production + Debug schema parity for MP #1351 Ciclo #1
                    var mp = new mantencion.MantPreventiva();
                    foreach (string cs in new[] { TestHelpers.DebugConn, TestHelpers.ProdConn })
                    {
                        TestHelpers.SetMemoryConnString(cs);
                        using var dsRealBox = new DataSet();
                        DataSet dsReal = dsRealBox;
                        mp.CrgTareasCicloMp("1351", "1", "1", ref dsReal);
                        Assert.True(dsReal.Tables.Count > 0 && dsReal.Tables[0].Rows.Count > 0);
                    }
                    TestHelpers.SetMemoryConnString(TestHelpers.DebugConn);

                    // 5. Verify +0 bytes added to error log
                    long logAfter = File.Exists(logPath) ? new FileInfo(logPath).Length : 0;
                    Assert.Equal(logBefore, logAfter);
                }
                finally
                {
                    mantencion.Usuario.LimpiarSesion();
                    TestHelpers.SetMemoryConnString(prevConn);
                }
            });
        }

        [Fact]
        public void All42Forms_RealShowMdiAndStandalone_HaveZeroOverflowAndZeroOverlaps()
        {
            string prevConn = TestHelpers.GetCachedConnString();
            string logPath = mantencion.RegistroErrores.ObtenerRutaLogActual();
            long logBefore = File.Exists(logPath) ? new FileInfo(logPath).Length : 0;

            TestHelpers.RunInSta(() =>
            {
                try
                {
                    TestHelpers.SetMemoryConnString(TestHelpers.DebugConn);
                    mantencion.Usuario.LimpiarSesion();
                    mantencion.Usuario.UsuarioAutenticado = true;
                    mantencion.Usuario.EsAdministrador = true;
                    mantencion.Usuario.NombreUsuarioActual = "QA_UI";
                    mantencion.Usuario.RutUsuarioActual = "1";
                    mantencion.Usuario.PermisoIngresarOt = true;
                    mantencion.Usuario.PermisoModificarOt = true;
                    mantencion.Usuario.PermisoGuardarOt = true;
                    mantencion.Usuario.PermisoEliminarOt = true;
                    mantencion.Usuario.PermisoAnularOt = true;
                    mantencion.Usuario.PermisoIngMp = true;
                    mantencion.Usuario.PermisoGuardarMp = true;
                    mantencion.Usuario.PermisoEliminarCicloMp = true;
                    mantencion.Usuario.PermisoEliminarMp = true;
                    mantencion.Usuario.PermisoCambiarTareasMp = true;
                    mantencion.Usuario.PermisoCambiarIdModTareas = true;
                    mantencion.Usuario.PermisoAdminUsuarios = true;
                    mantencion.Usuario.PermisoInformes = true;
                    mantencion.Usuario.PermisoNodos = true;
                    mantencion.Usuario.PermisoPersonal = true;
                    mantencion.Usuario.PermisoItems = true;
                    mantencion.Usuario.PermisoTareasMaquinas = true;
                    mantencion.Usuario.PermisoResumenOt = true;
                    mantencion.Usuario.PermisoAuditoria = true;
                    mantencion.Usuario.PermisoFusionPersonal = true;

                    var asm = typeof(mantencion.principal).Assembly;
                    var formTypes = asm.GetTypes()
                        .Where(t => typeof(Form).IsAssignableFrom(t) && !t.IsAbstract)
                        .OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    Assert.Equal(42, formTypes.Count);

                    string[] mdiFormNames = {
                        "frm_OT", "FrmPersonal", "FrmPlantas", "FrmSeccion", "FrmMp",
                        "FrmAdminUsuarios", "FrmInfOT", "FrmAdminTareasNodo", "FrmResumenes",
                        "FrmInfMantPrev", "FrmInfMantPrevCiclosMaq", "FrmAdminAuditoria",
                        "FrmCargo", "FrmCalendarioTurno", "FrmAdminNodos", "FrmDatosTecnicos",
                        "FrmDatosTecnicosNodo", "FrmFusionPersonal"
                    };
                    var mdiSet = new HashSet<string>(mdiFormNames, StringComparer.OrdinalIgnoreCase);

                    string[] microIconButtons = {
                        "btnGestionPerfiles", "btnAgrDatosTecnicos", "btnEliminarDatoTecnico",
                        "btnAgrFila", "btnDelFila", "btn_agr_tareas", "btn_Limpiar_tabla",
                        "btn_buscar_personal_mp", "btnAgrfilaOt", "btnDelFilaOt", "btn_buscar_per"
                    };
                    var microSet = new HashSet<string>(microIconButtons, StringComparer.OrdinalIgnoreCase);

                    using var mdi = TestHelpers.PrepareOffscreen(new mantencion.principal(), new Size(1280, 760));
                    mdi.Show();
                    Application.DoEvents();

                    int totalButtons = 0;
                    var issues = new List<string>();

                    void InspectRecursive(Control c, string formTag, bool countBtns)
                    {
                        if (!(c is TableLayoutPanel) && !(c is TabControl))
                        {
                            var children = c.Controls.Cast<Control>().Where(x => x.Visible && !(x is SplitterPanel)).ToList();
                            bool parentScroll = (c is ScrollableControl sc) && sc.AutoScroll;

                            for (int i = 0; i < children.Count; i++)
                            {
                                Control a = children[i];
                                Rectangle ra = a.Bounds;

                                if (!parentScroll && c.ClientSize.Width > 0 && c.ClientSize.Height > 0)
                                {
                                    if (ra.Left < 0 || ra.Top < 0 || ra.Right > c.ClientSize.Width + 1 || ra.Bottom > c.ClientSize.Height + 1)
                                        issues.Add($"{formTag}.{c.Name} OVERFLOW -> {a.Name} ({a.GetType().Name}) bounds={ra} client={c.ClientSize}");
                                }

                                if (a is Button btn)
                                {
                                    if (countBtns) totalButtons++;
                                    string txt = btn.Text ?? "";
                                    Size pref = btn.GetPreferredSize(Size.Empty);
                                    bool hasImg = btn.Image != null;
                                    bool clipW = !string.IsNullOrWhiteSpace(txt) && btn.Width < pref.Width;
                                    bool clipH = !string.IsNullOrWhiteSpace(txt) && btn.Height < pref.Height;
                                    bool noIcon = txt.Trim().Length > 3 && !hasImg;
                                    bool leadTrail = txt != txt.Trim();
                                    bool missingText = string.IsNullOrWhiteSpace(txt) && !microSet.Contains(btn.Name);
                                    if (clipW || clipH || noIcon || leadTrail || missingText)
                                        issues.Add($"{formTag}.{btn.Name} ('{txt}'): {btn.Width}x{btn.Height} vs pref {pref.Width}x{pref.Height} img={hasImg} clipW={clipW} clipH={clipH} noIcon={noIcon} spaces={leadTrail} missingText={missingText}");
                                }
                                else if (a is CheckBox chk && !chk.AutoSize && chk.Width < chk.PreferredSize.Width)
                                {
                                    issues.Add($"{formTag}.{c.Name} CLIP_CHK -> {chk.Name} ('{chk.Text}') sz={chk.Size} pref={chk.PreferredSize}");
                                }
                                else if (a is Label lbl && !lbl.AutoSize && !lbl.Name.StartsWith("lblImpacto") && !lbl.Name.StartsWith("lblPeriodo") && !lbl.Name.StartsWith("lblConexion") && !lbl.Name.StartsWith("lblConteo") && lbl.Height < 25)
                                {
                                    Size pLbl = lbl.GetPreferredSize(new Size(int.MaxValue, lbl.Height));
                                    if (lbl.Width + 2 < pLbl.Width)
                                        issues.Add($"{formTag}.{c.Name} CLIP_LBL -> {lbl.Name} ('{lbl.Text}') sz={lbl.Size} pref={pLbl}");
                                }

                                for (int j = i + 1; j < children.Count; j++)
                                {
                                    Control b = children[j];
                                    Rectangle inter = Rectangle.Intersect(ra, b.Bounds);
                                    if (inter.Width > 1 && inter.Height > 1)
                                    {
                                        bool minorLabelTolerance = ((a is Label || b is Label) && inter.Height <= 4 && !(a is Button) && !(b is Button));
                                        if (!minorLabelTolerance)
                                            issues.Add($"{formTag}.{c.Name} OVERLAP {a.Name}({a.GetType().Name} {ra}) <-> {b.Name}({b.GetType().Name} {b.Bounds}) inter={inter}");
                                    }
                                }
                            }
                        }

                        foreach (Control child in c.Controls)
                        {
                            if (child.Visible || child is TabPage)
                                InspectRecursive(child, formTag, countBtns);
                        }
                    }

                    foreach (Type ft in formTypes)
                    {
                        if (ft.Name == "principal" || ft.Name == "Inicio") continue;
                        ConstructorInfo ctor = ft.GetConstructor(Type.EmptyTypes);
                        if (ctor == null) continue;
                        bool isMdi = mdiSet.Contains(ft.Name);

                        foreach (bool standaloneMode in (isMdi ? new[] { false, true } : new[] { false }))
                        {
                            using var frm = (Form)ctor.Invoke(null);
                            if (isMdi && !standaloneMode)
                            {
                                frm.MdiParent = mdi;
                                frm.WindowState = FormWindowState.Normal;
                                frm.StartPosition = FormStartPosition.Manual;
                                frm.Location = new Point(0, 0);
                            }
                            else
                            {
                                TestHelpers.PrepareOffscreen(frm);
                            }

                            frm.Show();
                            Application.DoEvents();

                            if (ft.Name == "FrmInfMantPrev")
                            {
                                var rb = frm.Controls.Find("opcfiltroTareas", true).FirstOrDefault() as RadioButton;
                                if (rb != null) { rb.Checked = true; Application.DoEvents(); }
                                var rb2 = frm.Controls.Find("opcFechas", true).FirstOrDefault() as RadioButton;
                                if (rb2 != null) { rb2.Checked = true; Application.DoEvents(); }
                            }

                            foreach (TabControl tc in TestHelpers.AllControls(frm).OfType<TabControl>())
                            {
                                for (int t = 0; t < tc.TabPages.Count; t++)
                                {
                                    tc.SelectedIndex = t;
                                    Application.DoEvents();
                                }
                                if (tc.TabPages.Count > 0) tc.SelectedIndex = 0;
                            }

                            InspectRecursive(frm, standaloneMode ? $"{ft.Name}[1020]" : ft.Name, !standaloneMode);
                            frm.Close();
                        }
                    }

                    mdi.Close();
                    Assert.True(totalButtons >= 165, $"Expected >=165 visible/layout buttons, got {totalButtons}");
                    Assert.True(issues.Count == 0, "UI runtime issues:\n" + string.Join("\n", issues));

                    long logAfter = File.Exists(logPath) ? new FileInfo(logPath).Length : 0;
                    Assert.Equal(logBefore, logAfter);
                }
                finally
                {
                    mantencion.Usuario.LimpiarSesion();
                    TestHelpers.SetMemoryConnString(prevConn);
                }
            });
        }
    }
}
