using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using Microsoft.Data.SqlClient;
using Xunit;

namespace mantencion.Tests
{
    [Collection("SerialWinForms")]
    public class UnitAndSecurityTests
    {
        [Fact]
        public void VersionMetadata_MatchesVersionTxt()
        {
            string repoRoot = TestHelpers.FindRepoRoot();
            string expectedVer = File.ReadAllText(Path.Combine(repoRoot, "VERSION.txt")).Trim().TrimStart('v', 'V');
            string appVer = mantencion.Utilitarios.ObtenerVersionAplicacion();
            var infoInst = mantencion.Utilitarios.ObtenerInformacionInstalacion();

            Assert.Equal(expectedVer, appVer);
            Assert.Equal(expectedVer + ".0", infoInst.VersionArchivo);
        }

        [Fact]
        public void Parsing_CultureInvariant_EsClAndEnUs()
        {
            Assert.Equal(42, mantencion.Utilitarios.SafeInt("42"));
            Assert.Equal(-1, mantencion.Utilitarios.SafeInt("abc", -1));
            Assert.Equal(0, mantencion.Utilitarios.SafeInt(""));

            CultureInfo prev = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("es-CL");
                double dDot = 0, dComma = 0;
                Assert.True(mantencion.Utilitarios.TrySafeDouble("1.5", ref dDot));
                Assert.True(Math.Abs(dDot - 1.5) < 0.0001);
                Assert.True(mantencion.Utilitarios.TrySafeDouble("1,5", ref dComma));
                Assert.True(Math.Abs(dComma - 1.5) < 0.0001);

                int iMiles = 0, iBad = 0;
                Assert.True(mantencion.Utilitarios.TrySafeInt("1.000", ref iMiles));
                Assert.Equal(1000, iMiles);
                Assert.False(mantencion.Utilitarios.TrySafeInt("1.5", ref iBad));

                Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
                DateTime dt1 = mantencion.Utilitarios.ObtenerFechaSegura("25-12-2026", DateTime.MinValue);
                DateTime dt2 = mantencion.Utilitarios.ObtenerFechaSegura("03-12-2026", DateTime.MinValue);
                Assert.Equal(new DateTime(2026, 12, 25), dt1.Date);
                Assert.Equal(new DateTime(2026, 12, 3), dt2.Date);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = prev;
            }
        }

        [Fact]
        public void Sanitization_NeutralizesExcelDdeAndControlXml()
        {
            foreach (string payload in new[] { "=CMD|' /C calc'!A0", "+1+1", "-2+3", "@SUM(1,1)", "  =CMD()", "\t+1" })
            {
                string san = Convert.ToString(mantencion.Utilitarios.SanitizarValorExcel(payload)) ?? "";
                Assert.StartsWith("'", san);
            }

            DateTime dtEnd = mantencion.Utilitarios.SafeSqlDateEnd(new DateTime(2026, 12, 7));
            Assert.Equal(23, dtEnd.Hour);
            Assert.Equal(59, dtEnd.Minute);
            Assert.Equal(59, dtEnd.Second);
            Assert.Equal(997, dtEnd.Millisecond);

            Assert.True(mantencion.Utilitarios.SafeSqlDateTime(new DateTime(1700, 1, 1)).Year >= 1753);

            string formulaSan = Convert.ToString(mantencion.Utilitarios.SanitizarValorExcel("=1+1")) ?? "";
            Assert.StartsWith("'", formulaSan);

            using (var wb = new ClosedXML.Excel.XLWorkbook())
            {
                var ws = wb.Worksheets.Add("San");
                ws.Cell(1, 1).Value = Convert.ToString(mantencion.Utilitarios.SanitizarValorExcel("=CMD()"));
                Assert.False(ws.Cell(1, 1).HasFormula);
                Assert.Equal("=CMD()", ws.Cell(1, 1).GetString());
            }
        }

