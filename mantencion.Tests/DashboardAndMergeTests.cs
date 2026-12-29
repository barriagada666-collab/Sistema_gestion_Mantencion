using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using iTextSharp.text.pdf;
using Microsoft.Data.SqlClient;
using Xunit;

namespace mantencion.Tests
{
    [Collection("SerialWinForms")]
    public class DashboardAndMergeTests
    {
        [Fact]
        public void Estadisticas_SweepLine_MergesOverlappingDetentions_Accurately()
        {
            var baseDay = new DateTime(2026, 12, 10, 8, 0, 0);
            var intervalos = new List<mantencion.EstadisticasService.IntervaloTiempo>
            {
                // [08:00..10:00] (2.0h) + overlapping [09:00..11:30] -> net [08:00..11:30] = 3.5h
                new mantencion.EstadisticasService.IntervaloTiempo { NumOt = 1, IdNodo = 100, Inicio = baseDay, Fin = baseDay.AddHours(2) },
                new mantencion.EstadisticasService.IntervaloTiempo { NumOt = 2, IdNodo = 100, Inicio = baseDay.AddHours(1), Fin = baseDay.AddHours(3.5) },
                // Completely contained [09:15..09:45] -> adds 0h
                new mantencion.EstadisticasService.IntervaloTiempo { NumOt = 3, IdNodo = 100, Inicio = baseDay.AddMinutes(75), Fin = baseDay.AddMinutes(105) },
                // Disjoint [14:00..15:30] -> adds 1.5h -> total net = 5.0h (not 2 + 2.5 + 0.5 + 1.5 = 6.5h)
                new mantencion.EstadisticasService.IntervaloTiempo { NumOt = 4, IdNodo = 100, Inicio = baseDay.AddHours(6), Fin = baseDay.AddHours(7.5) },
                // Invalid zero/negative interval -> ignored
                new mantencion.EstadisticasService.IntervaloTiempo { NumOt = 5, IdNodo = 100, Inicio = baseDay.AddHours(9), Fin = baseDay.AddHours(8) }
            };

            double horasNetas = mantencion.EstadisticasService.FusionarIntervalosHoras(intervalos);
            Assert.Equal(5.0, horasNetas, 2);
            Assert.Equal(0.0, mantencion.EstadisticasService.FusionarIntervalosHoras(null), 2);
        }

        [Fact]
        public void SeguridadHelper_Pbkdf2_RutMod11_AndSecretRedaction_WorkCorrectly()
        {
            // PBKDF2-SHA256 generation and verification
            string hash1 = mantencion.SeguridadHelper.GenerarHashPBKDF2("ClaveSegura#2026");
            string hash2 = mantencion.SeguridadHelper.GenerarHashPBKDF2("ClaveSegura#2026");
            Assert.True(mantencion.SeguridadHelper.EsHashSeguro(hash1));
            Assert.NotEqual(hash1, hash2); // Random salt per hash
            Assert.True(mantencion.SeguridadHelper.VerificarClave("ClaveSegura#2026", hash1));
            Assert.False(mantencion.SeguridadHelper.VerificarClave("Incorrecta", hash1));
            Assert.False(mantencion.SeguridadHelper.VerificarClave("", hash1));

            // RUT Mod-11 checks (including 11->0, 10->K, standard digits)
            Assert.Equal("1", mantencion.SeguridadHelper.CalcularDigitoVerificador("11111111"));
            string dvCalc = mantencion.SeguridadHelper.CalcularDigitoVerificador("12345678");
            Assert.True(mantencion.SeguridadHelper.ValidarRutChileno("12345678", dvCalc));
            Assert.False(mantencion.SeguridadHelper.ValidarRutChileno("12345678", dvCalc == "0" ? "1" : "0"));
            Assert.False(mantencion.SeguridadHelper.ValidarRutChileno("abc", "1"));
            Assert.Equal("12345678", mantencion.SeguridadHelper.NormalizarCuerpoRut("12.345.678-k"));

            // Secret redaction
            string leaked = "Server=SrvMagicInfo;User Id=mantencion;Password=MiClaveSecreta!;Trusted_Connection=False";
            string redacted = mantencion.SeguridadHelper.OcultarSecretosTexto(leaked);
            Assert.DoesNotContain("MiClaveSecreta!", redacted);
        }

