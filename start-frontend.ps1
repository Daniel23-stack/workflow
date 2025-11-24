# Start Frontend Development Server
Write-Host "Starting Frontend..." -ForegroundColor Green

$frontendPath = Join-Path $PSScriptRoot "frontend\workflow-ui"

if (-not (Test-Path $frontendPath)) {
    Write-Host "Error: Frontend directory not found at $frontendPath" -ForegroundColor Red
    exit 1
}

Push-Location $frontendPath

# Check if node_modules exists
if (-not (Test-Path "node_modules")) {
    Write-Host "Installing dependencies..." -ForegroundColor Yellow
    npm install
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Error: Failed to install dependencies" -ForegroundColor Red
        Pop-Location
        exit 1
    }
}

Write-Host "Starting Next.js development server..." -ForegroundColor Cyan
Write-Host "Frontend will be available at: http://localhost:3000" -ForegroundColor Green
Write-Host ""

npm run dev

Pop-Location

