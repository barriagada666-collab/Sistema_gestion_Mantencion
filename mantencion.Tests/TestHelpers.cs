using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Xunit;

namespace mantencion.Tests
{
    [CollectionDefinition("SerialWinForms")]
    public class SerialWinFormsCollection
    {
    }

    internal static class TestHelpers
    {
        public static readonly string DebugConn = ResolverCadenaQa("mantencion_debug");

        public static readonly string ProdConn = ResolverCadenaQa("mantencion");

        private static string ResolverCadenaQa(string catalogoDefault)
        {
            string baseConn = Environment.GetEnvironmentVariable("MANTENCION_QA_CONN");
            if (string.IsNullOrWhiteSpace(baseConn))
                baseConn = mantencion.Conexion.CadenaPredeterminadaOriginal;
            var sb = new SqlConnectionStringBuilder(baseConn)
            {
                InitialCatalog = catalogoDefault
            };
            return sb.ConnectionString;
        }

        private static readonly FieldInfo CacheField =
            typeof(mantencion.Conexion).GetField("_connectionStringCache", BindingFlags.Static | BindingFlags.NonPublic);

        public static string FindRepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "mantencion.sln")))
                    return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("No se encontró mantencion.sln desde " + AppContext.BaseDirectory);
        }

        public static string GetCachedConnString()
        {
            Assert.NotNull(CacheField);
            return CacheField.GetValue(null) as string;
        }

        public static void SetMemoryConnString(string connStr)
        {
            Assert.NotNull(CacheField);
            CacheField.SetValue(null, connStr);
        }

        public static IEnumerable<Control> AllControls(Control root)
        {
            if (root == null) yield break;
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (var child in AllControls(c))
                    yield return child;
            }
        }

        public static int CountTreeNodes(TreeNodeCollection col)
        {
            int c = 0;
            foreach (TreeNode n in col)
            {
                c++;
                if (n.Nodes.Count > 0)
                    c += CountTreeNodes(n.Nodes);
            }
            return c;
        }

        public static Point GetOffscreenLocation()
        {
            int minLeft = 0;
            foreach (var s in Screen.AllScreens)
            {
                if (s.Bounds.Left < minLeft)
                    minLeft = s.Bounds.Left;
            }
            return new Point(minLeft - 6000, -4000);
        }

        public static T PrepareOffscreen<T>(T frm, Size? size = null) where T : Form
        {
            if (frm == null) return null;
            frm.WindowState = FormWindowState.Normal;
            frm.StartPosition = FormStartPosition.Manual;
            frm.ShowInTaskbar = false;
            frm.Location = GetOffscreenLocation();
            if (size.HasValue)
                frm.Size = size.Value;
            return frm;
        }

        public static void RunInSta(Action action)
        {
            Exception captured = null;
            var th = new Thread(() =>
            {
                try
                {
                    Application.EnableVisualStyles();
                    action();
                }
                catch (Exception ex)
                {
                    captured = ex;
                }
            });
            th.SetApartmentState(ApartmentState.STA);
            th.Start();
            th.Join();
            if (captured != null)
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(captured).Throw();
        }
    }
}