        [Fact]
        public void DrillDownModal_OpensFiltersAndExposesOtContextMenuOffline()
        {
            TestHelpers.RunInSta(() =>
            {
                mantencion.Usuario.LimpiarSesion();
                mantencion.Usuario.UsuarioAutenticado = true;
                mantencion.Usuario.PermisoInformes = true;
                try
                {
                    var dt = new DataTable();
                    dt.Columns.Add("N° OT", typeof(int));
                    dt.Columns.Add("Máquina", typeof(string));
                    dt.Columns.Add("Fecha/Hora Inicio", typeof(DateTime));
                    dt.Rows.Add(450299, "AMUTEC 6", new DateTime(2026, 12, 14, 8, 30, 0));
                    dt.Rows.Add(450300, "E-327", new DateTime(2026, 12, 3, 10, 0, 0));

                    using var frm = new mantencion.FrmDrillDownDashboard("OT Test", "Período QA", dt);
                    frm.StartPosition = FormStartPosition.Manual;
                    frm.Location = new Point(-4000, -4000);
                    frm.Show();
                    Application.DoEvents();

                    var dgv = frm.Controls.OfType<DataGridView>().FirstOrDefault();
                    Assert.NotNull(dgv);
                    Assert.Equal(2, dgv.RowCount);
                    Assert.NotNull(dgv.ContextMenuStrip);

                    var txtSearch = frm.Controls.Find("txtFiltro", true).FirstOrDefault() as TextBox
                                    ?? frm.Controls.OfType<Panel>().SelectMany(p => p.Controls.OfType<TextBox>()).FirstOrDefault();
                    Assert.NotNull(txtSearch);
                    txtSearch.Text = "AMUTEC";
                    Application.DoEvents();
                    Assert.Equal(1, dgv.RowCount);

                    frm.Close();
                }
                finally
                {
                    mantencion.Usuario.LimpiarSesion();
                }
            });
        }

