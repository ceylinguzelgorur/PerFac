# PerFac'i .NET kurulu olmayan bilgisayarda da çalışacak biçimde yayınlar.
#   .\kurulum\yayinla.ps1          -> kurulum\cikti\uygulama
#   .\kurulum\yayinla.ps1 -Setup   -> ayrıca kurulum\cikti\PerFac-Setup-1.0.exe (Inno Setup gerekir)
param([switch]$Setup)
$ErrorActionPreference = 'Stop'

$proje = Join-Path $PSScriptRoot '..\PerFac.csproj'
$hedef = Join-Path $PSScriptRoot 'cikti\uygulama'

# Önceki yayından kalan dosyalar pakete girmesin.
if (Test-Path -LiteralPath $hedef) { Remove-Item -LiteralPath $hedef -Recurse -Force }

dotnet publish $proje -c Release -r win-x64 --self-contained true -o $hedef `
    -p:PublishSingleFile=false -p:SatelliteResourceLanguages=tr -p:DebugType=none
if ($LASTEXITCODE -ne 0) { throw 'Yayınlama başarısız oldu.' }

# Parola ve API anahtarı bu dosyadadır; pakete hiçbir zaman girmemeli.
if (Get-ChildItem $hedef -Recurse -Filter 'appsettings*.json') { throw 'Yayın klasöründe appsettings dosyası var; paket üretilmedi.' }
Write-Host "Yayınlandı: $hedef"

if ($Setup) {
    $iscc = @(
        "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
        "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
        "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
        "$env:LOCALAPPDATA\Programs\Inno Setup 7\ISCC.exe"
        "$env:ProgramFiles\Inno Setup 7\ISCC.exe"
    ) | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if (-not $iscc) { throw 'Inno Setup bulunamadı. Kurmak için: winget install JRSoftware.InnoSetup' }

    & $iscc /Qp (Join-Path $PSScriptRoot 'PerFac.iss')
    if ($LASTEXITCODE -ne 0) { throw 'Kurulum paketi üretilemedi.' }
    Get-ChildItem (Join-Path $PSScriptRoot 'cikti') -Filter 'PerFac-Setup-*.exe' |
        ForEach-Object { Write-Host ("Kurulum paketi: {0} ({1:N1} MB)" -f $_.FullName, ($_.Length / 1MB)) }
}
