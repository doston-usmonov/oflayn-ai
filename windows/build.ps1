# Windows ichidagi C# kompilyatori bilan yig'adi, qo'shimcha dastur kerak emas.
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
Push-Location $PSScriptRoot
$a = '/nologo', '/codepage:65001', '/target:winexe', '/platform:x64', '/optimize+', '/win32manifest:app.manifest', '/r:System.Web.Extensions.dll', '/r:Microsoft.CSharp.dll', '/r:System.IO.Compression.dll', '/r:System.IO.Compression.FileSystem.dll', '/resource:start-server.ps1,runner', '/out:OflaynAI.exe'
if (-not (Test-Path app.ico)) {
    & $csc $a Lang.cs Server.cs Browser.cs Strata.cs Setup.cs Panel.cs
    if ($LASTEXITCODE -eq 0) { Start-Process .\OflaynAI.exe -ArgumentList '--write-icon', 'app.ico' -Wait }
}
& $csc $a /win32icon:app.ico Lang.cs Server.cs Browser.cs Strata.cs Setup.cs Panel.cs
$code = $LASTEXITCODE
Pop-Location
exit $code