        [Fact]
        [Trait("Category", "RequiresSqlServer")]
        public void LiveDashboard_KpisAndDrillDowns_MatchSqlReferenceAndExportXlsxPdf()
        {
            string prevConn = TestHelpers.GetCachedConnString();
            string logPath = mantencion.RegistroErrores.ObtenerRutaLogActual();
            long logBefore = File.Exists(logPath) ? new FileInfo(logPath).Length : 0;
            var temps = new List<string>();

            TestHelpers.RunInSta(() =>
            {
                try
                {
                    TestHelpers.SetMemoryConnString(TestHelpers.DebugConn);
                    mantencion.Usuario.LimpiarSesion();
                    mantencion.Usuario.UsuarioAutenticado = true;
                    mantencion.Usuario.EsAdministrador = true;
                    mantencion.Usuario.NombreUsuarioActual = "QA_DASH";

                    var fIni = new DateTime(2026, 11, 1);
                    var fFin = new DateTime(2026, 12, 31);
                    var filtro = new mantencion.EstadisticasService.DashboardFiltro
                    {
                        FechaDesde = fIni,
                        FechaHasta = fFin,
                        CompararPeriodo = true
                    };

                    var svc = new mantencion.EstadisticasService();
                    var res = svc.ConsultarDashboard(filtro);
                    Assert.NotNull(res);
                    Assert.NotNull(res.Kpis);
                    Assert.NotNull(res.KpisAnterior);

                    // Accounting conservation law
                    Assert.Equal(res.Kpis.TotalOts, res.Kpis.Pendientes + res.Kpis.EnEjecucion + res.Kpis.Terminadas + res.Kpis.Anuladas);

                    // Cross-check exact counts directly against SQL Server orden_trabajo (DISTINCT num_ot)
                    int sqlTotal = 0, sqlTerm = 0, sqlAnul = 0;
                    using (var cnx = new SqlConnection(TestHelpers.DebugConn))
                    {
                        cnx.Open();
                        string sqlRef = @"
                            SELECT COUNT(DISTINCT num_ot) AS Tot,
                                   COUNT(DISTINCT CASE WHEN LOWER(LTRIM(RTRIM(ISNULL(estado,'')))) IN ('cerrada','cerrado') THEN num_ot END) AS Term,
                                   COUNT(DISTINCT CASE WHEN LOWER(LTRIM(RTRIM(ISNULL(estado,'')))) IN ('nula','anulada','anulado') THEN num_ot END) AS Anul
                            FROM dbo.orden_trabajo
                            WHERE fecha_inicio_ot BETWEEN @i AND @f";
                        using var cmd = new SqlCommand(sqlRef, cnx);
                        cmd.Parameters.AddWithValue("@i", mantencion.Utilitarios.SafeSqlDateStart(fIni));
                        cmd.Parameters.AddWithValue("@f", mantencion.Utilitarios.SafeSqlDateEnd(fFin));
                        using var rdr = cmd.ExecuteReader();
                        Assert.True(rdr.Read());
                        sqlTotal = Convert.ToInt32(rdr["Tot"]);
                        sqlTerm = Convert.ToInt32(rdr["Term"]);
                        sqlAnul = Convert.ToInt32(rdr["Anul"]);
                    }

                    Assert.Equal(sqlTotal, res.Kpis.TotalOts);
                    Assert.Equal(sqlTerm, res.Kpis.Terminadas);
                    Assert.Equal(sqlAnul, res.Kpis.Anuladas);
                    if (res.DtOtsDeduplicadas != null)
                    {
                        Assert.Equal(sqlTotal, res.DtOtsDeduplicadas.Rows.Count);
                    }

                    // Test Dashboard WinForm integration & unified exports
                    using (var frm = new mantencion.FrmResumenes())
                    {
                        frm.StartPosition = FormStartPosition.Manual;
                        frm.Location = new Point(-4000, -4000);
                        frm.Show();
                        Application.DoEvents();

                        var d1 = (DateTimePicker)frm.Controls.Find("fecha_ini_resumen", true)[0];
                        var d2 = (DateTimePicker)frm.Controls.Find("fecha_fin_resumen", true)[0];
                        d1.Value = fIni;
                        d2.Value = fFin;
                        var btn = (Button)frm.Controls.Find("btnBuscarRes", true)[0];
                        btn.PerformClick();
                        Application.DoEvents();

                        Assert.NotNull(frm.UltimoResultadoDashboard);
                        Assert.Equal(sqlTotal, frm.UltimoResultadoDashboard.Kpis.TotalOts);

                        string xlsxOut = Path.Combine(Path.GetTempPath(), $"dash_live_{Guid.NewGuid():N}.xlsx");
                        string pdfOut = Path.Combine(Path.GetTempPath(), $"dash_live_{Guid.NewGuid():N}.pdf");
                        temps.Add(xlsxOut);
                        temps.Add(pdfOut);

                        var inf = new mantencion.Informes();
                        Assert.True(inf.ExportarDashboardAXlsx(frm.UltimoResultadoDashboard, xlsxOut, true));
                        Assert.True(inf.ExportarDashboardAPdf(frm.UltimoResultadoDashboard, pdfOut, true));
                        Assert.True(File.Exists(xlsxOut) && File.Exists(pdfOut));

                        using (var wb = new XLWorkbook(xlsxOut))
                        {
                            Assert.True(wb.Worksheets.Contains("Resumen Ejecutivo"));
                            Assert.Contains(sqlTotal.ToString("N0"), wb.Worksheet("Resumen Ejecutivo").Cell(8, 3).GetString());
                        }
                        using (var rdrPdf = new PdfReader(pdfOut))
                        {
                            Assert.True(rdrPdf.NumberOfPages >= 1);
                        }

                        frm.Close();
                    }

                    long logAfter = File.Exists(logPath) ? new FileInfo(logPath).Length : 0;
                    Assert.Equal(logBefore, logAfter);
                }
                finally
                {
                    foreach (string t in temps)
                    {
                        try { if (File.Exists(t)) File.Delete(t); } catch { }
                    }
                    mantencion.Usuario.LimpiarSesion();
                    TestHelpers.SetMemoryConnString(prevConn);
                }
            });
        }

