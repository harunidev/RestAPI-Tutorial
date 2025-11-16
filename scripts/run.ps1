# PowerShell script to run the Task Manager API
# Usage: .\scripts\run.ps1

Write-Host "Starting Task Manager API..." -ForegroundColor Green
Write-Host ""

# Navigate to the API project directory
$projectPath = Join-Path $PSScriptRoot "..\src\TaskManager.Api"

if (-not (Test-Path $projectPath)) {
    Write-Host "Error: Project directory not found at $projectPath" -ForegroundColor Red
    exit 1
}

Set-Location $projectPath

# Run the application
Write-Host "Running: dotnet run" -ForegroundColor Yellow
Write-Host ""
dotnet run

