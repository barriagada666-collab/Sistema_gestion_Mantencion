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
    throw "No se encontró el SDK de .NET 11 para ejecutar test_forms.ps1."
}

$dotnet11 = Resolve-DotNet11
$tmpProjDir = Join-Path $env:TEMP ("test_forms_net11_" + [Guid]::NewGuid().ToString("N").Substring(0, 8))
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
"@ | Set-Content -Path (Join-Path $tmpProjDir "TestFormsNet11.csproj") -Encoding UTF8

    @'
using System;
using System.Linq;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        var asm = typeof(mantencion.principal).Assembly;
        Console.WriteLine("Verifying default WindowState across all MDI child forms (.NET 11)...");
        var formTypes = asm.GetTypes().Where(t => typeof(Form).IsAssignableFrom(t)).ToArray();

        string[] mdiFormNames = {
            "frm_OT", "FrmPersonal", "FrmPlantas", "FrmSeccion", "FrmMp",
            "FrmAdminUsuarios", "FrmInfOT", "FrmAdminTareasNodo", "FrmResumenes",
            "FrmInfMantPrev", "FrmInfMantPrevCiclosMaq", "FrmAdminAuditoria",
            "FrmCargo", "FrmCalendarioTurno", "FrmAdminNodos", "FrmDatosTecnicos",
            "FrmDatosTecnicosNodo"
        };

        bool hasError = false;
        foreach (string fName in mdiFormNames)
        {
            var t = formTypes.FirstOrDefault(x => x.Name == fName);
            if (t == null) { Console.WriteLine($"ERROR: Type {fName} not found."); hasError = true; continue; }
            using var inst = (Form)Activator.CreateInstance(t)!;
            if (inst.WindowState != FormWindowState.Normal)
            {
                Console.WriteLine($"ERROR: {fName} has WindowState={inst.WindowState} (expected Normal)");
                hasError = true;
            }
            else
            {
                Console.WriteLine($"OK: {fName} default WindowState is Normal");
            }
        }

        if (hasError) return 1;
        Console.WriteLine("\nAll 17 MDI child forms correctly start with WindowState = Normal (.NET 11)!");
        return 0;
    }
}
'@ | Set-Content -Path (Join-Path $tmpProjDir "Program.cs") -Encoding UTF8

    & $dotnet11 run --project (Join-Path $tmpProjDir "TestFormsNet11.csproj") -c Release --nologo -v q
    exit $LASTEXITCODE
} finally {
    Remove-Item $tmpProjDir -Recurse -Force -ErrorAction SilentlyContinue
}
