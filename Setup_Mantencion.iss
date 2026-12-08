; Script de Instalación para Sistema de Gestión Departamento Mantención
; Plataforma Microsoft .NET 11 Windows Desktop (64 bits - Zero Dependency)
; Compatible con Inno Setup 7 (motor nativo 64 bits y temas adaptables)
; Configurado con máxima compresión LZMA2 Ultra64 y ruta C:\Temp\Sistema de Mantencion

#define MyAppName "Sistema de Gestión Departamento Mantención"
#define MyAppShortName "Sistema de Mantención"
#if FileExists("version.iss")
  #include "version.iss"
#endif
#ifndef MyAppVersion
  #define MyAppVersion "2026.3.5"
#endif
#ifndef MyAppFileVersion
  #define MyAppFileVersion "2026.3.5.0"
#endif
#define MyAppPublisher "Cambiaso Hnos. S.A.C. — División de Mantención Industrial"
#define MyAppURL "https://github.com/barriagada666-collab/Sistema_gestion_Mantencion"
#define MyAppExeName "Sistema de Gestion Mantencion.exe"
#define MyAppIcon "mantencion\icons\app_icon.ico"

[Setup]
; Identificador único de la aplicación
AppId={{81543D95-46BE-4730-8A08-A163B21205D7}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} v{#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}/releases
AppUpdatesURL={#MyAppURL}/releases
AppComments=Sistema corporativo de Gestión de Mantención Industrial — Cambiaso Hnos. S.A.C.
VersionInfoDescription=Instalador Sistema de Gestión Departamento Mantención v{#MyAppVersion} (Windows 64 bits)
VersionInfoProductName=Sistema de Gestión Departamento Mantención
VersionInfoProductVersion={#MyAppFileVersion}
VersionInfoCompany=Cambiaso Hnos. S.A.C. — División de Mantención Industrial
VersionInfoCopyright=Copyright (C) 2026 Cambiaso Hnos. S.A.C. — Desarrollado por Boris Arriagada
VersionInfoVersion={#MyAppFileVersion}

; Arquitectura exclusiva de 64 bits (Windows 10 / 11 x64)
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

; Ruta por defecto solicitada: C:\Temp\Sistema de Mantencion
DefaultDirName=C:\Temp\Sistema de Mantencion
DefaultGroupName=Cambiaso Hnos. S.A.C\{#MyAppShortName}
DisableProgramGroupPage=no
AppendDefaultDirName=no
UsePreviousAppDir=no
UsePreviousGroup=no
SetupLogging=yes

; Icono del instalador y desinstalador
SetupIconFile={#MyAppIcon}
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}

; Imágenes y Logotipos Institucionales del Asistente (Inno Setup 7 HiDPI)
WizardImageFile=mantencion\installer_art\wizard_banner.bmp,mantencion\installer_art\wizard_banner_2x.bmp
WizardSmallImageFile=mantencion\installer_art\wizard_small.bmp,mantencion\installer_art\wizard_small_2x.bmp
WizardImageStretch=yes
WizardImageBackColor=$875E02
WizardSmallImageBackColor=$FFFFFF

; Información genérica simplificada previa a la instalación
InfoBeforeFile=InfoSoftware.rtf

; Máxima compresión LZMA2 Ultra64 (motor nativo 64-bit de Inno Setup 7)
Compression=lzma2/ultra64
SolidCompression=yes
LZMADictionarySize=262144
LZMANumBlockThreads=4

; Directorio y nombre de salida del instalador
OutputDir=Instalador
OutputBaseFilename=Sistema_Mantencion_v{#MyAppVersion}_SETUP_ZERO_DEPENDENCIES

; Permisos de ejecución (permite instalar en C:\Temp sin exigir privilegios de administrador)
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog

; Estilo visual moderno adaptable a modo claro/oscuro de Windows (Inno Setup 7)
WizardStyle=modern dynamic
DisableWelcomePage=no
DisableDirPage=no
DisableReadyPage=no
CloseApplications=yes

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Messages]
spanish.BeveledLabel=Cambiaso Hnos. S.A.C. — División Mantención Industrial · v{#MyAppVersion}
spanish.WelcomeLabel1=Bienvenido al Asistente de Instalación de {#MyAppName}
spanish.WelcomeLabel2=Este asistente instalará {#MyAppName} v{#MyAppVersion} en su equipo Windows (64 bits), sin requerir componentes adicionales.%n%nIncluye gestión de Órdenes de Trabajo, Mantención Preventiva, Carta Gantt, equipos, personal, informes y exportación directa a Excel y PDF.%n%nHaga clic en Siguiente para continuar o en Cancelar para salir.
spanish.FinishedHeadingLabel=Instalación Completada — {#MyAppName}
spanish.FinishedLabel=La instalación de {#MyAppName} v{#MyAppVersion} ha finalizado correctamente.%n%nPor defecto apunta al servidor corporativo de la organización. Si necesita cambiar el servidor o base de datos, use el acceso directo 'Configurar Servidor SQL' o la carpeta de instalación.

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Publicación .NET 11 Autocontenida (Self-Contained win-x64 - Zero Dependency, incluye plantillas\*.xls)
Source: "mantencion\bin\Release\net11-selfcontained-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

; Icono de la Aplicación
Source: "mantencion\icons\app_icon.ico"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
; Acceso directo en el Menú Inicio
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\app_icon.ico"
Name: "{group}\Configurar Servidor SQL"; Filename: "{app}\Configurar Servidor SQL.exe"; IconFilename: "{app}\app_icon.ico"
Name: "{group}\Desinstalar {#MyAppName}"; Filename: "{uninstallexe}"

; Acceso directo en el Escritorio
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\app_icon.ico"; Tasks: desktopicon

[Registry]
; Registra versión, fecha/hora exacta de instalación y ruta para mostrar en "Acerca de"
Root: HKA; Subkey: "Software\Cambiaso\SistemaMantencion"; ValueType: string; ValueName: "Version"; ValueData: "{#MyAppVersion}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Cambiaso\SistemaMantencion"; ValueType: string; ValueName: "InstallDate"; ValueData: "{code:GetInstallDateTime}"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Cambiaso\SistemaMantencion"; ValueType: string; ValueName: "InstallDir"; ValueData: "{app}"; Flags: uninsdeletekey

[UninstallDelete]
Type: files; Name: "{app}\error_runtime.log"

[Run]
; Ejecutar aplicación al finalizar instalación si el usuario lo desea
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function GetInstallDateTime(Param: String): String;
begin
  Result := GetDateTimeString('dd/mm/yyyy hh:nn:ss', '-', ':');
end;

// Verificación del sistema previa a la instalación
function InitializeSetup(): Boolean;
begin
  Result := True;

  // Validar que el sistema operativo sea Windows de 64 bits
  if not Is64BitInstallMode then
  begin
    MsgBox('Este instalador requiere un sistema operativo Windows de 64 bits.' + #13#10 + #13#10 +
           'No es posible ejecutar esta instalación en un sistema operativo de 32 bits.' + #13#10 +
           'Por favor ejecute el instalador en un equipo con Windows 10 o Windows 11 de 64 bits.', mbCriticalError, MB_OK);
    Result := False;
    Exit;
  end;
end;
