using System;
using System.Diagnostics;
using System.IO;
using Xunit;

namespace mantencion.Tests
{
    public class ConfigCliTests
    {
        private static string ResolveConfigExePath()
        {
            string baseDir = AppContext.BaseDirectory;
            string sibling = Path.Combine(baseDir, "Configurar Servidor SQL.exe");
            if (File.Exists(sibling)) return sibling;

            string repoRoot = TestHelpers.FindRepoRoot();
            foreach (string cfg in new[] { "Release", "Debug" })
            {
                string candidate = Path.Combine(repoRoot, "ConfigurarServidor", "bin", cfg, "net11.0-windows", "Configurar Servidor SQL.exe");
                if (File.Exists(candidate)) return candidate;
            }
            throw new FileNotFoundException("No se encontró 'Configurar Servidor SQL.exe'.");
        }

        [Fact]
        public void Cli_HelpReturnsZero_UnknownFlagReturnsTwo()
        {
            string exePath = ResolveConfigExePath();

            using (var pHelp = Process.Start(new ProcessStartInfo(exePath, "--help")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true
            }))
            {
                Assert.NotNull(pHelp);
                string stdout = pHelp.StandardOutput.ReadToEnd();
                pHelp.WaitForExit(10000);
                Assert.Equal(0, pHelp.ExitCode);
                Assert.Contains("--produccion", stdout);
            }

            using (var pBad = Process.Start(new ProcessStartInfo(exePath, "--desconocido")
            {
                UseShellExecute = false,
                RedirectStandardError = true,
                CreateNoWindow = true
            }))
            {
                Assert.NotNull(pBad);
                string stderr = pBad.StandardError.ReadToEnd();
                pBad.WaitForExit(10000);
                Assert.Equal(2, pBad.ExitCode);
                Assert.Contains("--desconocido", stderr);
            }
        }
    }
}
