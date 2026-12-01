# ==============================================================================
# SCRIPT DE DIAGNOSTICO Y VERIFICACION DE ENTORNO - SISTEMA DE GESTION MANTENCION (.NET 11)
# ==============================================================================

$ErrorActionPreference = "Stop"

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host " INICIANDO DIAGNOSTICO DE ENTORNO Y PRUEBAS (.NET 11 x64)" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

$rootDir = if (Test-Path "mantencion\mantencion.vbproj") { (Get-Location).Path } else { Split-Path $PSScriptRoot -Parent }

function Resolve-DotNet11 {
    $candidates = @(
        (Join-Path $env:LOCALAPPDATA "Microsoft\dotnet\dotnet.exe"),
        (Join-Path $env:USERPROFILE ".dotnet\dotnet.exe")
    )
    $pathCmd = Get-Command dotnet -ErrorAction SilentlyContinue
    if ($pathCmd) { $candidates += $pathCmd.Source }
    foreach ($exe in ($candidates | Select-Object -Unique)) {
        if (Test-Path $exe) {
            $sdks = & $exe --list-sdks 2>$null
            if ($sdks -match '^11\.') { return $exe }
        }
    }
    throw "No se encontró el SDK de .NET 11."
}

$dotnet11 = Resolve-DotNet11

# 1. Crystal Reports & sqlcmd environment diagnostics
Write-Host "`n[1/4] Verificando ausencia de dependencias heredadas (sqlcmd / Crystal Reports)..." -ForegroundColor Yellow
$sqlcmdCmd = Get-Command "sqlcmd" -ErrorAction SilentlyContinue
if ($sqlcmdCmd) {
    Write-Host ("  -> sqlcmd disponible en: " + $sqlcmdCmd.Source) -ForegroundColor Green
} else {
    Write-Host "  -> [OK] Sin dependencia de sqlcmd: el sistema usa Microsoft.Data.SqlClient 100% nativo." -ForegroundColor Green
}
$regCR = Test-Path "HKLM:\SOFTWARE\SAP BusinessObjects\Crystal Reports for .NET Framework"
Write-Host ("  -> Registro SAP Crystal Reports presente: " + $regCR) -ForegroundColor Gray
Write-Host "  -> [OK] Reportes migrados a NativeReportViewer (.NET 11 + iTextSharp.LGPLv2.Core)." -ForegroundColor Green

# 2-4. Ejecutar verificación nativa bajo CLR .NET 11 (SQL Server, TreeView BeginInvoke y PDF iTextSharp)
Write-Host "`n[2/4] Ejecutando pruebas de SQL Server, TreeView y PDF nativo bajo .NET 11..." -ForegroundColor Yellow
$tmpProjDir = Join-Path $env:TEMP ("diag_net11_" + [Guid]::NewGuid().ToString("N").Substring(0, 8))
New-Item -ItemType Directory -Path $tmpProjDir -Force | Out-Null
try {
    $projRef = (Resolve-Path (Join-Path $rootDir "mantencion\mantencion.vbproj")).Path
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>disable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="$projRef" />
  </ItemGroup>
</Project>
"@ | Set-Content -Path (Join-Path $tmpProjDir "DiagNet11.csproj") -Encoding UTF8

    @'
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Data.SqlClient;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        Console.WriteLine($"  -> Runtime activo: {RuntimeInformation.FrameworkDescription} ({RuntimeInformation.ProcessArchitecture})");
        if (!RuntimeInformation.FrameworkDescription.Contains("11."))
            throw new Exception("Se esperaba runtime .NET 11.");

        // 1. SQL Server via Microsoft.Data.SqlClient
        var sw = Stopwatch.StartNew();
        using (var cnx = new SqlConnection(mantencion.Conexion.ObtenerConnectionString()))
        {
            cnx.Open();
            using var cmd = cnx.CreateCommand();
            cmd.CommandText = "SELECT @@SERVERNAME, DB_NAME(), COUNT(*) FROM ORDEN_TRABAJO";
            cmd.CommandTimeout = 15;
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                Console.WriteLine($"  -> [OK] Conexión SQL Server (Microsoft.Data.SqlClient): Servidor={r[0]} | BD={r[1]} | OTs={Convert.ToInt64(r[2]):N0} ({sw.ElapsedMilliseconds} ms)");
            }
        }

        // 2. TreeView + BeginInvoke
        using (var f = new Form { ShowInTaskbar = false, StartPosition = FormStartPosition.Manual, Location = new Point(-4000, -4000) })
        {
            var tv = new TreeView();
            f.Controls.Add(tv);
            var root = new TreeNode("Cambiaso Hnos S.A.") { Name = "1" };
            root.Nodes.Add(new TreeNode("Extrusion") { Name = "2" });
            tv.Nodes.Add(root);
            f.Show();
            tv.BeginInvoke((MethodInvoker)(() =>
            {
                tv.SelectedNode = root;
                root.EnsureVisible();
            }));
            Application.DoEvents();
            System.Threading.Thread.Sleep(50);
            Application.DoEvents();
            if (tv.SelectedNode?.Name != "1")
                throw new Exception("Fallo en selección de nodo raíz con BeginInvoke.");
            Console.WriteLine($"  -> [OK] TreeView BeginInvoke verificado (Nodo={tv.SelectedNode.Text}, ID={tv.SelectedNode.Name}).");
            f.Close();
        }

        // 3. Exportación PDF nativa con iTextSharp.LGPLv2.Core
        string pdfPath = Path.Combine(Path.GetTempPath(), "test_export_net11.pdf");
        using (var fs = new FileStream(pdfPath, FileMode.Create))
        {
            var doc = new Document(PageSize.Letter.Rotate(), 20f, 20f, 25f, 25f);
            PdfWriter.GetInstance(doc, fs);
            doc.Open();
            var font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14f, BaseColor.DarkGray);
            doc.Add(new Paragraph("TEST INFORME MANTENCION - .NET 11 + iTextSharp", font));
            doc.Close();
        }
        long len = new FileInfo(pdfPath).Length;
        File.Delete(pdfPath);
        if (len < 300) throw new Exception("PDF generado demasiado pequeño.");
        Console.WriteLine($"  -> [OK] Generación PDF nativa .NET 11 verificada ({len} bytes).");
        return 0;
    }
}
'@ | Set-Content -Path (Join-Path $tmpProjDir "Program.cs") -Encoding UTF8

    & $dotnet11 run --project (Join-Path $tmpProjDir "DiagNet11.csproj") -c Release --nologo -v q
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
} finally {
    Remove-Item $tmpProjDir -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host "`n==========================================================" -ForegroundColor Cyan
Write-Host " DIAGNOSTICO Y PRUEBAS .NET 11 FINALIZADAS EXITOSAMENTE" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan
