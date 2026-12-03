# CareerQuest — Batch-Mode Unity Build & Test Pipeline
# Executes:
#   1. CareerQuestProjectBuilder.BuildAll (imports pixel art, builds 7 scenes + prefabs)
#   2. Unity Edit Mode Tests (NUnit XML report)
#   3. Unity Play Mode Tests (NUnit XML report + visual QA renders)
#   4. CareerQuestProjectBuilder.BuildWebGL (outputs Builds/WebGL)

$ErrorActionPreference = "Stop"
$projectPath = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$unityExe = "C:\Users\motar\Unity\Editors\6000.3.30f1\Editor\Unity.exe"
$logsDir = Join-Path $projectPath "qa\logs"
New-Item -ItemType Directory -Force $logsDir | Out-Null

if (-not (Test-Path $unityExe)) {
    throw "Unity 6000.3.30f1 not found at $unityExe. Run scripts\finish_unity_setup.ps1 as Administrator first."
}

function Invoke-UnityStep([string]$label, [string[]]$args, [string]$logName) {
    Write-Host $label -ForegroundColor Cyan
    $logPath = Join-Path $logsDir $logName
    $fullArgs = @("-batchmode", "-projectPath", $projectPath) + $args + @("-logFile", $logPath)
    $p = Start-Process -FilePath $unityExe -ArgumentList $fullArgs -PassThru -Wait
    if ($p.ExitCode -ne 0) {
        throw "$label failed with exit code $($p.ExitCode). Inspect $logPath"
    }
}

Invoke-UnityStep "[1/4] Building scenes, prefabs, and pixel-art asset catalog..." `
    @("-nographics", "-quit", "-executeMethod", "CareerQuest.Editor.CareerQuestProjectBuilder.BuildAll") `
    "build_all.log"

Invoke-UnityStep "[2/4] Running Unity Edit Mode Tests..." `
    @("-nographics", "-runTests", "-testPlatform", "EditMode", "-testResults", (Join-Path $logsDir "editmode_results.xml")) `
    "editmode_tests.log"

Invoke-UnityStep "[3/4] Running Unity Play Mode Tests & Visual Captures..." `
    @("-runTests", "-testPlatform", "PlayMode", "-testResults", (Join-Path $logsDir "playmode_results.xml")) `
    "playmode_tests.log"

Invoke-UnityStep "[4/4] Building Unity WebGL release..." `
    @("-nographics", "-quit", "-executeMethod", "CareerQuest.Editor.CareerQuestProjectBuilder.BuildWebGL") `
    "build_webgl.log"

Write-Host "`nAll Unity builds and tests succeeded!" -ForegroundColor Green
