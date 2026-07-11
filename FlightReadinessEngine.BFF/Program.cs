using FlightReadinessEngine.BFF.Services;
using FlightReadinessEngine.BFF.Services.Agent;

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel for GCP Cloud Run (port 8080) - only in Production
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.ConfigureKestrel(serverOptions =>
    {
        serverOptions.ListenAnyIP(8080);
    });
}

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Flight Readiness BFF API",
        Version = "v2.0",
        Description = "Backend for Frontend API with Dashboard and Agentic endpoints for Flight Readiness Engine",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Flight Operations Team"
        }
    });
    
    // Group endpoints by tag
    options.TagActionsBy(api =>
    {
        if (api.ActionDescriptor is Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor descriptor)
        {
            return new[] { descriptor.ControllerName };
        }
        return new[] { "Default" };
    });
    
    options.DocInclusionPredicate((name, api) => true);
});

// Configure HttpClient for Function App
var functionAppBaseUrl = Environment.GetEnvironmentVariable("FUNCTION_APP_BASE_URL") 
                        ?? builder.Configuration["FunctionApp:BaseUrl"] 
                        ?? "http://localhost:7041";

var timeoutSeconds = builder.Configuration.GetValue<int>("FunctionApp:TimeoutSeconds", 120);

builder.Services.AddHttpClient<IFunctionAppClient, FunctionAppClient>(client =>
{
    client.BaseAddress = new Uri(functionAppBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("User-Agent", "FlightReadiness-BFF/2.0");
});

// Register application services
builder.Services.AddScoped<IIntentClassifierService, IntentClassifierService>();
builder.Services.AddScoped<IReadinessOrchestratorService, ReadinessOrchestratorService>();
builder.Services.AddScoped<IAgentIntentClassifier, AgentIntentClassifier>();

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

// Add CORS for React frontend
var allowedOrigins = Environment.GetEnvironmentVariable("FRONTEND_URL")?.Split(',')
                    ?? builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                    ?? new[] { "http://localhost:3000", "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Add response compression for production
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Flight Readiness BFF API v2.0");
    options.RoutePrefix = "swagger"; // Serve Swagger UI at /swagger
    options.DisplayRequestDuration();
    options.DocumentTitle = "Flight Readiness BFF API Documentation";
});

app.UseResponseCompression();

// Remove HTTPS redirection for GCP Cloud Run (handled by load balancer)
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

// Map health check endpoints
app.MapHealthChecks("/health");
app.MapHealthChecks("/api/health");

// Root endpoint
app.MapGet("/", () => Results.Ok(new
{
    service = "Flight Readiness BFF API",
    version = "2.0",
    status = "running",
    timestamp = DateTime.UtcNow,
    endpoints = new
    {
        dashboardApis = "/api/dashboard/*",
        agentApis = "/api/agent/*",
        health = "/health",
        documentation = "/swagger"
    }
}))
.WithTags("Default")
.WithName("Root");

app.Run();
