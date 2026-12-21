param([Parameter(Mandatory=$true)][string]$Iscc)
$ErrorActionPreference = 'Stop'
$proje = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$yayin = Join-Path $proje 'artifacts\publish\win-x64'
$sonuc = Join-Path $proje 'artifacts\setup'
dotnet publish (Join-Path $proje 'src\ArizaBakimTakip.WinForms\ArizaBakimTakip.WinForms.csproj') -c Release -r win-x64 --self-contained true -p:PublishTrimmed=false -o $yayin
if ($LASTEXITCODE -ne 0) { throw 'Yayın derlemesi başarısız.' }
foreach ($gerekli in @('ArizaBakimTakip.WinForms.exe','models\ariza-model.zip','models\ariza-model.json')) {
    if (!(Test-Path -LiteralPath (Join-Path $yayin $gerekli))) { throw "Eksik yayın dosyası: $gerekli" }
}
& $Iscc "/DPublishDir=$yayin" "/DSetupOutput=$sonuc" (Join-Path $PSScriptRoot 'ArizaBakimTakip.iss')
if ($LASTEXITCODE -ne 0) { throw 'Setup derlemesi başarısız.' }
Write-Host "Setup: $sonuc\ArizaBakimTakip_Setup.exe"
