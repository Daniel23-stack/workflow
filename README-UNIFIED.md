# Workflow Orchestrator - Unified Host Setup

This guide shows how to run the entire Workflow Orchestrator system from a single host using Docker Compose and .NET Aspire.

## Quick Start (One Command)

Run the unified startup script:

```powershell
.\start-all.ps1
```

This script will:
1. Build Docker images for rule-engine and frontend
2. Start all infrastructure services (EventStore, PostgreSQL, Keycloak)
3. Start application services (rule-engine, frontend)
4. Start .NET Aspire AppHost (BPM Engine)

## Manual Setup

### Option 1: Using Docker Compose + Aspire (Recommended)

1. **Build Docker images:**
   ```bash
   docker build -t workflow-rule-engine:latest services/rule-engine
   docker build -t workflow-frontend:latest frontend/workflow-ui
   ```

2. **Start all services:**
   ```bash
   cd infrastructure
   docker-compose up -d
   ```

3. **Start Aspire AppHost:**
   ```bash
   cd src/WorkflowOrchestrator.AppHost
   dotnet run
   ```

### Option 2: Using Aspire Only

The Aspire AppHost is configured to orchestrate all services. However, you need to build the Docker images first:

1. Build images:
   ```bash
   docker build -t workflow-rule-engine:latest services/rule-engine
   docker build -t workflow-frontend:latest frontend/workflow-ui
   ```

2. Start infrastructure:
   ```bash
   cd infrastructure
   docker-compose up -d eventstore postgres keycloak
   ```

3. Start Aspire (it will start rule-engine, frontend, and BPM engine):
   ```bash
   cd src/WorkflowOrchestrator.AppHost
   dotnet run
   ```

## Service URLs

Once all services are running:

- **Frontend UI**: http://localhost:3000
- **BPM Engine API**: http://localhost:5000
- **Rule Engine API**: http://localhost:8000
- **Keycloak Admin**: http://localhost:8081 (admin/admin)
- **EventStore**: http://localhost:2113
- **Aspire Dashboard**: Check the console output for the URL

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│              .NET Aspire AppHost                        │
│  ┌──────────────────────────────────────────────────┐  │
│  │  BPM Engine (.NET 8)                            │  │
│  └──────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
           │                    │                    │
           ▼                    ▼                    ▼
┌──────────────────┐  ┌──────────────────┐  ┌──────────────┐
│  Rule Engine     │  │  Frontend        │  │ EventStore   │
│  (FastAPI)       │  │  (Next.js)       │  │              │
│  Port: 8000      │  │  Port: 3000      │  │ Port: 2113   │
└──────────────────┘  └──────────────────┘  └──────────────┘
           │                    │                    │
           └────────────────────┴────────────────────┘
                                │
                    ┌───────────┴───────────┐
                    │  Docker Network      │
                    └───────────┬───────────┘
                                │
        ┌───────────────────────┼───────────────────────┐
        ▼                       ▼                       ▼
┌──────────────┐      ┌──────────────┐      ┌──────────────┐
│  Keycloak    │      │  PostgreSQL   │      │  EventStore  │
│  Port: 8081  │      │  Port: 5432   │      │  Port: 2113  │
└──────────────┘      └──────────────┘      └──────────────┘
```

## Troubleshooting

### Services not starting

1. Check Docker is running:
   ```bash
   docker ps
   ```

2. Check service logs:
   ```bash
   docker-compose logs -f
   ```

3. Check Aspire logs in the PowerShell window

### Port conflicts

If ports are already in use, update the ports in:
- `infrastructure/docker-compose.yml`
- `src/WorkflowOrchestrator.AppHost/AppHost.cs`

### Frontend can't connect to API

Ensure the `NEXT_PUBLIC_API_BASE_URL` environment variable is set correctly. It should point to the BPM Engine URL (typically http://localhost:5000).

## Stopping Services

To stop all services:

```bash
cd infrastructure
docker-compose down
```

Then stop the Aspire AppHost (Ctrl+C in its window).

## Development Mode

For development with hot-reload:

1. Run infrastructure and rule-engine/frontend via docker-compose
2. Run Aspire AppHost separately for BPM Engine development
3. Frontend and rule-engine will hot-reload if volumes are mounted

