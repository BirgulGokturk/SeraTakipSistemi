# Sera Takip Sistemi kurulum dosyasını (setup.exe) üretir.
# Kullanım (depo kök klasöründen):  powershell -ExecutionPolicy Bypass -File setup\derle.ps1
$ErrorActionPreference = 'Stop'
$kurulum = $PSScriptRoot
$kok = Split-Path $kurulum -Parent
$yayin = Join-Path $kurulum 'yayin'

Write-Host '1/2 Uygulama yayınlanıyor (Release, win-x64, kendi içinde .NET)...'
if (Test-Path $yayin) { Remove-Item $yayin -Recurse -Force }
dotnet publish (Join-Path $kok 'src\SeraTakip.UI\SeraTakip.UI.csproj') -c Release -r win-x64 --self-contained true -o $yayin -nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish başarısız oldu.' }

Write-Host '2/2 Kurulum dosyası derleniyor (Inno Setup)...'
$iscc = @(
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 bulunamadı. Kurmak için: winget install JRSoftware.InnoSetup' }
& $iscc /Q (Join-Path $kurulum 'SeraTakip.iss')
if ($LASTEXITCODE -ne 0) { throw 'Inno Setup derlemesi başarısız oldu.' }

Get-ChildItem (Join-Path $kurulum 'cikti') -Filter *.exe | ForEach-Object {
    Write-Host ("Hazır: {0} ({1:N1} MB)" -f $_.FullName, ($_.Length / 1MB))
}
