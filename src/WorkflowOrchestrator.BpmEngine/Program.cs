using Microsoft.Extensions.Hosting;
using WorkflowOrchestrator.BpmEngine.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EventStore configuration - using in-memory implementation for now
// To use real EventStore, uncomment the following and add EventStore.Client package:
// var eventStoreConnectionString = builder.Configuration.GetConnectionString("EventStore") 
//     ?? "esdb://localhost:2113?tls=false";
// var settings = EventStoreClientSettings.Create(eventStoreConnectionString);
// builder.Services.AddSingleton(new EventStoreClient(settings));
// builder.Services.AddScoped<IEventStoreService, EventStoreService>();

// Using in-memory event store for development
builder.Services.AddScoped<IEventStoreService, InMemoryEventStoreService>();

// Register services
builder.Services.AddScoped<IWorkflowEngine, WorkflowEngine>();
builder.Services.AddScoped<IWorkflowDefinitionRepository, WorkflowDefinitionRepository>();
builder.Services.AddScoped<IWorkflowInstanceRepository, WorkflowInstanceRepository>();
builder.Services.AddScoped<IRuleEngineClient, RuleEngineClient>();

// HTTP client for rule engine
builder.Services.AddHttpClient<IRuleEngineClient, RuleEngineClient>(client =>
{
    var ruleEngineUrl = builder.Configuration["RuleEngine:BaseUrl"] ?? "http://localhost:8000";
    client.BaseAddress = new Uri(ruleEngineUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

