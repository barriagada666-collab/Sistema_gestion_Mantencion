using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ClosedXML.Excel;
using iTextSharp.text.pdf;
using Xunit;

namespace mantencion.Tests
{
    [Collection("SerialWinForms")]
    public class ExportDateIntegrityTests
    {
        private static string LeerTextoPdfCompleto(string rutaPdf)
        {
            var sb = new StringBuilder();
            using var reader = new PdfReader(rutaPdf);
            for (int p = 1; p <= reader.NumberOfPages; p++)
            {
                byte[] bytes = reader.GetPageContent(p);
                sb.AppendLine(Encoding.Latin1.GetString(bytes));
            }
            return sb.ToString();
        }

        [Fact]
        public void ExportDateIntegrity_InfOtXlsxAndPdf_EnUsAndEsCl()
        {
            CultureInfo prev = Thread.CurrentThread.CurrentCulture;
            var temps = new List<string>();
            TestHelpers.RunInSta(() =>
            {
                try
                {
                    foreach (string cultureName in new[] { "en-US", "es-CL" })
                    {
                        Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);
                        var dt = new DataTable();
                        dt.Columns.Add("N° OT", typeof(string));
                        dt.Columns.Add("Seccion", typeof(string));
                        dt.Columns.Add("Item/Maquina", typeof(string));
                        dt.Columns.Add("Fecha/Hora Inicio", typeof(string));
                        dt.Columns.Add("Fecha/Hora Fin", typeof(string));
                        dt.Columns.Add("Detencion(Hrs)", typeof(double));
                        dt.Columns.Add("Detencion", typeof(string));
                        dt.Columns.Add("Descripcion_Breve", typeof(string));
                        dt.Columns.Add("Tipo_Trabajo", typeof(string));
                        dt.Columns.Add("Solicitado_Por", typeof(string));
                        dt.Columns.Add("Recibido_Por", typeof(string));
                        dt.Columns.Add("Cerrada_Por", typeof(string));
                        dt.Columns.Add("Personal_1", typeof(string));
                        dt.Columns.Add("Personal_2", typeof(string));
                        dt.Columns.Add("Personal_3", typeof(string));

                        dt.Rows.Add("450299", "SELLADO", "AMUTEC 6", "14-12-2026 08:30", "14-12-2026 11:45", 3.25, "SI", "Perno rodado en polea motriz", "Mecánica", "DARAYA", "MSILVA", "DARAYA", "EPOGGI", "MCARTER", "");
                        dt.Rows.Add("450300", "EXTRUSION", "E-327", "03-12-2026 00:15", "03-12-2026 01:30", 1.25, "SI", "Falla sensor temperatura =CMD()", "Eléctrica", "JVILCHES", "BBOUSEK", "JVILCHES", "RJAMETT", "", "");

                        using var dgv = new DataGridView { DataSource = dt };
                        using var fTmp = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) };
                        fTmp.Controls.Add(dgv);
                        fTmp.Show();
                        Application.DoEvents();

                        string xlsxPath = Path.Combine(Path.GetTempPath(), $"inf_ot_qa_{cultureName}_{Guid.NewGuid():N}.xlsx");
                        string pdfPath = Path.Combine(Path.GetTempPath(), $"inf_ot_qa_{cultureName}_{Guid.NewGuid():N}.pdf");
                        temps.Add(xlsxPath);
                        temps.Add(pdfPath);

                        DateTime fIni = new DateTime(2026, 12, 3);
                        DateTime fFin = new DateTime(2026, 12, 14);
                        bool okX = mantencion.ExportadorXlsxCorporativo.ExportarInfOtXlsx(dgv, fIni, fFin, "PLANTA PE", xlsxPath, true);
                        Assert.True(okX && File.Exists(xlsxPath));

                        using (var wb = new XLWorkbook(xlsxPath))
                        {
                            var ws = wb.Worksheet("Informe OT");
                            Assert.Equal(XLDataType.DateTime, ws.Cell("F5").DataType);
                            Assert.Equal(fIni.Date, ws.Cell("F5").GetDateTime().Date);
                            Assert.Equal("dd-mm-yyyy", ws.Cell("F5").Style.DateFormat.Format);

                            Assert.Equal(XLDataType.DateTime, ws.Cell("D10").DataType);
                            DateTime c10 = ws.Cell("D10").GetDateTime();
                            Assert.Equal(new DateTime(2026, 12, 14, 8, 30, 0), c10);
                            Assert.Equal("dd-mm-yyyy hh:mm", ws.Cell("D10").Style.DateFormat.Format);

                            Assert.Equal(XLDataType.DateTime, ws.Cell("D11").DataType);
                            DateTime c11 = ws.Cell("D11").GetDateTime();
                            Assert.Equal(new DateTime(2026, 12, 3, 0, 15, 0), c11);

                            // Exact InfOT widths & Arial 12pt & >=33pt row height
                            Assert.Equal(9.0, ws.Column(1).Width, 0.2);
                            Assert.Equal(60.0, ws.Column(8).Width, 0.2);
                            Assert.Equal("Arial", ws.Cell("A10").Style.Font.FontName);
                            Assert.Equal(12.0, ws.Cell("A10").Style.Font.FontSize);
                            Assert.True(ws.Row(10).Height >= 33.0);
                            Assert.Equal(XLAlignmentHorizontalValues.Center, ws.Cell("B10").Style.Alignment.Horizontal);
                            Assert.Equal(XLAlignmentVerticalValues.Center, ws.Cell("B10").Style.Alignment.Vertical);

                            // Freeze rows + AutoFilter + PrintSetup A4 Landscape
                            Assert.Equal(9, ws.SheetView.SplitRow);
                            Assert.Equal(XLPaperSize.A4Paper, ws.PageSetup.PaperSize);
                            Assert.Equal(XLPageOrientation.Landscape, ws.PageSetup.PageOrientation);
                            Assert.Equal(1, ws.PageSetup.FirstRowToRepeatAtTop);
                            Assert.Equal(9, ws.PageSetup.LastRowToRepeatAtTop);
                            Assert.True(ws.PageSetup.PrintAreas.Any());
                            Assert.Contains("SUM(", ws.Cell("F12").FormulaA1, StringComparison.OrdinalIgnoreCase);
                        }

                        bool okP = mantencion.ExportadorPdfCorporativo.ExportarDataTableInfOtAPdf(dt, pdfPath, "INFORME DE ÓRDENES DE TRABAJO", "Período: 03-12-2026 al 14-12-2026", "PLANTA PE");
                        Assert.True(okP && File.Exists(pdfPath));
                        using (var rdr = new PdfReader(pdfPath))
                        {
                            var sz = rdr.GetPageSizeWithRotation(1);
                            Assert.True(rdr.NumberOfPages >= 1);
                            Assert.True(sz.Width > sz.Height);
                            string txtPdf = LeerTextoPdfCompleto(pdfPath);
                            Assert.Contains("14-12-2026", txtPdf);
                            Assert.Contains("03-12-2026", txtPdf);
                            Assert.Contains("1 de ", txtPdf);
                        }
                    }
                }
                finally
                {
                    Thread.CurrentThread.CurrentCulture = prev;
                    foreach (string t in temps)
                    {
                        try { if (File.Exists(t)) File.Delete(t); } catch { }
                    }
                }
            });
        }

        [Fact]
        public void AllRemainingReports_XlsxAndA4Pdf_ExportCleanlyWithSharedRules()
        {
            var temps = new List<string>();
            TestHelpers.RunInSta(() =>
            {
                try
                {
                    var inf = new mantencion.Informes();

                    // 1. Listado Ciclos MP (all 11 visible columns + formulas + A4 PDF)
                    var dtCiclo = new DataTable();
                    dtCiclo.Columns.Add("ID Ciclo", typeof(int));
                    dtCiclo.Columns.Add("Sección", typeof(string));
                    dtCiclo.Columns.Add("Item / Máquina", typeof(string));
                    dtCiclo.Columns.Add("Observación", typeof(string));
                    dtCiclo.Columns.Add("Fecha Inicio", typeof(string));
                    dtCiclo.Columns.Add("Fecha Termino", typeof(string));
                    dtCiclo.Columns.Add("Duración(Hrs)", typeof(double));
                    dtCiclo.Columns.Add("ID MP", typeof(int));
                    dtCiclo.Columns.Add("Estado", typeof(string));
                    dtCiclo.Columns.Add("Tipo", typeof(string));
                    dtCiclo.Columns.Add("Fecha Creación", typeof(string));
                    dtCiclo.Rows.Add(10, "SELLADO", "AMUTEC 6", "Revisión completa", "14-12-2026 09:00", "14-12-2026 11:00", 2.0, 1351, "Terminado", "Mecánica", "01-12-2026");

                    using var dgvCiclo = new DataGridView();
                    var chkCol = new DataGridViewCheckBoxColumn { Name = "colSelGantt", HeaderText = "" };
                    dgvCiclo.Columns.Add(chkCol);
                    foreach (DataColumn dc in dtCiclo.Columns)
                        dgvCiclo.Columns.Add(dc.ColumnName, dc.ColumnName);
                    dgvCiclo.Rows.Add(false, 10, "SELLADO", "AMUTEC 6", "Revisión completa", "14-12-2026 09:00", "14-12-2026 11:00", 2.0, 1351, "Terminado", "Mecánica", "01-12-2026");
                    using var fCiclo = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) };
                    fCiclo.Controls.Add(dgvCiclo);
                    fCiclo.Show();
                    Application.DoEvents();

                    string cicloXlsx = Path.Combine(Path.GetTempPath(), $"ciclos_qa_{Guid.NewGuid():N}.xlsx");
                    string cicloPdf = Path.Combine(Path.GetTempPath(), $"ciclos_qa_{Guid.NewGuid():N}.pdf");
                    temps.Add(cicloXlsx);
                    temps.Add(cicloPdf);

                    inf.expInfListadoCiclo(dgvCiclo, new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), cicloXlsx);
                    Assert.True(File.Exists(cicloXlsx));
                    using (var wb = new XLWorkbook(cicloXlsx))
                    {
                        var ws = wb.Worksheet(1);
                        int hdrRow = Enumerable.Range(5, 4).First(r => ws.Cell(r, 1).GetString() == "ID Ciclo");
                        Assert.Equal("ID Ciclo", ws.Cell(hdrRow, 1).GetString());
                        Assert.Equal("ID MP", ws.Cell(hdrRow, 8).GetString());
                        Assert.Equal("Estado", ws.Cell(hdrRow, 9).GetString());
                        Assert.Equal("Tipo", ws.Cell(hdrRow, 10).GetString());
                        Assert.Equal("Fecha Creación", ws.Cell(hdrRow, 11).GetString());
                        Assert.Equal(XLDataType.DateTime, ws.Cell(hdrRow + 1, 5).DataType);
                        Assert.Equal(new DateTime(2026, 12, 14, 9, 0, 0), ws.Cell(hdrRow + 1, 5).GetDateTime());
                    }

                    inf.expInfListadoCicloPDF(dgvCiclo, new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "AMUTEC 6", "Mecánica", cicloPdf, true);
                    Assert.True(File.Exists(cicloPdf));
                    Assert.Contains("AMUTEC 6", LeerTextoPdfCompleto(cicloPdf));

                    // 2. MantPreventiva completa XLSX + PDF
                    var mp = new mantencion.MantPreventiva();
                    string mpXlsx = Path.Combine(Path.GetTempPath(), $"mp_qa_{Guid.NewGuid():N}.xlsx");
                    string mpPdf = Path.Combine(Path.GetTempPath(), $"mp_qa_{Guid.NewGuid():N}.pdf");
                    temps.Add(mpXlsx);
                    temps.Add(mpPdf);
                    using (var gMp = new DataGridView())
                    using (var gCic = new DataGridView())
                    using (var gTarR = new DataGridView())
                    using (var gPer = new DataGridView())
                    using (var gTarP = new DataGridView())
                    using (var gIns = new DataGridView())
                    using (var fMpWrap = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) })
                    {
                        gMp.Columns.Add("ID MP", "ID MP");
                        gMp.Columns.Add("Frec", "Frec");
                        gMp.Columns.Add("Aviso", "Aviso");
                        gMp.Columns.Add("Estado", "Estado");
                        gMp.Columns.Add("Fecha Creación", "Fecha Creación");
                        gMp.Columns.Add("Tipo", "Tipo");
                        gMp.Rows.Add("1351", "720", "48", "Activa", "01-12-2026", "Mecánica");

                        gCic.Columns.Add("ID Ciclo", "ID Ciclo");
                        gCic.Columns.Add("Fecha Inicio", "Fecha Inicio");
                        gCic.Columns.Add("Fecha Termino", "Fecha Termino");
                        gCic.Columns.Add("Duración", "Duración");
                        gCic.Columns.Add("Obs", "Obs");
                        gCic.Columns.Add("Estado", "Estado");
                        gCic.Rows.Add("1", "14-12-2026 08:00", "14-12-2026 12:00", "4", "Lubricación", "Terminado");

                        gTarR.Columns.Add("Tarea", "Tarea");
                        gTarR.Rows.Add("Verificar presión hidráulica");

                        gPer.Columns.Add("Técnico", "Técnico");
                        gPer.Rows.Add("BBOUSEK");

                        gTarP.Columns.Add("Tarea Pend", "Tarea Pend");
                        gIns.Columns.Add("Insumo", "Insumo");
                        gIns.Rows.Add("Filtro aceite");

                        fMpWrap.Controls.AddRange(new Control[] { gMp, gCic, gTarR, gPer, gTarP, gIns });
                        fMpWrap.Show();
                        Application.DoEvents();
                        gMp.CurrentCell = gMp.Rows[0].Cells[0];
                        gCic.CurrentCell = gCic.Rows[0].Cells[0];

                        var refMp = gMp;
                        var refCic = gCic;
                        var refTarR = gTarR;
                        mp.exportarInfMpExcel(ref refMp, ref refCic, ref refTarR, gPer, gTarP, gIns, "AMUTEC 6", mpXlsx);
                        mp.exportarInfMpPDF(ref refMp, ref refCic, ref refTarR, gPer, gTarP, gIns, "AMUTEC 6", mpPdf);
                        Assert.True(File.Exists(mpXlsx) && File.Exists(mpPdf));
                        Assert.Contains("AMUTEC 6", LeerTextoPdfCompleto(mpPdf));
                    }

                    // 3. Carta Gantt multi-year XLSX & PDF
                    var regs = new List<mantencion.FrmCartaGantt.RegistroCicloGantt>
                    {
                        new mantencion.FrmCartaGantt.RegistroCicloGantt
                        {
                            IdMant = 1, IdCiclo = 1, IdNodo = 2558, Seccion = "SELLADO", ItemMaquina = "AMUTEC 6",
                            Estado = "Pendiente", Observacion = "Lubricación", FechaInicio = new DateTime(2025, 1, 10, 8, 0, 0),
                            FechaTermino = new DateTime(2025, 1, 10, 10, 0, 0), Duracion = 2
                        },
                        new mantencion.FrmCartaGantt.RegistroCicloGantt
                        {
                            IdMant = 2, IdCiclo = 2, IdNodo = 2558, Seccion = "SELLADO", ItemMaquina = "AMUTEC 6",
                            Estado = "Terminado", Observacion = "Cambio rodamiento", FechaInicio = new DateTime(2026, 6, 15, 8, 0, 0),
                            FechaTermino = new DateTime(2026, 6, 15, 12, 0, 0), Duracion = 4
                        }
                    };
                    string ganttXlsx = Path.Combine(Path.GetTempPath(), $"gantt_qa_{Guid.NewGuid():N}.xlsx");
                    string ganttPdf = Path.Combine(Path.GetTempPath(), $"gantt_qa_{Guid.NewGuid():N}.pdf");
                    temps.Add(ganttXlsx);
                    temps.Add(ganttPdf);
                    inf.ExportarCartaGanttExcel(regs, null, "AMUTEC 6", "10-01-2025", "15-06-2026", false, true, ganttXlsx);
                    inf.ExportarCartaGanttPdf(regs, null, "AMUTEC 6", "10-01-2025", "15-06-2026", ganttPdf, false, true);
                    Assert.True(File.Exists(ganttXlsx) && new FileInfo(ganttXlsx).Length > 3000);
                    Assert.True(File.Exists(ganttPdf) && LeerTextoPdfCompleto(ganttPdf).Contains("AMUTEC 6"));

                    // 4. Datos Técnicos & Auditoría XLSX + PDF
                    using var gDt = new DataGridView();
                    using var fDt = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) };
                    gDt.Columns.Add("Dato Técnico", "Dato Técnico");
                    gDt.Columns.Add("Valor", "Valor");
                    gDt.Rows.Add("Potencia Motor", "45 kW");
                    fDt.Controls.Add(gDt);
                    fDt.Show();
                    Application.DoEvents();

                    string dtXlsx = Path.Combine(Path.GetTempPath(), $"dt_qa_{Guid.NewGuid():N}.xlsx");
                    string dtPdf = Path.Combine(Path.GetTempPath(), $"dt_qa_{Guid.NewGuid():N}.pdf");
                    temps.Add(dtXlsx);
                    temps.Add(dtPdf);
                    inf.expInfDatosTecnicos(gDt, dtXlsx, "E-327");
                    inf.expInfDatosTecnicosPDF(gDt, dtPdf, "E-327", true);
                    Assert.True(File.Exists(dtXlsx) && File.Exists(dtPdf));
                    Assert.Contains("45 kW", LeerTextoPdfCompleto(dtPdf));

                    string audXlsx = Path.Combine(Path.GetTempPath(), $"aud_qa_{Guid.NewGuid():N}.xlsx");
                    string audPdf = Path.Combine(Path.GetTempPath(), $"aud_qa_{Guid.NewGuid():N}.pdf");
                    temps.Add(audXlsx);
                    temps.Add(audPdf);
                    using (var gAud = new DataGridView())
                    using (var fAud = new Form { StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) })
                    {
                        gAud.Columns.Add("Id", "Id");
                        gAud.Columns.Add("Operación", "Operación");
                        gAud.Columns.Add("Fecha", "Fecha");
                        gAud.Rows.Add("1", "ACTUALIZAR OT", "14-12-2026");
                        fAud.Controls.Add(gAud);
                        fAud.Show();
                        Application.DoEvents();

                        inf.expInfAuditoria(gAud, new DateTime(2026, 12, 1), new DateTime(2026, 12, 14), null, true, null, audXlsx);
                        inf.expInfAuditoriaPDF(gAud, new DateTime(2026, 12, 1), new DateTime(2026, 12, 14), audPdf, null, true, null, true);
                        Assert.True(File.Exists(audXlsx) && File.Exists(audPdf));
                    }

                    // 5. Dashboard Resultado shared XLSX & A4 PDF parity
                    var dashRes = new mantencion.EstadisticasService.DashboardResultado
                    {
                        PeriodoConsultadoTexto = "Período: 01-12-2026 al 14-12-2026   |   Ámbito: PLANTA PE",
                        AmbitoTexto = "PLANTA PE",
                        Kpis = new mantencion.EstadisticasService.KpiResumenData
                        {
                            TotalOts = 10, Terminadas = 8, Pendientes = 1, EnEjecucion = 1, Anuladas = 0,
                            PorcentajeCumplimientoOt = 80.0, OtsAtrasadas = 1, PorcentajeAtrasadas = 10.0,
                            MpProgramadas = 5, MpCumplidas = 4, PorcentajeCumplimientoMp = 80.0,
                            HorasDetencionNetas = 12.5, EventosDetencion = 3, MaquinasIntervenidas = 4,
                            SeccionesConActividad = 2, TecnicosParticipantes = 3
                        }
                    };
                    var dtEst = new DataTable();
                    dtEst.Columns.Add("Estado", typeof(string));
                    dtEst.Columns.Add("Cantidad OTs", typeof(int));
                    dtEst.Columns.Add("% del Total", typeof(string));
                    dtEst.Rows.Add("Terminada", 8, "80.0 %");
                    dtEst.Rows.Add("Pendiente", 1, "10.0 %");
                    dtEst.Rows.Add("En Ejecución", 1, "10.0 %");
                    dashRes.DtEstados = dtEst;
                    dashRes.DtPreventivaResumen = dtEst.Copy();
                    dashRes.DtSecciones = dtEst.Copy();

                    string dashXlsx = Path.Combine(Path.GetTempPath(), $"dash_qa_{Guid.NewGuid():N}.xlsx");
                    string dashPdf = Path.Combine(Path.GetTempPath(), $"dash_qa_{Guid.NewGuid():N}.pdf");
                    temps.Add(dashXlsx);
                    temps.Add(dashPdf);
                    Assert.True(inf.ExportarDashboardAXlsx(dashRes, dashXlsx, true));
                    Assert.True(inf.ExportarDashboardAPdf(dashRes, dashPdf, true));
                    Assert.True(File.Exists(dashXlsx) && File.Exists(dashPdf));
                    Assert.Contains("80.0 %", LeerTextoPdfCompleto(dashPdf));
                    using (var wb = new XLWorkbook(dashXlsx))
                    {
                        Assert.Contains("KPI 1", wb.Worksheet("Resumen Ejecutivo").Cell(8, 1).GetString());
                    }
                }
                finally
                {
                    foreach (string t in temps)
                    {
                        try { if (File.Exists(t)) File.Delete(t); } catch { }
                    }
                }
            });
        }
    }
}