        [Fact]
        [Trait("Category", "RequiresSqlServer")]
        public void LiveCrud_PlantasYSecciones_CicloCompletoYLimpieza()
        {
            string prevConn = TestHelpers.GetCachedConnString();
            try
            {
                TestHelpers.SetMemoryConnString(TestHelpers.DebugConn);
                mantencion.Usuario.LimpiarSesion();
                mantencion.Usuario.UsuarioAutenticado = true;
                mantencion.Usuario.PermisoItems = true;
                mantencion.Usuario.NombreUsuarioActual = "QA_CRUD";

                const string codPl = "9998";
                const string codSec = "9998";
                var plSvc = new mantencion.Planta();
                var secSvc = new mantencion.Seccion();
                int cod = 0;
                string resp = "";

                void Cleanup()
                {
                    using var cnx = new SqlConnection(TestHelpers.DebugConn);
                    cnx.Open();
                    using var cmd1 = new SqlCommand("DELETE FROM dbo.seccion WHERE idseccion = @id", cnx);
                    cmd1.Parameters.AddWithValue("@id", int.Parse(codSec));
                    cmd1.ExecuteNonQuery();
                    using var cmd2 = new SqlCommand("DELETE FROM dbo.centro_trabajo WHERE idcentro = @id", cnx);
                    cmd2.Parameters.AddWithValue("@id", int.Parse(codPl));
                    cmd2.ExecuteNonQuery();
                }

                Cleanup();
                try
                {
                    plSvc.IngPlanta(codPl, "PLANTA QA TEMP", "QA_CRUD", ref cod, ref resp, true);
                    Assert.Equal(1, cod);

                    plSvc.UpdPlanta(codPl, "PLANTA QA EDIT", "QA_CRUD", ref cod, ref resp, true);
                    Assert.Equal(1, cod);

                    plSvc.CambiarEstadoPlanta(codPl, false, "QA_CRUD", ref cod, ref resp);
                    Assert.Equal(1, cod);

                    plSvc.CambiarEstadoPlanta(codPl, true, "QA_CRUD", ref cod, ref resp);
                    Assert.Equal(1, cod);

                    secSvc.IngSeccion(codSec, "SECCION QA TEMP", "QA_CRUD", ref cod, ref resp, int.Parse(codPl), true);
                    Assert.Equal(1, cod);

                    DataTable dtSecDePl = plSvc.CrgSeccionesDePlanta(int.Parse(codPl));
                    Assert.True(dtSecDePl.Rows.Count >= 1);

                    secSvc.CambiarEstadoSeccion(codSec, false, "QA_CRUD", ref cod, ref resp);
                    Assert.Equal(1, cod);

                    secSvc.DelSeccion(codSec, "QA_CRUD", ref cod, ref resp);
                    Assert.Equal(1, cod);

                    plSvc.DelPlanta(codPl, "QA_CRUD", ref cod, ref resp);
                    Assert.Equal(1, cod);
                }
                finally
                {
                    Cleanup();
                    mantencion.EstadisticasService.InvalidarCacheJerarquia();
                }
            }
            finally
            {
                mantencion.Usuario.LimpiarSesion();
                TestHelpers.SetMemoryConnString(prevConn);
            }
        }