        [Fact]
        public void Conexion_DpapiRoundTrip_TlsAndDefaults()
        {
            string prevConn = TestHelpers.GetCachedConnString();
            try
            {
                string defaultConn = mantencion.Conexion.CadenaPredeterminadaOriginal;
                Assert.Contains("SrvMagicInfo", defaultConn, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("mantencion_debug", defaultConn, StringComparison.OrdinalIgnoreCase);
                Assert.True(
                    defaultConn.Contains("Trust Server Certificate=True", StringComparison.OrdinalIgnoreCase) ||
                    defaultConn.Contains("TrustServerCertificate=True", StringComparison.OrdinalIgnoreCase));

                MethodInfo mEnc = typeof(mantencion.Conexion).GetMethod("CifrarTextoConfig", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo mDec = typeof(mantencion.Conexion).GetMethod("DescifrarTextoConfig", BindingFlags.Static | BindingFlags.NonPublic);
                MethodInfo mNorm = typeof(mantencion.Conexion).GetMethod("NormalizarBuilder", BindingFlags.Static | BindingFlags.NonPublic);
                Assert.NotNull(mEnc);
                Assert.NotNull(mDec);
                Assert.NotNull(mNorm);

                string rawSecret = "Data Source=HostDemo;Initial Catalog=BdDemo;User Id=u;Password=Secret!123;Encrypt=True;TrustServerCertificate=False";
                string encSecret = (string)mEnc.Invoke(null, new object[] { rawSecret });
                Assert.StartsWith("DPAPI:", encSecret, StringComparison.Ordinal);

                object[] decArgs = { encSecret, false };
                string decSecret = (string)mDec.Invoke(null, decArgs);
                Assert.Equal(rawSecret, decSecret);
                Assert.False((bool)decArgs[1]);

                var norm = (SqlConnectionStringBuilder)mNorm.Invoke(null, new object[] { rawSecret, false });
                Assert.Equal(SqlConnectionEncryptOption.Mandatory, norm.Encrypt);
                Assert.False(norm.TrustServerCertificate);

                Assert.EndsWith("conexion_servidor.dpapi.cfg", mantencion.Conexion.ObtenerRutaConfigPersonalizada(), StringComparison.OrdinalIgnoreCase);
                Assert.EndsWith("conexion_servidor.dpapi.cfg", mantencion.Conexion.ObtenerRutaConfigPortable(), StringComparison.OrdinalIgnoreCase);
                Assert.Null(typeof(mantencion.Conexion).GetMethod("AplicarEntornoPreLogin", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic));
                Assert.True(mantencion.RegistroErrores.EsErrorDeConexionSql(
                    new ArgumentException("Format of the initialization string does not conform to specification starting at index 0.")));
            }
            finally
            {
                TestHelpers.SetMemoryConnString(prevConn);
            }
        }

        [Fact]
        public void Authorization_AllWriteOperations_FailClosedWhenUnauthenticatedOrLackingPermission()
        {
            try
            {
                mantencion.Usuario.LimpiarSesion();
                Assert.False(mantencion.Usuario.TienePermisoModulo(true));

                int cod = -1;
                string resp = "";

                // Usuarios & Perfiles
                var uSvc = new mantencion.Usuario();
                uSvc.GuardarUsuarioCompleto(true, "11111111", "100", "fake", "1234", true, null, "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);
                uSvc.DelUsuario("11111111", "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);
                uSvc.IngPerfil("Hack", "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);

                // Non-admin escalation to Admin profile 100
                mantencion.Usuario.UsuarioAutenticado = true;
                mantencion.Usuario.EsAdministrador = false;
                mantencion.Usuario.NombreUsuarioActual = "OPERADOR_QA";
                uSvc.IngPerfil("OperadorPerfil", "OPERADOR_QA", ref cod, ref resp);
                Assert.Equal(0, cod);
                uSvc.GuardarUsuarioCompleto(true, "99887766", "100", "escalar", "1234", true, null, "OPERADOR_QA", ref cod, ref resp);
                Assert.Equal(0, cod);

                // Personal CRUD & batch operations without PermisoPersonal
                string dv = "K";
                var pSvc = new mantencion.Personal();
                pSvc.IngPersonal("99000109", ref dv, "1", "UNAUTH", "A", "B", "U", DateTime.Today, "0", "u@d.cl", "1", "1", "1", "UNAUTH", true, "D", DateTime.Today, "0", ref cod, ref resp);
                Assert.Equal(0, cod);
                Assert.Contains("permisos", resp, StringComparison.OrdinalIgnoreCase);

                pSvc.UpdPersonal("99000109", ref dv, "1", "UNAUTH", "A", "B", "U", DateTime.Today, "0", "u@d.cl", "1", "1", "1", "UNAUTH", true, "D", DateTime.Today, "0", ref cod, ref resp);
                Assert.Equal(0, cod);
                pSvc.DelPersonal("99000109", "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);

                int af = 0;
                Assert.False(pSvc.ActualizarEstadoLote(new[] { "99000109" }, false, "UNAUTH", ref af, ref resp));
                Assert.False(pSvc.ReasignarLaboralLote(new[] { "99000109" }, 1, 1, 1, "UNAUTH", ref af, ref resp));
                System.Collections.Generic.List<string> omitidos = null;
                Assert.False(pSvc.EliminarPersonalLote(new[] { "99000109" }, "UNAUTH", ref af, ref omitidos, ref resp));

                // Catalogs, OT, MP
                mantencion.Usuario.LimpiarSesion();
                new mantencion.Planta().IngPlanta("999", "QA", "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);
                new mantencion.Planta().UpdPlanta("999", "QA", "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);
                new mantencion.Cargo().IngCargo("999", "QA", "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);
                new mantencion.Seccion().IngSeccion("999", "QA", "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);
                new mantencion.DatosTecnicos().IngDatoTecnico("999", "QA", true, "UNAUTH", ref cod, ref resp);
                Assert.Equal(0, cod);

                new mantencion.OT().GuardarOtCompleta(true, false, "99999999", "1", "1", "1",
                    DateTime.Today, DateTime.Today, DateTime.Today, DateTime.Today,
                    DateTime.Today, DateTime.Today, DateTime.Today, DateTime.Today,
                    "0", "1", "NO", "QA", "QA", "QA", "QA", "", "1", "UNAUTH", "AB", true,
                    Array.Empty<mantencion.OT.OtPersonalItem>(), Array.Empty<mantencion.OT.OtInsumoItem>(), Array.Empty<mantencion.OT.OtExternaItem>(),
                    ref cod, ref resp);
                Assert.Equal(0, cod);

                new mantencion.MantPreventiva().IngMantPreventivaCompleta("99999", "1", "24", "4", "Activa", "Mecánica", "UNAUTH", "QA",
                    "1", DateTime.Today, DateTime.Today, DateTime.Today, DateTime.Today, "0", "QA", "Pendiente",
                    Array.Empty<mantencion.MantPreventiva.MpPersonalItem>(), Array.Empty<mantencion.MantPreventiva.MpTareaItem>(), Array.Empty<mantencion.MantPreventiva.MpInsumoItem>(),
                    ref cod, ref resp);
                Assert.Equal(0, cod);
            }
            finally
            {
                mantencion.Usuario.LimpiarSesion();
            }
        }
    }
}
