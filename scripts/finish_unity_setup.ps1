# CareerQuest — Finish Unity 6.3 LTS + WebGL Setup (One-Time User Step)
# Run this script in an elevated PowerShell ("Run as Administrator") to install
# the already-downloaded Unity 6.3 LTS (6000.3.30f1) Editor + Web Build Support
# into C:\Users\motar\Unity\Editors\6000.3.30f1, register it with Unity CLI,
# and sign in / activate a free Unity Personal license.

$ErrorActionPreference = "Stop"
$downloads = "$env:APPDATA\UnityHub\downloads"
$targetDir = "C:\Users\motar\Unity\Editors\6000.3.30f1"
$editorExe = Join-Path $downloads "UnitySetup64-6000.3.30f1.exe"
$webglExe  = Join-Path $downloads "UnitySetup-WebGL-Support-for-Editor-6000.3.30f1.exe"
$unityCli  = "$env:LOCALAPPDATA\Unity\bin\unity.exe"

New-Item -ItemType Directory -Force $targetDir | Out-Null

if (-not (Test-Path (Join-Path $targetDir "Editor\Unity.exe"))) {
    Write-Host "[1/4] Installing Unity 6000.3.30f1 Editor into $targetDir ..." -ForegroundColor Cyan
    Start-Process $editorExe -ArgumentList "/S", "/D=$targetDir" -Wait
} else {
    Write-Host "[1/4] Unity 6000.3.30f1 Editor already installed." -ForegroundColor Green
}

Write-Host "[2/4] Installing Web Build Support module into $targetDir ..." -ForegroundColor Cyan
Start-Process $webglExe -ArgumentList "/S", "/D=$targetDir" -Wait

Write-Host "[3/4] Registering Editor with Unity CLI and setting default ..." -ForegroundColor Cyan
& $unityCli editors add (Join-Path $targetDir "Editor")
& $unityCli editors default 6000.3.30f1

Write-Host "[4/4] Checking Unity sign-in & Personal license ..." -ForegroundColor Cyan
& $unityCli auth status
if ($LASTEXITCODE -ne 0) {
    Write-Host "Opening browser to sign in to Unity..." -ForegroundColor Yellow
    & $unityCli auth login
}
& $unityCli license status
if ($LASTEXITCODE -ne 0) {
    Write-Host "Activating free Unity Personal license..." -ForegroundColor Yellow
    & $unityCli license activate --personal --accept-eula
}

Write-Host "`nUnity 6.3 LTS + WebGL setup complete!" -ForegroundColor Green
& $unityCli editors --installed
