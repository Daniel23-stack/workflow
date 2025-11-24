# Workflow Automation & Low-Code Orchestrator

A comprehensive microservices-based workflow automation platform built with .NET Aspire, featuring a BPM engine, rule-based execution, event sourcing, and a drag-and-drop workflow designer.

## Architecture

- **BPM Engine Service** (.NET 8): Core workflow execution engine with state machine
- **Rule Engine Service** (FastAPI/Python): Rule-based execution and decision logic
- **Event Store**: Event sourcing and CQRS with EventStore DB
- **Keycloak**: Authentication and authorization
- **Next.js Frontend**: Drag-and-drop workflow designer UI with React Flow
- **.NET Aspire Host**: Service orchestration, service discovery, and observability

## Prerequisites

- .NET 10 SDK
- Docker Desktop (for infrastructure services)
- Node.js 18+ and npm (for frontend)
- Python 3.11+ (for rule engine)

## Getting Started

### 1. Start Infrastructure Services

Start EventStore, Keycloak, and PostgreSQL using Docker Compose:

```bash
cd infrastructure
docker-compose up -d
```

This will start:
- EventStore DB on port 2113 (HTTP) and 1113 (TCP)
- PostgreSQL on port 5432
- Keycloak on port 8080 (admin/admin)

### 2. Start Rule Engine Service

```bash
cd services/rule-engine
pip install -r requirements.txt
uvicorn app.main:app --host 0.0.0.0 --port 8000
```

Or using Docker:

```bash
cd services/rule-engine
docker build -t rule-engine .
docker run -p 8000:8000 rule-engine
```

### 3. Start .NET Aspire AppHost

The Aspire AppHost orchestrates the BPM Engine and infrastructure services:

```bash
cd src/WorkflowOrchestrator.AppHost
dotnet run
```

This will:
- Start the BPM Engine service
- Configure service discovery
- Set up observability with OpenTelemetry
- Provide a dashboard at the Aspire dashboard URL

### 4. Start Next.js Frontend

```bash
cd frontend/workflow-ui
npm install
npm run dev
```

The frontend will be available at http://localhost:3000

## Project Structure

```
2025_projects/
├── src/
│   ├── WorkflowOrchestrator.AppHost/          # .NET Aspire orchestration host
│   ├── WorkflowOrchestrator.BpmEngine/        # .NET 8 BPM engine service
│   ├── WorkflowOrchestrator.Shared/           # Shared contracts/models
│   └── WorkflowOrchestrator.ServiceDefaults/  # Aspire service defaults
├── services/
│   └── rule-engine/                            # FastAPI rule engine service
├── frontend/
│   └── workflow-ui/                            # Next.js drag-and-drop UI
└── infrastructure/
    ├── docker-compose.yml                      # Keycloak, EventStore, etc.
    └── keycloak/
        └── realm-config.json                   # Keycloak realm configuration
```

## Features

### Workflow Designer
- Drag-and-drop workflow creation with React Flow
- Support for Start, Task, Decision, Gateway, and End nodes
- Visual workflow definition and editing

### Workflow Execution
- Create workflow instances from definitions
- Execute workflows with state machine
- Task management and tracking
- Integration with rule engine for decision logic

### Event Sourcing & CQRS
- All workflow events stored in EventStore
- CQRS read models for efficient querying
- Event replay capabilities

### Rule Engine
- Rule-based decision making
- Condition evaluation
- Integration with workflow execution

## API Endpoints

### Workflow Definitions
- `GET /api/workflowdefinitions` - List all definitions
- `GET /api/workflowdefinitions/{id}` - Get definition by ID
- `POST /api/workflowdefinitions` - Create new definition
- `PUT /api/workflowdefinitions/{id}` - Update definition
- `DELETE /api/workflowdefinitions/{id}` - Delete definition

### Workflow Instances
- `GET /api/workflowinstances` - List all instances
- `GET /api/workflowinstances/{id}` - Get instance by ID
- `POST /api/workflowinstances` - Create new instance
- `POST /api/workflowinstances/{id}/start` - Start instance
- `POST /api/workflowinstances/{id}/execute` - Execute next step

### Rule Engine
- `POST /api/rules/execute` - Execute a rule
- `GET /api/rules` - List available rules

## Development

### Building the Solution

```bash
dotnet build
```

### Running Tests

```bash
dotnet test
```

### Keycloak Configuration

Default credentials:
- Admin: admin/admin
- User: user/user

The realm configuration is in `infrastructure/keycloak/realm-config.json`

## License

MIT

