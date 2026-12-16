param([string]$Version="1.0.0",[string]$Key)
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
if($Version -notmatch '^\d+\.\d+\.\d+$' -or $Version.Length -gt 20){throw "Invalid version"}
$c="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item dist -ItemType Directory -Force | Out-Null
& $c /nologo /target:winexe /resource:PublicKey.xml,pub /out:dist\ARK-Portable.exe Launcher.cs
if($LASTEXITCODE){throw "Launcher build failed"}
& $c /nologo /target:winexe /r:System.IO.Compression.dll /out:Core.exe Core.cs
if($LASTEXITCODE){throw "Core build failed"}
if($Key){
 $rsa=New-Object System.Security.Cryptography.RSACryptoServiceProvider
 $rsa.PersistKeyInCsp=$false
 $rsa.FromXmlString([IO.File]::ReadAllText((Resolve-Path $Key).Path))
 [byte[]]$body=[Text.Encoding]::ASCII.GetBytes($Version.PadRight(20))+[IO.File]::ReadAllBytes("$pwd\Core.exe")
 [byte[]]$sig=$rsa.SignData($body,"SHA256")
 [IO.File]::WriteAllBytes("$pwd\ARK-Core.pkg",($sig+$body))
 $rsa.Dispose()
}
$pkg=[IO.File]::ReadAllBytes("$pwd\ARK-Core.pkg")
if([Text.Encoding]::ASCII.GetString($pkg,384,20).Trim() -ne $Version){throw "Version mismatch"}
Copy-Item ARK-Core.pkg,README.md dist -Force
$p=Start-Process -FilePath "$pwd\dist\ARK-Portable.exe" -ArgumentList '--test' -PassThru -Wait
if($p.ExitCode){throw "Signature or health check failed"}
Compress-Archive -LiteralPath dist\ARK-Portable.exe,dist\ARK-Core.pkg,dist\README.md -DestinationPath ARK-Portable.zip -Force