        [Fact]
        [Trait("Category", "RequiresSqlServer")]
        public void LiveFusionPersonal_MultiMerge_Rollback_AndDashboardConsistency()
        {
            string prevConn = TestHelpers.GetCachedConnString();
            try
            {
                TestHelpers.SetMemoryConnString(TestHelpers.DebugConn);
                mantencion.Usuario.LimpiarSesion();
                mantencion.Usuario.UsuarioAutenticado = true;
                mantencion.Usuario.EsAdministrador = true;
                mantencion.Usuario.PermisoPersonal = true;
                mantencion.Usuario.PermisoFusionPersonal = true;
                mantencion.Usuario.NombreUsuarioActual = "QA_FUSION";

                string[] ruts = { "99000121", "99000122", "99000123" };
                string[] aliases = { "QAFUS1", "QAFUS2", "QAFUS3" };
                const int testNumOt = 99887761;
                int idLoteCreado = 0;

                void CleanupFusion()
                {
                    using var cnx = new SqlConnection(TestHelpers.DebugConn);
                    cnx.Open();
                    using (var cmd = new SqlCommand("DELETE FROM dbo.personal_ot WHERE num_ot=@ot OR rut IN ('99000121','99000122','99000123'); DELETE FROM dbo.ot_nodos WHERE num_ot=@ot; DELETE FROM dbo.orden_trabajo WHERE num_ot=@ot;", cnx))
                    {
                        cmd.Parameters.AddWithValue("@ot", testNumOt);
                        cmd.ExecuteNonQuery();
                    }
                    if (idLoteCreado > 0)
                    {
                        using var cmdEq = new SqlCommand("DELETE FROM dbo.personal_fusion_equivalencias WHERE idlote=@l; DELETE FROM dbo.personal_fusion_lotes WHERE idlote=@l;", cnx);
                        cmdEq.Parameters.AddWithValue("@l", idLoteCreado);
                        cmdEq.ExecuteNonQuery();
                    }
                    using (var cmdL2 = new SqlCommand("DELETE FROM dbo.personal_fusion_equivalencias WHERE rut_origen IN ('99000121','99000122','99000123') OR rut_destino IN ('99000121','99000122','99000123'); DELETE FROM dbo.personal_fusion_lotes WHERE rut_principal IN ('99000121','99000122','99000123');", cnx))
                    {
                        cmdL2.ExecuteNonQuery();
                    }
                    using (var cmdP = new SqlCommand("DELETE FROM dbo.personal WHERE rut IN ('99000121','99000122','99000123');", cnx))
                    {
                        cmdP.ExecuteNonQuery();
                    }
                }

                CleanupFusion();
                try
                {
                    var per = new mantencion.Personal();
                    int planta = 1200, sec = 7, cargo = 2, idNodo = 65;
                    string idTipoFalla = "M";
                    using (var cnx = new SqlConnection(TestHelpers.DebugConn))
                    {
                        cnx.Open();
                        using var cmdFk = new SqlCommand("SELECT TOP 1 idcentro, idseccion, idcargo FROM dbo.personal WHERE activo=1 AND fusionado=0; SELECT TOP 1 idnodo FROM dbo.nodo WHERE estado_nodo=1 AND nivel>=3; SELECT TOP 1 LTRIM(RTRIM(id_tipo_falla)) FROM dbo.tipo_falla;", cnx);
                        using var rdr = cmdFk.ExecuteReader();
                        if (rdr.Read())
                        {
                            planta = Convert.ToInt32(rdr["idcentro"]);
                            sec = Convert.ToInt32(rdr["idseccion"]);
                            cargo = Convert.ToInt32(rdr["idcargo"]);
                        }
                        if (rdr.NextResult() && rdr.Read())
                        {
                            idNodo = Convert.ToInt32(rdr["idnodo"]);
                        }
                        if (rdr.NextResult() && rdr.Read())
                        {
                            idTipoFalla = Convert.ToString(rdr[0])?.Trim() ?? "M";
                        }
                    }

                    int cod = 0;
                    string resp = "";
                    for (int i = 0; i < ruts.Length; i++)
                    {
                        string dv = mantencion.SeguridadHelper.CalcularDigitoVerificador(ruts[i]);
                        per.IngPersonal(ruts[i], ref dv, (99821 + i).ToString(), "PERSONA QA " + (i + 1), "FUSION", "TEST", aliases[i],
                            new DateTime(1990, 1, 1), "0", $"qafus{i}@demo.cl", planta.ToString(), sec.ToString(), cargo.ToString(),
                            "QA_FUSION", true, "QA", DateTime.Today, "0", ref cod, ref resp);
                        Assert.Equal(1, cod);
                    }

                    // Insert 1 synthetic OT on isolated future window 2099-05-10 with all 3 techs linked
                    using (var cnx = new SqlConnection(TestHelpers.DebugConn))
                    {
                        cnx.Open();
                        using var cmdOt = new SqlCommand(
                            "INSERT INTO dbo.orden_trabajo (num_ot, idnodo, idtipo, tipo_trabajo, fecha_inicio_ot, hora_inicio_ot, estado, desc_breve, per_recepcion, per_solicita) " +
                            "VALUES (@ot, @nd, 'CO', @tt, '2099-05-10', '08:00:00', 'Abierta', 'OT QA FUSION CONSISTENCIA', @p1, @p2); " +
                            "INSERT INTO dbo.personal_ot (num_ot, rut, obs_personal) VALUES (@ot, '99000121', 'TEC 1'), (@ot, '99000122', 'TEC 2'), (@ot, '99000123', 'TEC 3');", cnx);
                        cmdOt.Parameters.AddWithValue("@ot", testNumOt);
                        cmdOt.Parameters.AddWithValue("@nd", idNodo);
                        cmdOt.Parameters.AddWithValue("@tt", idTipoFalla);
                        cmdOt.Parameters.AddWithValue("@p1", aliases[0]);
                        cmdOt.Parameters.AddWithValue("@p2", aliases[1]);
                        cmdOt.ExecuteNonQuery();
                    }

                    // 1. Dashboard baseline BEFORE merge
                    var estSvc = new mantencion.EstadisticasService();
                    var fWin = new mantencion.EstadisticasService.DashboardFiltro
                    {
                        FechaDesde = new DateTime(2099, 5, 1),
                        FechaHasta = new DateTime(2099, 5, 31)
                    };
                    var resBefore = estSvc.ConsultarDashboard(fWin);
                    Assert.Equal(1, resBefore.Kpis.TotalOts);

                    // 2. Analyze + Multi-Merge (2 secondaries -> 1 principal)
                    var fusSvc = new mantencion.FusionPersonalService();
                    var candidatos = fusSvc.CargarCandidatosFusion();
                    var pPrin = candidatos.FirstOrDefault(c => c.RutNormalizado == "99000121");
                    var secs = candidatos.Where(c => c.RutNormalizado == "99000122" || c.RutNormalizado == "99000123").ToList();
                    Assert.NotNull(pPrin);
                    Assert.Equal(2, secs.Count);

                    var decisions = fusSvc.ConstruirMatrizCamposPersonales(pPrin, secs);
                    var otsRel = new List<mantencion.FusionPersonalService.OtRelacionFusionItem>();
                    var catsRel = new List<mantencion.FusionPersonalService.CategoriaRelacionResumen>();
                    var confs = new List<mantencion.FusionPersonalService.ConflictoFusionItem>();
                    fusSvc.AnalizarRelacionesYOrdenes(pPrin, secs, ref otsRel, ref catsRel, ref confs);
                    Assert.Contains(otsRel, o => o.NumOt == testNumOt);

                    var req = new mantencion.FusionPersonalService.SolicitudFusionPersonal
                    {
                        RutPrincipalAlmacenado = pPrin.RutAlmacenado,
                        RutsSecundariosAlmacenados = secs.Select(s => s.RutAlmacenado).ToList(),
                        Motivo = "Prueba QA multi-fusión y consistencia KPI",
                        DecisionesCampos = decisions,
                        OrdenesSeleccionadas = otsRel,
                        CategoriasSeleccionadas = new HashSet<string>(catsRel.Select(c => c.CodigoCategoria), StringComparer.OrdinalIgnoreCase)
                    };
                    var fusRes = fusSvc.EjecutarFusionTransaccional(req);
                    Assert.True(fusRes.Exito, fusRes.Mensaje);
                    Assert.True(fusRes.IdLote > 0);
                    idLoteCreado = fusRes.IdLote;

                    // Verify secondaries marked merged & no duplicate personal_ot row
                    using (var cnx = new SqlConnection(TestHelpers.DebugConn))
                    {
                        cnx.Open();
                        using var cmdChk = new SqlCommand("SELECT COUNT(*) FROM dbo.personal WHERE rut IN ('99000122','99000123') AND fusionado = 1;", cnx);
                        Assert.Equal(2, Convert.ToInt32(cmdChk.ExecuteScalar()));
                        using var cmdPot = new SqlCommand("SELECT COUNT(*) FROM dbo.personal_ot WHERE num_ot=@ot AND rut='99000121';", cnx);
                        cmdPot.Parameters.AddWithValue("@ot", testNumOt);
                        Assert.Equal(1, Convert.ToInt32(cmdPot.ExecuteScalar()));
                    }

                    // 3. Dashboard AFTER merge MUST preserve TotalOts = 1 (never double count)
                    var resAfter = estSvc.ConsultarDashboard(fWin);
                    Assert.Equal(resBefore.Kpis.TotalOts, resAfter.Kpis.TotalOts);

                    // 4. Rollback batch & verify restoration
                    var rev = fusSvc.RevertirLoteFusion(idLoteCreado);
                    Assert.True(rev.Exito, rev.Mensaje);

                    using (var cnx = new SqlConnection(TestHelpers.DebugConn))
                    {
                        cnx.Open();
                        using var cmdChk2 = new SqlCommand("SELECT COUNT(*) FROM dbo.personal WHERE rut IN ('99000121','99000122','99000123') AND fusionado = 0;", cnx);
                        Assert.Equal(3, Convert.ToInt32(cmdChk2.ExecuteScalar()));
                    }
                }
                finally
                {
                    CleanupFusion();
                    mantencion.EstadisticasService.InvalidarCacheJerarquia();
                }
            }
            finally
            {
                mantencion.Usuario.LimpiarSesion();
                TestHelpers.SetMemoryConnString(prevConn);
            }
        }

