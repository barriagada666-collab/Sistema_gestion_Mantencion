Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")
scriptDir = fso.GetParentFolderName(WScript.ScriptFullName)
scriptPath = scriptDir & "\Compilar_Instalador.ps1"
cmd = "pwsh -NoProfile -ExecutionPolicy Bypass -NoExit -File """ & scriptPath & """"
On Error Resume Next
rc = shell.Run(cmd, 1, True)
If Err.Number <> 0 Then
    Err.Clear
    cmd = "powershell.exe -NoProfile -ExecutionPolicy Bypass -NoExit -File """ & scriptPath & """"
    shell.Run cmd, 1, True
End If
