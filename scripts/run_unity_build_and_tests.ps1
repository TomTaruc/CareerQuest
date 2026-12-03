# CareerQuest — Batch-Mode Unity Build & Test Pipeline
# Executes:
#   1. CareerQuestProjectBuilder.BuildAll (imports pixel art, builds 7 scenes + prefabs)
#   2. Unity Edit Mode Tests (NUnit XML report)
#   3. Unity Play Mode Tests (NUnit XML report)
#   4. CareerQuestProjectBuilder.BuildWebGL (outputs Builds/WebGL)

$ErrorActionPreference = "Stop"
$projectPath = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$unityExe = "C:\Users\motar\Unity\Editors\6000.3.30f1\Editor\Unity.exe"
$logsDir = Join-Path $projectPath "qa\logs"
New-Item -ItemType Directory -Force $logsDir | Out-Null

if (-not (Test-Path $unityExe)) {
    throw "Unity 6000.3.30f1 not found at $unityExe. Run scripts\finish_unity_setup.ps1 as Administrator first."
}

Write-Host "[1/4] Building scenes, prefabs, and pixel-art asset catalog..." -ForegroundColor Cyan
& $unityExe -batchmode -quit -projectPath $projectPath `
    -executeMethod CareerQuest.Editor.CareerQuestProjectBuilder.BuildAll `
    -logFile (Join-Path $logsDir "build_all.log")
if ($LASTEXITCODE -ne 0) { throw "BuildAll failed with exit code $LASTEXITCODE. See qa\logs\build_all.log" }

Write-Host "[2/4] Running Unity Edit Mode Tests..." -ForegroundColor Cyan
& $unityExe -batchmode -projectPath $projectPath `
    -runTests -testPlatform EditMode `
    -testResults (Join-Path $logsDir "editmode_results.xml") `
    -logFile (Join-Path $logsDir "editmode_tests.log")
if ($LASTEXITCODE -ne 0) { throw "EditMode tests failed with exit code $LASTEXITCODE. See qa\logs\editmode_results.xml" }

Write-Host "[3/4] Running Unity Play Mode Tests..." -ForegroundColor Cyan
& $unityExe -batchmode -projectPath $projectPath `
    -runTests -testPlatform PlayMode `
    -testResults (Join-Path $logsDir "playmode_results.xml") `
    -logFile (Join-Path $logsDir "playmode_tests.log")
if ($LASTEXITCODE -ne 0) { throw "PlayMode tests failed with exit code $LASTEXITCODE. See qa\logs\playmode_results.xml" }

Write-Host "[4/4] Building Unity WebGL release..." -ForegroundColor Cyan
& $unityExe -batchmode -quit -projectPath $projectPath `
    -executeMethod CareerQuest.Editor.CareerQuestProjectBuilder.BuildWebGL `
    -logFile (Join-Path $logsDir "build_webgl.log")
if ($LASTEXITCODE -ne 0) { throw "WebGL build failed with exit code $LASTEXITCODE. See qa\logs\build_webgl.log" }

Write-Host "`nAll Unity builds and tests succeeded!" -ForegroundColor Green
