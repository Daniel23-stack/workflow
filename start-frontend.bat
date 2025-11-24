@echo off
echo Starting Frontend...
cd frontend\workflow-ui

if not exist node_modules (
    echo Installing dependencies...
    call npm install
    if errorlevel 1 (
        echo Error: Failed to install dependencies
        pause
        exit /b 1
    )
)

echo Starting Next.js development server...
echo Frontend will be available at: http://localhost:3000
echo.
call npm run dev

