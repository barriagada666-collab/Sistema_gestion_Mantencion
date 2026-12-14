using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using iTextSharp.text.pdf;
using Microsoft.Data.SqlClient;
using Xunit;
using Excel = Microsoft.Office.Interop.Excel;

namespace mantencion.Tests
{
    [Collection("SerialWinForms")]
    public class ExportDateIntegrityTests
    {
        [Fact]
        public void DateExportHelpers_NeverInvertMonthDay_UnderEnUsAndEsCl()
        {
            CultureInfo prev = Thread.CurrentThread.CurrentCulture;
            CultureInfo prevUi = Thread.CurrentThread.CurrentUICulture;
            try
            {
                foreach (string cultureName in new[] { "en-US", "es-CL" })
                {
                    var ci = new CultureInfo(cultureName);
                    Thread.CurrentThread.CurrentCulture = ci;
                    Thread.CurrentThread.CurrentUICulture = ci;

                    DateTime dtParsed = DateTime.MinValue;
                    bool tieneHora = false;

                    // 1. DateTime values (e.g., INF_OT_2 Fecha/Hora_Inicio 11-12-2026 08:25)
                    Assert.True(mantencion.Utilitarios.TryParseFechaParaExportExcel(new DateTime(2026, 12, 11, 8, 25, 0), ref dtParsed, ref tieneHora));
                    Assert.Equal(new DateTime(2026, 12, 11, 8, 25, 0), dtParsed);
                    Assert.True(tieneHora);

                    // 2. Ambiguous dd-MM-yyyy strings (11-12-2026 = Dec 11, 01-05-2026 = May 1)
                    bool esFecha = false;
                    object oaDec11 = mantencion.Utilitarios.PrepararValorExcelCom("11-12-2026 08:25:00", ref esFecha, ref tieneHora);
                    Assert.True(esFecha);
                    Assert.True(tieneHora);
                    Assert.IsType<double>(oaDec11);
                    Assert.Equal(new DateTime(2026, 12, 11, 8, 25, 0), DateTime.FromOADate((double)oaDec11));

                    object oaMay1 = mantencion.Utilitarios.PrepararValorExcelCom("01-05-2026", ref esFecha, ref tieneHora);
                    Assert.True(esFecha);
                    Assert.False(tieneHora);
                    Assert.Equal(new DateTime(2026, 5, 1), DateTime.FromOADate((double)oaMay1));

                    object oaMidnightStr = mantencion.Utilitarios.PrepararValorExcelCom("11-12-2026 0:00:00", ref esFecha, ref tieneHora);
                    Assert.True(esFecha);
                    Assert.False(tieneHora);
                    Assert.Equal(new DateTime(2026, 12, 11), DateTime.FromOADate((double)oaMidnightStr));

                    object oaDec14 = mantencion.Utilitarios.PrepararValorExcelCom("14-12-2026 10:30", ref esFecha, ref tieneHora);
                    Assert.True(esFecha);
                    Assert.True(tieneHora);
                    Assert.Equal(new DateTime(2026, 12, 14, 10, 30, 0), DateTime.FromOADate((double)oaDec14));

                    // 3. Reject pure time strings, 8-digit IDs, short codes and Excel formulas
                    foreach (string nonDate in new[] { "07:16:25", "20261211", "450299", "12-10", "12-10-01", "=CMD()", "+11-12-2026" })
                    {
                        bool fNon = false, hNon = false;
                        object vNon = mantencion.Utilitarios.PrepararValorExcelCom(nonDate, ref fNon, ref hNon);
                        Assert.False(fNon);
                        Assert.IsType<string>(vNon);
                    }

                    // 4. Time parser & PDF formatter invariant under en-US
                    TimeSpan ts = TimeSpan.Zero;
                    Assert.True(mantencion.Utilitarios.TryParseHoraSegura("08:25:00", ref ts));
                    Assert.Equal(new TimeSpan(8, 25, 0), ts);

                    Assert.Equal("11-12-2026 08:25", mantencion.Utilitarios.FormatearValorParaPdfOTexto(new DateTime(2026, 12, 11, 8, 25, 0), "Fecha/Hora_Inicio"));
                    Assert.Equal("14-12-2026", mantencion.Utilitarios.FormatearValorParaPdfOTexto(new DateTime(2026, 12, 14, 0, 0, 0), "Fecha"));
                    Assert.Equal("11-12-2026", mantencion.Utilitarios.FormatearValorParaPdfOTexto("11-12-2026", "Fecha Operación"));
                }
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = prev;
                Thread.CurrentThread.CurrentUICulture = prevUi;
            }
        }

        [Fact]
        public void NativeSpreadsheetMlAndPdf_PreserveExactIsoDatesAndFormatting_UnderEnUsCulture()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), $"mant_offline_exp_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
            CultureInfo prev = Thread.CurrentThread.CurrentCulture;

            try
            {
                TestHelpers.RunInSta(() =>
                {
                    Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                    using var dgv = new DataGridView();
                    var dt = new DataTable();
                    dt.Columns.Add("N_OT", typeof(int));
                    dt.Columns.Add("Fecha/Hora_Inicio", typeof(DateTime));
                    dt.Columns.Add("Fecha_Texto", typeof(string));
                    dt.Columns.Add("Detencion_Hrs", typeof(decimal));
                    dt.Columns.Add("Descripcion", typeof(string));

                    dt.Rows.Add(450301, new DateTime(2026, 12, 11, 8, 25, 0), "01-05-2026", 74.10m, "=CMD()");
                    dt.Rows.Add(450492, new DateTime(2026, 12, 14, 8, 5, 0), "14-12-2026", 1.90m, "Normal text");

                    dgv.DataSource = dt;
                    dgv.BindingContext = new BindingContext();

                    string xlsPath = Path.Combine(tempDir, "nativo.xls");
                    var hojas = new[] { new KeyValuePair<string, DataGridView>("Informe OT", dgv) };
                    Assert.True(mantencion.Utilitarios.ExportarGrillasAExcelNativoARuta(hojas, xlsPath, "PRUEBA FECHAS", "Periodo test", true));
                    Assert.True(File.Exists(xlsPath));

                    XNamespace ss = "urn:schemas-microsoft-com:office:spreadsheet";
                    XDocument xdoc = XDocument.Load(xlsPath);
                    var dataNodes = xdoc.Descendants(ss + "Data").ToList();
                    Assert.Contains(dataNodes, n => (string)n.Attribute(ss + "Type") == "DateTime" && n.Value == "2026-12-11T08:25:00.000");
                    Assert.Contains(dataNodes, n => (string)n.Attribute(ss + "Type") == "DateTime" && n.Value == "2026-12-14T08:05:00.000");
                    Assert.Contains(dataNodes, n => (string)n.Attribute(ss + "Type") == "DateTime" && n.Value == "2026-05-01T00:00:00.000");
                    Assert.Contains(dataNodes, n => (string)n.Attribute(ss + "Type") == "Number" && n.Value == "450301");
                    Assert.Contains(dataNodes, n => (string)n.Attribute(ss + "Type") == "String" && n.Value == "'=CMD()");

                    string pdfPath = Path.Combine(tempDir, "nativo.pdf");
                    Assert.True(mantencion.Utilitarios.ExportarGrillaAPdf(dgv, pdfPath, "INFORME TEST FECHAS", "Periodo test"));
                    Assert.True(File.Exists(pdfPath));
                    using var pdf = new PdfReader(pdfPath);
                    string pdfTxt = ExtractPdfStrings(pdf, 1);
                    Assert.Contains("11-12-2026 08:25", pdfTxt);
                    Assert.Contains("14-12-2026 08:05", pdfTxt);
                    Assert.Contains("01-05-2026", pdfTxt);
                    Assert.DoesNotContain("12/11/2026", pdfTxt);
                    Assert.DoesNotContain("01/05/2026", pdfTxt);
                    // Offline verification of all 7 BIFF8 (.xls) templates without requiring Microsoft Excel COM (validated via COM in live suite)
                    string tplRoot = Path.Combine(TestHelpers.FindRepoRoot(), "mantencion", "plantillas");
                    byte[] oleHeader = { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 };
                    foreach (string tplName in new[] {
                        "inf_ot.xls",
                        "inf_auditoria.xls",
                        "inf_estadistico.xls",
                        "inf_listado_ciclo_mp.xls",
                        "inf_datos_tecnicos.xls",
                        "inf_MP.xls",
                        "InfGantt.xls"
                    })
                    {
                        string tplPath = Path.Combine(tplRoot, tplName);
                        Assert.True(File.Exists(tplPath), $"Falta plantilla oficial: {tplName}");
                        byte[] rawTpl = File.ReadAllBytes(tplPath);
                        Assert.True(rawTpl.Length >= 50000, $"Plantilla inesperadamente pequeña: {tplName}");
                        Assert.Equal(oleHeader, rawTpl.Take(8).ToArray());
                        Assert.DoesNotContain("dd-mm-yy;@", System.Text.Encoding.Latin1.GetString(rawTpl), StringComparison.OrdinalIgnoreCase);
                        Assert.DoesNotContain("dd-mm-yy;@", System.Text.Encoding.Unicode.GetString(rawTpl), StringComparison.OrdinalIgnoreCase);
                    }
                });
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = prev;
                try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
            }
        }

        [Fact]
        [Trait("Category", "RequiresSqlServer")]
        public void LiveDb_AllExcelAndPdfExports_PreserveExactDatesInExcelCom_UnderEnUsCulture()
        {
            if (Type.GetTypeFromProgID("Excel.Application") == null)
            {
                throw new InvalidOperationException("Se esperaba Microsoft Excel instalado en el equipo local para auditar exportaciones COM reales.");
            }

            string prevConn = TestHelpers.GetCachedConnString();
            CultureInfo prevCulture = Thread.CurrentThread.CurrentCulture;
            string tempDir = Path.Combine(Path.GetTempPath(), $"mant_com_verify_{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);

            try
            {
                TestHelpers.RunInSta(() =>
                {
                    // Simulate worst-case US culture to prove Excel COM LCID=1033 cannot invert dates anymore
                    Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                    TestHelpers.SetMemoryConnString(TestHelpers.ProdConn);

                    DateTime fIni = new DateTime(2026, 12, 11);
                    DateTime fFin = new DateTime(2026, 12, 14);
                    object myForms = typeof(mantencion.FrmResumenes).Assembly
                        .GetType("mantencion.My.MyProject", true)
                        .GetProperty("Forms", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)
                        .GetValue(null);

                    // =========================================================================
                    // 1. INFORME OT (PLANTA PE, 11-12-2026 .. 14-12-2026 — exact reported case)
                    // =========================================================================
                    var otSvc = new mantencion.OT();
                    int opcOt = 4;
                    using var dsOtBox = new DataSet();
                    DataSet dsOt = dsOtBox;
                    otSvc.infOt("2", "0", fIni, fFin, "", "", ref opcOt, "", "", ref dsOt);
                    Assert.True(dsOt.Tables.Count > 0 && dsOt.Tables[0].Rows.Count >= 10, "Se esperaban filas reales de PLANTA PE para 11-12-2026..14-12-2026.");
                    DataTable dtOt = dsOt.Tables[0];

                    string otXls = Path.Combine(tempDir, "inf_ot_real.xls");
                    string otPdf = Path.Combine(tempDir, "inf_ot_real.pdf");
                    using (var gOt = CrearGrillaBind(dtOt))
                    {
                        DataGridView gOtRef = gOt;
                        otSvc.exportarInfOtExcel(ref gOtRef, fIni, fFin, "PLANTA PE", otXls);
                        Assert.True(File.Exists(otXls));
                        otSvc.exportarInfOtPDF(ref gOtRef, fIni, fFin, "PLANTA PE", otPdf);
                        Assert.True(File.Exists(otPdf));

                        InspectWithExcelCom(otXls, (wb) =>
                        {
                            var ws = (Excel.Worksheet)wb.Sheets[1];
                            AssertExcelDateCell(ws, 5, 6, 2026, 12, 11, false, "InfOT Desde F5");
                            AssertExcelDateCell(ws, 6, 6, 2026, 12, 14, false, "InfOT Hasta F6");

                            double[] expectedWidths = { 9, 30, 30, 20, 20, 12, 12, 60, 18, 18, 18, 18, 18, 18, 18 };
                            for (int c = 1; c <= 15; c++)
                            {
                                double actualW = Convert.ToDouble(((Excel.Range)ws.Columns[c]).ColumnWidth);
                                Assert.Equal(expectedWidths[c - 1], actualW, 1);
                            }

                            int filaFinOt = 9 + dtOt.Rows.Count;
                            Assert.Equal($"$A$1:$O${filaFinOt}", Convert.ToString(ws.PageSetup.PrintArea));
                            Assert.Equal("$1:$9", Convert.ToString(ws.PageSetup.PrintTitleRows));
                            Assert.Equal(1, Convert.ToInt32(ws.PageSetup.FitToPagesWide));
                            Assert.False(Convert.ToBoolean(ws.PageSetup.FitToPagesTall));

                            bool checkedOt450301 = false;
                            for (int r = 10; r <= filaFinOt; r++)
                            {
                                double rowH = Convert.ToDouble(((Excel.Range)ws.Rows[r]).RowHeight);
                                Assert.True(rowH >= 33.0, $"InfOT Fila {r} RowHeight={rowH} debe ser >= 33.");
                                var cellA = (Excel.Range)ws.Cells[r, 1];
                                var cellH = (Excel.Range)ws.Cells[r, 8];
                                Assert.Equal("Arial", Convert.ToString(cellA.Font.Name));
                                Assert.Equal(12.0, Convert.ToDouble(cellA.Font.Size));
                                Assert.Equal(-4108, Convert.ToInt32(cellA.HorizontalAlignment));
                                Assert.Equal(-4108, Convert.ToInt32(cellA.VerticalAlignment));
                                Assert.Equal("Arial", Convert.ToString(cellH.Font.Name));
                                Assert.Equal(12.0, Convert.ToDouble(cellH.Font.Size));
                                Assert.Equal(-4108, Convert.ToInt32(cellH.VerticalAlignment));

                                AssertExcelDateCell(ws, r, 4, 2026, 12, null, true, $"InfOT Fila {r} Inicio");
                                int numOt = Convert.ToInt32(((Excel.Range)ws.Cells[r, 1]).Value2);
                                if (numOt == 450301)
                                {
                                    AssertExcelDateCell(ws, r, 4, 2026, 12, 11, true, "OT 450301 Inicio");
                                    AssertExcelDateCell(ws, r, 5, 2026, 12, 14, true, "OT 450301 Fin");
                                    checkedOt450301 = true;
                                }
                            }
                            Assert.True(checkedOt450301, "OT 450301 debe existir en el rango real exportado.");
                        });

                        using (var pdf = new PdfReader(otPdf))
                        {
                            Assert.True(pdf.NumberOfPages >= 2, $"El PDF InfOT real con RowHeight>=33 debe fluir en >=2 páginas sin minimizar (páginas={pdf.NumberOfPages}).");
                            var pageSize = pdf.GetPageSizeWithRotation(1);
                            Assert.True(pageSize.Width > pageSize.Height, $"El PDF InfOT debe estar en orientación horizontal (Width={pageSize.Width}, Height={pageSize.Height}).");
                            Assert.True(new FileInfo(otPdf).Length > 10000, "El PDF InfOT generado por Excel COM está vacío o corrupto.");
                        }

                        string otFallbackPdf = Path.Combine(tempDir, "inf_ot_fallback.pdf");
                        var infOtReport = new mantencion.InfOt
                        {
                            Titulo = "INFORME DE ÓRDENES DE TRABAJO (OT)",
                            Planta = "PLANTA PE",
                            Subtitulo = "Desde: 11-12-2026 | Hasta: 14-12-2026",
                            DataSource = dtOt
                        };
                        infOtReport.ExportarPDF(otFallbackPdf);
                        Assert.True(File.Exists(otFallbackPdf));
                        using (var pdfFb = new PdfReader(otFallbackPdf))
                        {
                            Assert.True(pdfFb.NumberOfPages >= 1);
                            string pTxt = ExtractPdfStrings(pdfFb, 1);
                            Assert.Contains("11-12-2026 08:25", pTxt);
                            Assert.Contains("14-12-2026 10:30", pTxt);
                            Assert.DoesNotContain("12-11-2026", pTxt);
                            Assert.DoesNotContain("12/11/2026", pTxt);
                        }
                    }

                    // =========================================================================
                    // 2. AUDITORÍA (varchar 'dd-MM-yyyy' from INF_AUDITORIA + stats sheet)
                    // =========================================================================
                    var dsAud = new DataSet();
                    using (var cnx = new SqlConnection(TestHelpers.ProdConn))
                    {
                        cnx.Open();
                        using var cmd = new SqlCommand("INF_AUDITORIA", cnx) { CommandType = CommandType.StoredProcedure };
                        mantencion.Utilitarios.AgregarParametroFecha(cmd, "@fecha_inicio", fIni);
                        mantencion.Utilitarios.AgregarParametroFecha(cmd, "@fecha_fin", mantencion.Utilitarios.SafeSqlDateEnd(fFin));
                        using var da = new SqlDataAdapter(cmd);
                        da.Fill(dsAud);
                    }
                    Assert.True(dsAud.Tables.Count > 0 && dsAud.Tables[0].Rows.Count > 0);
                    var dsStats = new DataSet();
                    var dtPorFecha = new DataTable("Operaciones Por Fecha");
                    dtPorFecha.Columns.Add("Fecha", typeof(string));
                    dtPorFecha.Columns.Add("Cantidad", typeof(int));
                    dtPorFecha.Rows.Add("11-12-2026", 10);
                    dtPorFecha.Rows.Add("14-12-2026", 5);
                    dsStats.Tables.Add(dtPorFecha);

                    string audXls = Path.Combine(tempDir, "inf_auditoria_real.xls");
                    var infSvc = new mantencion.Informes();
                    using (var gAud = CrearGrillaBind(dsAud.Tables[0]))
                    {
                        infSvc.expInfAuditoria(gAud, fIni, fFin, null, true, dsStats, audXls);
                        Assert.True(File.Exists(audXls));
                        InspectWithExcelCom(audXls, wb =>
                        {
                            var ws = (Excel.Worksheet)wb.Sheets[1];
                            AssertExcelDateCell(ws, 5, 6, 2026, 12, 11, false, "Auditoria Desde F5");
                            AssertExcelDateCell(ws, 6, 6, 2026, 12, 14, false, "Auditoria Hasta F6");
                            int checkCount = Math.Min(15, dsAud.Tables[0].Rows.Count);
                            for (int i = 0; i < checkCount; i++)
                            {
                                AssertExcelDateCell(ws, 9 + i, 6, 2026, 12, null, false, $"Auditoria Fila {9 + i}");
                            }
                            var wsSt = (Excel.Worksheet)wb.Sheets["Resumen Estadístico"];
                            AssertExcelDateCell(wsSt, 7, 1, 2026, 12, 11, false, "Auditoria Stats 11-12-2026");
                            AssertExcelDateCell(wsSt, 8, 1, 2026, 12, 14, false, "Auditoria Stats 14-12-2026");
                        });
                    }

                    // =========================================================================
                    // 3. LISTADO CICLOS MP VARIAS MÁQUINAS (varchar 'dd-MM-yyyy' strings)
                    // =========================================================================
                    var mpSvc = new mantencion.MantPreventiva();
                    var dsCiclos = new DataSet();
                    mpSvc.InfCiclosMaquinasMp("1", new DateTime(2025, 1, 1), fFin, "Todos", ref dsCiclos);
                    if (dsCiclos.Tables.Count > 0 && dsCiclos.Tables[0].Rows.Count > 0)
                    {
                        string cicXls = Path.Combine(tempDir, "inf_listado_ciclo_real.xls");
                        using var gCic = CrearGrillaBind(dsCiclos.Tables[0]);
                        infSvc.expInfListadoCiclo(gCic, new DateTime(2025, 1, 1), fFin, cicXls);
                        Assert.True(File.Exists(cicXls));
                        InspectWithExcelCom(cicXls, wb =>
                        {
                            var ws = (Excel.Worksheet)wb.Sheets[1];
                            AssertExcelDateCell(ws, 6, 4, 2025, 1, 1, false, "Listado Ciclo Desde");
                            AssertExcelDateCell(ws, 7, 4, 2026, 12, 14, false, "Listado Ciclo Hasta");
                            var rawDt = dsCiclos.Tables[0].Rows[0]["Fecha Inicio"].ToString();
                            DateTime expectedF = DateTime.MinValue;
                            if (mantencion.Utilitarios.TryParseFechaExactaSeguro(rawDt, ref expectedF))
                            {
                                AssertExcelDateCell(ws, 11, 6, expectedF.Year, expectedF.Month, expectedF.Day, false, "Listado Ciclo Fila 11 Inicio");
                            }
                        });
                    }

                    // =========================================================================
                    // 4. ESTADÍSTICO OT (FrmResumenes -> OT Por Día DateTime)
                    // =========================================================================
                    var frmRes = (mantencion.FrmResumenes)myForms.GetType().GetProperty("FrmResumenes").GetValue(myForms);
                    frmRes.StartPosition = FormStartPosition.Manual;
                    frmRes.Location = new System.Drawing.Point(-4000, -4000);
                    frmRes.Show();
                    try
                    {
                        LlenarGrillaTest((DataGridView)frmRes.Controls.Find("grillaOtPorTurno", true)[0], new[] { ("Turno", typeof(string)), ("Cantidad OTs", typeof(int)) }, new object[] { "Mañana", 20 });
                        LlenarGrillaTest((DataGridView)frmRes.Controls.Find("grillaOtPorDia", true)[0], new[] { ("Fecha", typeof(object)), ("Cantidad OTs", typeof(int)) },
                            new object[] { "11-12-2026 0:00:00", 65 },
                            new object[] { new DateTime(2026, 12, 12), 4 },
                            new object[] { new DateTime(2026, 12, 14), 26 });
                        LlenarGrillaTest((DataGridView)frmRes.Controls.Find("grillaTotalesPeriodo", true)[0], new[] { ("Estado", typeof(string)), ("Cantidad OTs", typeof(int)) }, new object[] { "Cerrada", 90 });
                        LlenarGrillaTest((DataGridView)frmRes.Controls.Find("grillaOtRecibidaPor", true)[0], new[] { ("Recibido Por", typeof(string)), ("Cantidad OTs", typeof(int)) }, new object[] { "MSILVA", 12 });
                        LlenarGrillaTest((DataGridView)frmRes.Controls.Find("grillaOtCerradaPorTec", true)[0], new[] { ("Técnico / Personal", typeof(string)), ("OTs Cerradas", typeof(int)) }, new object[] { "CPEREZ", 15 });
                        LlenarGrillaTest((DataGridView)frmRes.Controls.Find("grillaOtPorTipoFalla", true)[0], new[] { ("Tipo de Trabajo / Falla", typeof(string)), ("Cantidad OTs", typeof(int)) }, new object[] { "Mecánica", 70 });

                        string estXls = Path.Combine(tempDir, "inf_estadistico_real.xls");
                        infSvc.expInfEstadistica(fIni, fFin, estXls);
                        Assert.True(File.Exists(estXls));
                        InspectWithExcelCom(estXls, wb =>
                        {
                            var ws = (Excel.Worksheet)wb.Sheets[1];
                            AssertExcelDateCell(ws, 4, 7, 2026, 12, 11, false, "Estadistico Desde G4");
                            AssertExcelDateCell(ws, 5, 7, 2026, 12, 14, false, "Estadistico Hasta G5");
                            // Top block inserted 1 row so bottom block shifted from 14 -> 15
                            int rDia = FindRowWithDateYear(ws, 5, 10, 25, 2026, 12, 11);
                            Assert.True(rDia >= 10, "No se encontró fila '11-12-2026' real en OT Por Día.");
                            AssertExcelDateCell(ws, rDia, 5, 2026, 12, 11, false, "OT Por Día 11-12-2026");
                            AssertExcelDateCell(ws, rDia + 1, 5, 2026, 12, 12, false, "OT Por Día 12-12-2026");
                            AssertExcelDateCell(ws, rDia + 2, 5, 2026, 12, 14, false, "OT Por Día 14-12-2026");
                        });
                    }
                    finally
                    {
                        frmRes.Close();
                    }

                    // =========================================================================
                    // 5. MANTENCIÓN PREVENTIVA + CARTA GANTT (ambiguous string dates)
                    // =========================================================================
                    var gMp = new DataGridView();
                    gMp.Columns.Add("ID MP", "ID MP");
                    gMp.Columns.Add("Frecuencia(Hrs)", "Frecuencia(Hrs)");
                    gMp.Columns.Add("Tiempo Aviso(Hrs)", "Tiempo Aviso(Hrs)");
                    gMp.Columns.Add("Estado", "Estado");
                    gMp.Columns.Add("Fecha Creación", "Fecha Creación");
                    gMp.Columns.Add("Tipo", "Tipo");
                    gMp.Rows.Add("1351", "24", "4", "Activa", "11-12-2026 08:15:00", "Mecánica");
                    gMp.BindingContext = new BindingContext();
                    gMp.CurrentCell = gMp.Rows[0].Cells[0];

                    var gCicMp = new DataGridView();
                    gCicMp.Columns.Add("ID Ciclo", "ID Ciclo");
                    gCicMp.Columns.Add("Fecha / Hora Inicio", "Fecha / Hora Inicio");
                    gCicMp.Columns.Add("Fecha / Hora Termino", "Fecha / Hora Termino");
                    gCicMp.Columns.Add("Duración(Hrs)", "Duración(Hrs)");
                    gCicMp.Columns.Add("Observación", "Observación");
                    gCicMp.Columns.Add("Estado", "Estado");
                    gCicMp.Rows.Add("1", "11-12-2026 08:00:00", "14-12-2026 17:30:00", "81.5", "Mantención Trimestral", "Terminado");
                    gCicMp.BindingContext = new BindingContext();
                    gCicMp.CurrentCell = gCicMp.Rows[0].Cells[0];

                    using (gMp)
                    using (gCicMp)
                    using (var gTr = new DataGridView())
                    using (var gPer = new DataGridView())
                    using (var gTp = new DataGridView())
                    using (var gIns = new DataGridView())
                    {
                        gTr.Columns.Add("M", "M"); gTr.Columns.Add("D", "D"); gTr.Columns.Add("T", "T"); gTr.Columns.Add("O", "O");
                        gTr.Rows.Add("MOD1", "Ajuste", "30", "OK");
                        gTr.BindingContext = new BindingContext();

                        string mpXls = Path.Combine(tempDir, "inf_MP_real.xls");
                        DataGridView gMpRef = gMp;
                        DataGridView gCicRef = gCicMp;
                        DataGridView gTrRef = gTr;
                        mpSvc.exportarInfMpExcel(ref gMpRef, ref gCicRef, ref gTrRef, gPer, gTp, gIns, "AMUTEC 6", mpXls);
                        Assert.True(File.Exists(mpXls));
                        InspectWithExcelCom(mpXls, wb =>
                        {
                            var ws = (Excel.Worksheet)wb.Sheets[1];
                            AssertExcelDateCell(ws, 5, 9, 2026, 12, 11, true, "InfMP Fecha Creación I5");
                            AssertExcelDateCell(ws, 9, 5, 2026, 12, 11, true, "InfMP Inicio E9");
                            AssertExcelDateCell(ws, 9, 8, 2026, 12, 14, true, "InfMP Termino H9");
                        });

                        string ganttXlsx = Path.Combine(tempDir, "InfGantt_real.xlsx");
                        var regsGantt = new List<mantencion.FrmCartaGantt.RegistroCicloGantt>
                        {
                            new mantencion.FrmCartaGantt.RegistroCicloGantt
                            {
                                IdMant = 1351, IdCiclo = 1, IdNodo = 1, ItemMaquina = "AMUTEC 6",
                                Seccion = "SELLADO", TipoMp = "Mecánica", Estado = "Terminado",
                                Observacion = "Ciclo Diciembre", Duracion = 81.5,
                                FechaInicio = new DateTime(2026, 12, 11, 8, 0, 0),
                                FechaTermino = new DateTime(2026, 12, 14, 17, 30, 0)
                            }
                        };
                        infSvc.ExportarCartaGanttExcel(regsGantt, gMp, "AMUTEC 6", "11-12-2026", "14-12-2026", false, true, ganttXlsx);
                        Assert.True(File.Exists(ganttXlsx));
                        InspectWithExcelCom(ganttXlsx, wb =>
                        {
                            var ws1 = (Excel.Worksheet)wb.Sheets[1];
                            AssertExcelDateCell(ws1, 6, 9, 2026, 12, 11, true, "Gantt Fecha Creacion I6");
                            AssertExcelDateCell(ws1, 12, 5, 2026, 12, 11, true, "Gantt Inicio E12");
                            AssertExcelDateCell(ws1, 12, 6, 2026, 12, 14, true, "Gantt Termino F12");
                        });
                    }

                    // =========================================================================
                    // 6. SPREADSHEETML (.xls) OPENED IN REAL EXCEL COM (never flips dd-MM)
                    // =========================================================================
                    string nativoComXls = Path.Combine(tempDir, "spreadsheetml_com.xls");
                    using (var gNat = new DataGridView())
                    {
                        gNat.Columns.Add("Fecha", "Fecha Ingreso");
                        gNat.Columns.Add("FechaHora", "Fecha/Hora Evento");
                        gNat.Rows.Add("01-05-2026", new DateTime(2026, 12, 11, 8, 25, 0));
                        gNat.BindingContext = new BindingContext();
                        var hojasNat = new[] { new KeyValuePair<string, DataGridView>("Datos", gNat) };
                        Assert.True(mantencion.Utilitarios.ExportarGrillasAExcelNativoARuta(hojasNat, nativoComXls, "SPREADSHEETML TEST", "", true));
                        InspectWithExcelCom(nativoComXls, wb =>
                        {
                            var ws = (Excel.Worksheet)wb.Sheets[1];
                            AssertExcelDateCell(ws, 5, 1, 2026, 5, 1, false, "SpreadsheetML 01-05-2026");
                            AssertExcelDateCell(ws, 5, 2, 2026, 12, 11, true, "SpreadsheetML 11-12-2026 08:25");
                        });
                    }
                    // Offline verification of all 7 BIFF8 (.xls) templates without requiring Microsoft Excel COM (validated via COM in live suite)
                    string tplRoot = Path.Combine(TestHelpers.FindRepoRoot(), "mantencion", "plantillas");
                    byte[] oleHeader = { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 };
                    foreach (string tplName in new[] {
                        "inf_ot.xls",
                        "inf_auditoria.xls",
                        "inf_estadistico.xls",
                        "inf_listado_ciclo_mp.xls",
                        "inf_datos_tecnicos.xls",
                        "inf_MP.xls",
                        "InfGantt.xls"
                    })
                    {
                        string tplPath = Path.Combine(tplRoot, tplName);
                        Assert.True(File.Exists(tplPath), $"Falta plantilla oficial: {tplName}");
                        byte[] rawTpl = File.ReadAllBytes(tplPath);
                        Assert.True(rawTpl.Length >= 50000, $"Plantilla inesperadamente pequeña: {tplName}");
                        Assert.Equal(oleHeader, rawTpl.Take(8).ToArray());
                        Assert.DoesNotContain("dd-mm-yy;@", System.Text.Encoding.Latin1.GetString(rawTpl), StringComparison.OrdinalIgnoreCase);
                        Assert.DoesNotContain("dd-mm-yy;@", System.Text.Encoding.Unicode.GetString(rawTpl), StringComparison.OrdinalIgnoreCase);
                    }
                });
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = prevCulture;
                TestHelpers.SetMemoryConnString(prevConn);
                try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
            }
        }

        private static string ExtractPdfStrings(PdfReader reader, int pageNum)
        {
            byte[] content = reader.GetPageContent(pageNum);
            return System.Text.Encoding.Latin1.GetString(content);
        }

        private static DataGridView CrearGrillaBind(DataTable dt)
        {
            var g = new DataGridView { AllowUserToAddRows = false, DataSource = dt, BindingContext = new BindingContext() };
            return g;
        }

        private static void LlenarGrillaTest(DataGridView g, (string name, Type type)[] cols, params object[][] rows)
        {
            g.DataSource = null;
            g.Columns.Clear();
            var dt = new DataTable();
            foreach (var c in cols) dt.Columns.Add(c.name, c.type);
            foreach (var r in rows) dt.Rows.Add(r);
            g.DataSource = dt;
            if (g.BindingContext == null) g.BindingContext = new BindingContext();
        }

        private static void InspectWithExcelCom(string filePath, Action<Excel.Workbook> verify)
        {
            Excel.Application app = null;
            Excel.Workbook wb = null;
            try
            {
                app = new Excel.Application { Visible = false, DisplayAlerts = false };
                wb = app.Workbooks.Open(filePath, ReadOnly: true);
                verify(wb);
            }
            finally
            {
                mantencion.Utilitarios.LiberarExcel(ref wb, ref app);
            }
        }

        private static int FindRowWithDateYear(Excel.Worksheet ws, int col, int rStart, int rEnd, int y, int m, int d)
        {
            for (int r = rStart; r <= rEnd; r++)
            {
                object v2 = ((Excel.Range)ws.Cells[r, col]).Value2;
                if (v2 is double oa && oa > 1.0)
                {
                    DateTime dt = DateTime.FromOADate(oa);
                    if (dt.Year == y && dt.Month == m && dt.Day == d) return r;
                }
            }
            return -1;
        }

        private static void AssertExcelDateCell(Excel.Worksheet ws, int row, int col, int expectedYear, int expectedMonth, int? expectedDay, bool expectTimeFormat, string context)
        {
            Excel.Range rng = (Excel.Range)ws.Cells[row, col];
            object v2 = rng.Value2;
            string nf = Convert.ToString(rng.NumberFormat) ?? "";
            string disp = Convert.ToString(rng.Text) ?? "";

            Assert.True(v2 is double, $"{context}: se esperaba OADate numérico en Excel ({row},{col}), encontrado {v2?.GetType().Name ?? "null"} = '{v2}' (NF='{nf}', Text='{disp}').");
            DateTime actual = DateTime.FromOADate((double)v2);
            Assert.Equal(expectedYear, actual.Year);
            Assert.Equal(expectedMonth, actual.Month);
            if (expectedDay.HasValue)
            {
                Assert.Equal(expectedDay.Value, actual.Day);
            }
            Assert.DoesNotContain("###", disp);
            Assert.DoesNotContain("m/d/yyyy", nf, StringComparison.OrdinalIgnoreCase);
            if (expectTimeFormat)
            {
                Assert.Contains("hh:mm", nf, StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                Assert.Contains("dd-mm-yyyy", nf, StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
