$ErrorActionPreference = "Stop"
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
    throw "No se encontró el SDK de .NET 11 para ejecutar test_mdi_simulation.ps1."
}

$dotnet11 = Resolve-DotNet11
$tmpProjDir = Join-Path $env:TEMP ("test_mdi_net11_" + [Guid]::NewGuid().ToString("N").Substring(0, 8))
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
"@ | Set-Content -Path (Join-Path $tmpProjDir "TestMdiNet11.csproj") -Encoding UTF8

    @'
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        Application.EnableVisualStyles();
        mantencion.Usuario.UsuarioAutenticado = true;
        mantencion.Usuario.EsAdministrador = true;
        mantencion.Usuario.NombreUsuarioActual = "QA";
        using var principal = new mantencion.principal();
        principal.StartPosition = FormStartPosition.Manual;
        principal.Location = new Point(-4000, -4000);
        principal.Width = 1920;
        principal.Height = 1080;
        principal.WindowState = FormWindowState.Normal;
        principal.Show();
        Application.DoEvents();

        var mdiClient = principal.Controls.OfType<MdiClient>().FirstOrDefault();
        if (mdiClient == null) throw new Exception("MdiClient not found.");
        Console.WriteLine($"MdiClient ClientSize: {mdiClient.ClientSize.Width}x{mdiClient.ClientSize.Height}");

        string[] mdiFormNames = {
            "frm_OT", "FrmPersonal", "FrmPlantas", "FrmSeccion", "FrmMp",
            "FrmAdminUsuarios", "FrmInfOT", "FrmAdminTareasNodo", "FrmResumenes",
            "FrmInfMantPrev", "FrmInfMantPrevCiclosMaq", "FrmAdminAuditoria",
            "FrmCargo", "FrmCalendarioTurno", "FrmAdminNodos", "FrmDatosTecnicos",
            "FrmDatosTecnicosNodo"
        };

        var asm = typeof(mantencion.principal).Assembly;
        bool hasError = false;
        foreach (string fName in mdiFormNames)
        {
            var t = asm.GetType("mantencion." + fName)!;
            var child = (Form)Activator.CreateInstance(t)!;
            principal.AbrirAmbienteMdi(child);
            Application.DoEvents();

            Console.WriteLine($"Form: {fName,-25} Size: {child.Width,4}x{child.Height,-4} State: {child.WindowState,-9} (Client Area: {mdiClient.ClientSize.Width}x{mdiClient.ClientSize.Height})");
            if (child.WindowState != FormWindowState.Maximized)
            {
                Console.WriteLine($"  ERROR: Expected Maximized, got {child.WindowState}");
                hasError = true;
            }
            foreach (Control ctrl in child.Controls)
            {
                if (ctrl.Visible && ctrl.Top > child.ClientSize.Height + 50)
                {
                    Console.WriteLine($"  WARNING: Control {ctrl.Name} Y={ctrl.Top} is outside bottom ({child.ClientSize.Height})");
                    hasError = true;
                }
            }
            child.Close();
            child.Dispose();
        }

        principal.Close();
        if (hasError) return 1;
        Console.WriteLine("\nAll 17 MDI forms tested successfully on .NET 11!");
        return 0;
    }
}
'@ | Set-Content -Path (Join-Path $tmpProjDir "Program.cs") -Encoding UTF8

    & $dotnet11 run --project (Join-Path $tmpProjDir "TestMdiNet11.csproj") -c Release --nologo -v q
    exit $LASTEXITCODE
} finally {
    Remove-Item $tmpProjDir -Recurse -Force -ErrorAction SilentlyContinue
}
