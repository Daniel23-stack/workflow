var builder = DistributedApplication.CreateBuilder(args);

// EventStore
var eventstore = builder.AddContainer("eventstore", "eventstore/eventstore", "23.10.0-jammy")
    .WithEnvironment("EVENTSTORE_CLUSTER_SIZE", "1")
    .WithEnvironment("EVENTSTORE_RUN_PROJECTIONS", "All")
    .WithEnvironment("EVENTSTORE_START_STANDARD_PROJECTIONS", "true")
    .WithEnvironment("EVENTSTORE_INSECURE", "true")
    .WithEnvironment("EVENTSTORE_ENABLE_EXTERNAL_TCP", "true")
    .WithEnvironment("EVENTSTORE_ENABLE_ATOM_PUB_OVER_HTTP", "true")
    .WithHttpEndpoint(2113, name: "http", targetPort: 2113)
    .WithEndpoint("tcp", e => {
        e.Port = 1113;
        e.TargetPort = 1113;
    });

// PostgreSQL for Keycloak - using container instead of AddPostgres
var postgres = builder.AddContainer("postgres", "postgres", "16-alpine")
    .WithEnvironment("POSTGRES_DB", "keycloak")
    .WithEnvironment("POSTGRES_USER", "keycloak")
    .WithEnvironment("POSTGRES_PASSWORD", "keycloak")
    .WithEndpoint(5432, name: "postgres", targetPort: 5432);

// Keycloak
var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "25.0")
    .WithEnvironment("KEYCLOAK_ADMIN", "admin")
    .WithEnvironment("KEYCLOAK_ADMIN_PASSWORD", "admin")
    .WithEnvironment("KC_DB", "postgres")
    .WithEnvironment("KC_DB_URL_HOST", postgres.Resource.Name)
    .WithEnvironment("KC_DB_URL_DATABASE", "keycloak")
    .WithEnvironment("KC_DB_USERNAME", "keycloak")
    .WithEnvironment("KC_DB_PASSWORD", "keycloak")
    .WithEnvironment("KC_HTTP_ENABLED", "true")
    .WithHttpEndpoint(8081, name: "http", targetPort: 8080);

// Rule Engine Service (FastAPI) - Reference existing container from docker-compose
// Note: Run docker-compose up first to build and start rule-engine and frontend
var ruleEngine = builder.AddContainer("rule-engine", "workflow-rule-engine", "latest")
    .WithHttpEndpoint(8000, name: "http", targetPort: 8000);

// BPM Engine Service
var bpmEngine = builder.AddProject("bpm-engine", "../WorkflowOrchestrator.BpmEngine/WorkflowOrchestrator.BpmEngine.csproj")
    .WithEnvironment("EventStore__ConnectionString", "esdb://localhost:2113?tls=false")
    .WithEnvironment("RuleEngine__BaseUrl", "http://localhost:8000");

// Frontend (Next.js) - Commented out - run directly with: cd frontend/workflow-ui && npm install && npm run dev
// Uncomment after building the Docker image: docker build -t workflow-frontend:latest frontend/workflow-ui
// var frontend = builder.AddContainer("frontend", "workflow-frontend", "latest")
//     .WithHttpEndpoint(3000, name: "http", targetPort: 3000)
//     .WithEnvironment("NEXT_PUBLIC_API_BASE_URL", "http://localhost:5000");

var app = builder.Build();

app.Run();
