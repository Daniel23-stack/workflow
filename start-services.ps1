# Workflow Orchestrator - Service Startup Script

Write-Host "Starting Workflow Orchestrator Services..." -ForegroundColor Green
Write-Host ""

# Check if infrastructure is running
Write-Host "Checking infrastructure services..." -ForegroundColor Yellow
docker ps --filter "name=workflow" --format "table {{.Names}}\t{{.Status}}"

Write-Host ""
Write-Host "Starting services in separate windows..." -ForegroundColor Yellow
Write-Host ""

# Start Rule Engine (FastAPI)
Write-Host "Starting Rule Engine on port 8000..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\services\rule-engine'; python -m uvicorn app.main:app --host 0.0.0.0 --port 8000"

Start-Sleep -Seconds 2

# Start .NET Aspire AppHost (includes BPM Engine)
Write-Host "Starting .NET Aspire AppHost (BPM Engine)..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\WorkflowOrchestrator.AppHost'; dotnet run"

Start-Sleep -Seconds 2

# Start Next.js Frontend
Write-Host "Starting Next.js Frontend on port 3000..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\frontend\workflow-ui'; npm run dev"

Write-Host ""
Write-Host "Services are starting in separate windows." -ForegroundColor Green
Write-Host ""
Write-Host "Service URLs:" -ForegroundColor Yellow
Write-Host "  - Frontend (Next.js):     http://localhost:3000" -ForegroundColor White
Write-Host "  - BPM Engine API:         http://localhost:5000" -ForegroundColor White
Write-Host "  - Rule Engine API:         http://localhost:8000" -ForegroundColor White
Write-Host "  - Keycloak:                http://localhost:8081" -ForegroundColor White
Write-Host "  - EventStore:              http://localhost:2113" -ForegroundColor White
Write-Host ""
Write-Host "Press any key to exit this script (services will continue running)..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

