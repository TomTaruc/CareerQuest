# CareerQuest — Start FastAPI Backend (Local Development)
$ErrorActionPreference = "Stop"
$backendDir = Join-Path $PSScriptRoot "..\backend"
Set-Location $backendDir

if (-not (Test-Path ".venv\Scripts\uvicorn.exe")) {
    Write-Host "Creating Python virtual environment and installing dependencies..." -ForegroundColor Cyan
    python -m venv .venv
    .\.venv\Scripts\pip install -r requirements.txt
}

Write-Host "Starting CareerQuest FastAPI backend at http://127.0.0.1:8000 ..." -ForegroundColor Green
.\.venv\Scripts\uvicorn app.main:app --host 127.0.0.1 --port 8000
