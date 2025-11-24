# Workflow Orchestrator - Unified Startup Script
# This script starts everything in one host using Docker Compose + Aspire

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Workflow Orchestrator - Unified Host" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check prerequisites
Write-Host "Checking prerequisites..." -ForegroundColor Yellow
$dockerRunning = docker info 2>&1 | Out-Null
if (-not $dockerRunning) {
    Write-Host "ERROR: Docker is not running!" -ForegroundColor Red
    exit 1
}

$dotnetInstalled = dotnet --version 2>&1
if (-not $dotnetInstalled) {
    Write-Host "ERROR: .NET SDK is not installed!" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Docker is running" -ForegroundColor Green
Write-Host "✓ .NET SDK is installed ($dotnetInstalled)" -ForegroundColor Green
Write-Host ""

# Step 1: Build Docker images for rule-engine and frontend
Write-Host "Step 1: Building Docker images..." -ForegroundColor Yellow
Write-Host "  Building rule-engine..." -ForegroundColor Cyan
docker build -t workflow-rule-engine:latest ../services/rule-engine
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to build rule-engine image" -ForegroundColor Red
    exit 1
}

Write-Host "  Building frontend..." -ForegroundColor Cyan
docker build -t workflow-frontend:latest ../frontend/workflow-ui
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to build frontend image" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Docker images built successfully" -ForegroundColor Green
Write-Host ""

# Step 2: Start infrastructure services (EventStore, PostgreSQL, Keycloak)
Write-Host "Step 2: Starting infrastructure services..." -ForegroundColor Yellow
Push-Location infrastructure
docker-compose up -d eventstore postgres keycloak
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to start infrastructure services" -ForegroundColor Red
    Pop-Location
    exit 1
}
Pop-Location
Write-Host "✓ Infrastructure services started" -ForegroundColor Green
Write-Host ""

# Step 3: Start application services (rule-engine, frontend)
Write-Host "Step 3: Starting application services..." -ForegroundColor Yellow
Push-Location infrastructure
docker-compose up -d rule-engine frontend
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to start application services" -ForegroundColor Red
    Pop-Location
    exit 1
}
Pop-Location
Write-Host "✓ Application services started" -ForegroundColor Green
Write-Host ""

# Step 4: Start .NET Aspire AppHost (includes BPM Engine)
Write-Host "Step 4: Starting .NET Aspire AppHost..." -ForegroundColor Yellow
Write-Host "  This will start the BPM Engine and provide the Aspire dashboard" -ForegroundColor Gray
Write-Host ""

Push-Location src/WorkflowOrchestrator.AppHost
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD'; dotnet run"
Pop-Location

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  All Services Starting!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Service URLs:" -ForegroundColor Yellow
Write-Host "  🎨 Frontend UI:        http://localhost:3000" -ForegroundColor White
Write-Host "  ⚙️  BPM Engine API:     http://localhost:5000" -ForegroundColor White
Write-Host "  🔧 Rule Engine API:     http://localhost:8000" -ForegroundColor White
Write-Host "  🔐 Keycloak Admin:      http://localhost:8081" -ForegroundColor White
Write-Host "  📊 EventStore:          http://localhost:2113" -ForegroundColor White
Write-Host "  📈 Aspire Dashboard:    (check the PowerShell window)" -ForegroundColor White
Write-Host ""
Write-Host "Note: Services may take a few moments to fully start." -ForegroundColor Gray
Write-Host "Check the Aspire dashboard window for service status." -ForegroundColor Gray
Write-Host ""
Write-Host "Press any key to view service status..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

Write-Host ""
Write-Host "Service Status:" -ForegroundColor Cyan
docker ps --filter "name=workflow" --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"