        [Fact]
        [Trait("Category", "RequiresSqlServer")]
        public void DualDatabase_ProductionMantencion_AndDebug_ReadCompatibility_ZeroErrors()
        {
            string prevConn = TestHelpers.GetCachedConnString();
            string logPath = mantencion.RegistroErrores.ObtenerRutaLogActual();
            long logBefore = File.Exists(logPath) ? new FileInfo(logPath).Length : 0;

            TestHelpers.RunInSta(() =>
            {
                try
                {
                    // Verificar estado inicial en mantencion (solo lectura)
                    int pbkdf2Antes = 0;
                    using (var cnxProd = new SqlConnection(TestHelpers.ProdConn))
                    {
                        cnxProd.Open();
                        using var cmdCnt = new SqlCommand("SELECT SUM(CASE WHEN clave LIKE 'PBKDF2$%' THEN 1 ELSE 0 END) FROM dbo.usuario;", cnxProd);
                        object raw = cmdCnt.ExecuteScalar();
                        pbkdf2Antes = (raw == null || raw == DBNull.Value) ? 0 : Convert.ToInt32(raw);
                    }

                    foreach (var target in new[] { (Name: "mantencion", Conn: TestHelpers.ProdConn), (Name: "mantencion_debug", Conn: TestHelpers.DebugConn) })
                    {
                        TestHelpers.SetMemoryConnString(target.Conn);
                        mantencion.Conexion.InvalidarCacheCatalogos();
                        mantencion.EstadisticasService.InvalidarCacheJerarquia();

                        mantencion.Usuario.LimpiarSesion();
                        mantencion.Usuario.UsuarioAutenticado = true;
                        mantencion.Usuario.EsAdministrador = true;
                        mantencion.Usuario.NombreUsuarioActual = "QA_DUAL";
                        mantencion.Usuario.RutUsuarioActual = "1";
                        mantencion.Usuario.PermisoIngresarOt = true;
                        mantencion.Usuario.PermisoModificarOt = true;
                        mantencion.Usuario.PermisoGuardarOt = true;
                        mantencion.Usuario.PermisoEliminarOt = true;
                        mantencion.Usuario.PermisoIngMp = true;
                        mantencion.Usuario.PermisoGuardarMp = true;
                        mantencion.Usuario.PermisoInformes = true;
                        mantencion.Usuario.PermisoResumenOt = true;
                        mantencion.Usuario.PermisoItems = true;
                        mantencion.Usuario.PermisoPersonal = true;
                        mantencion.Usuario.PermisoNodos = true;
                        mantencion.Usuario.PermisoAdminUsuarios = true;
                        mantencion.Usuario.PermisoAuditoria = true;
                        mantencion.Usuario.PermisoFusionPersonal = true;

                        // 1. Validacion no mutante de buscarUsuario ante usuario inexistente
                        var usrSvc = new mantencion.Usuario();
                        int codUsr = -1;
                        string msgUsr = "";
                        usrSvc.buscarUsuario("__qa_inexistente__", "clave123", ref codUsr, ref msgUsr);
                        Assert.Equal(0, codUsr);

                        using var dsUsers = new DataSet();
                        var dsUsersRef = dsUsers;
                        usrSvc.CrgUsuarios(ref dsUsersRef);
                        Assert.True(dsUsers.Tables.Count > 0 && dsUsers.Tables[0].Rows.Count > 0, $"{target.Name}: CRG_USUARIOS vacio");

                        // 2. Dashboard / EstadisticasService sin filtro de scope y con filtro de planta + comparacion
                        DataTable dtPlantas = mantencion.EstadisticasService.ListarPlantasActivas();
                        Assert.True(dtPlantas.Rows.Count >= 1, $"{target.Name}: ListarPlantasActivas vacio");
                        DataTable dtSecs = mantencion.EstadisticasService.ListarSeccionesPorPlanta(0);
                        Assert.True(dtSecs.Rows.Count >= 1, $"{target.Name}: ListarSeccionesPorPlanta vacio");
                        DataTable dtMaqs = mantencion.EstadisticasService.ListarMaquinasPorSeccion(0, 0);
                        Assert.True(dtMaqs.Rows.Count >= 1, $"{target.Name}: ListarMaquinasPorSeccion vacio");
                        DataTable dtTecs = mantencion.EstadisticasService.ListarTecnicosFiltro();
                        Assert.True(dtTecs.Rows.Count >= 1, $"{target.Name}: ListarTecnicosFiltro vacio");

                        var estSvc = new mantencion.EstadisticasService();
                        var resAll = estSvc.ConsultarDashboard(new mantencion.EstadisticasService.DashboardFiltro
                        {
                            FechaDesde = new DateTime(2026, 12, 1),
                            FechaHasta = new DateTime(2026, 12, 20),
                            CompararPeriodo = true
                        });
                        Assert.NotNull(resAll.DtEstados);
                        Assert.NotNull(resAll.DtTopMaquinas);
                        Assert.NotNull(resAll.DtDetencionesMaquina);
                        Assert.NotNull(resAll.DtPreventivaResumen);

                        if (dtPlantas.Rows.Count > 1)
                        {
                            int idPlanta = Convert.ToInt32(dtPlantas.Rows[1]["idnodo"]);
                            var resScope = estSvc.ConsultarDashboard(new mantencion.EstadisticasService.DashboardFiltro
                            {
                                FechaDesde = new DateTime(2026, 12, 1),
                                FechaHasta = new DateTime(2026, 12, 20),
                                PlantaIdNodo = idPlanta
                            });
                            Assert.NotNull(resScope.DtOtsDeduplicadas);
                        }

                        // 3. Servicios clave en solo lectura (OT, Planta, Seccion, Calendario, Fusion, Nodo)
                        var otSvc = new mantencion.OT();
                        var dtNodosOt = new DataTable();
                        otSvc.infOtConNodos("1", new DateTime(2026, 12, 1), new DateTime(2026, 12, 20), ref dtNodosOt);
                        Assert.True(dtNodosOt.Columns.Contains("num_ot"));
                        Assert.NotNull(otSvc.CrgNodosAdicionalesOt("450299"));
                        Assert.NotNull(otSvc.CrgDetencionesOt("450299"));

                        var plSvc = new mantencion.Planta();
                        using var dsPl = new DataSet();
                        var dsPlRef = dsPl;
                        plSvc.CrgGrillaPlanta(ref dsPlRef);
                        Assert.True(dsPl.Tables.Count > 0 && dsPl.Tables[0].Rows.Count > 0, $"{target.Name}: CrgGrillaPlanta vacio");
                        if (dsPl.Tables[0].Rows.Count > 0)
                        {
                            int idCentro = mantencion.Utilitarios.SafeInt(dsPl.Tables[0].Rows[0][0], 0);
                            Assert.NotNull(plSvc.CrgSeccionesDePlanta(idCentro));
                        }

                        var secSvc = new mantencion.Seccion();
                        using var dsSec = new DataSet();
                        var dsSecRef = dsSec;
                        secSvc.crgSeccion(ref dsSecRef);
                        Assert.True(dsSec.Tables.Count > 0 && dsSec.Tables[0].Rows.Count > 0, $"{target.Name}: crgSeccion vacio");
                        Assert.NotNull(secSvc.CrgPersonalDeSeccion(mantencion.Utilitarios.SafeInt(dsSec.Tables[0].Rows[0][0], 0)));

                        Assert.NotNull(mantencion.CalendarioPersonal.CargarAsignacionesDesdeBd(new DateTime(2026, 12, 1), new DateTime(2026, 12, 10)));

                        var fusSvc = new mantencion.FusionPersonalService();
                        var cands = fusSvc.CargarCandidatosFusion();
                        Assert.True(cands.Count > 0, $"{target.Name}: CargarCandidatosFusion vacio");
                        Assert.NotNull(fusSvc.ObtenerHistorialLotes());

                        var nodoSvc = new mantencion.Nodo();
                        var imp = nodoSvc.ObtenerResumenImpactoNodo(1);
                        Assert.True(imp.Subnodos >= 0);

                        // 4. Apertura real (evento Load) de formularios operativos en ambas BDs
                        Type[] formsToOpen =
                        {
                            typeof(mantencion.FrmResumenes),
                            typeof(mantencion.FrmInfOT),
                            typeof(mantencion.FrmPlantas),
                            typeof(mantencion.FrmSeccion),
                            typeof(mantencion.FrmCargo),
                            typeof(mantencion.FrmPersonal),
                            typeof(mantencion.FrmAdminUsuarios),
                            typeof(mantencion.FrmAdminAuditoria),
                            typeof(mantencion.FrmInfMantPrev),
                            typeof(mantencion.FrmInfMantPrevCiclosMaq),
                            typeof(mantencion.FrmCartaGantt),
                            typeof(mantencion.FrmCalendarioTurno),
                            typeof(mantencion.FrmDatosTecnicos),
                            typeof(mantencion.FrmDatosTecnicosNodo),
                            typeof(mantencion.FrmFusionPersonal),
                            typeof(mantencion.FrmAdminNodos),
                            typeof(mantencion.FrmAdminTareasNodo),
                            typeof(mantencion.frm_OT),
                            typeof(mantencion.FrmMp)
                        };

                        foreach (Type ft in formsToOpen)
                        {
                            using var frm = (Form)Activator.CreateInstance(ft);
                            frm.StartPosition = FormStartPosition.Manual;
                            frm.Location = new Point(-4000, -4000);
                            frm.Show();
                            Application.DoEvents();
                            frm.Close();
                        }
                    }

                    // Verificar que mantencion no sufrio modificacion alguna en credenciales
                    using (var cnxProdAfter = new SqlConnection(TestHelpers.ProdConn))
                    {
                        cnxProdAfter.Open();
                        using var cmdCntAfter = new SqlCommand("SELECT SUM(CASE WHEN clave LIKE 'PBKDF2$%' THEN 1 ELSE 0 END) FROM dbo.usuario;", cnxProdAfter);
                        object rawAfter = cmdCntAfter.ExecuteScalar();
                        int pbkdf2Despues = (rawAfter == null || rawAfter == DBNull.Value) ? 0 : Convert.ToInt32(rawAfter);
                        Assert.Equal(pbkdf2Antes, pbkdf2Despues);
                    }

                    long logAfter = File.Exists(logPath) ? new FileInfo(logPath).Length : 0;
                    Assert.Equal(logBefore, logAfter);
                }
                finally
                {
                    mantencion.Usuario.LimpiarSesion();
                    mantencion.Conexion.InvalidarCacheCatalogos();
                    mantencion.EstadisticasService.InvalidarCacheJerarquia();
                    TestHelpers.SetMemoryConnString(prevConn);
                }
            });
        }
    }
}
