# Flight Readiness Engine - BFF (Backend for Frontend)

A .NET 8 Backend for Frontend API that provides intelligent routing and data aggregation for the Flight Readiness Engine. This BFF implements a dual-architecture approach with Dashboard APIs (direct data access) and Agentic APIs (AI-powered natural language queries).

## Architecture Overview

### Dual API Architecture

1. **Dashboard APIs** (`/api/dashboard/*`)
   - Direct GET endpoints for structured dashboard data
   - Flight-first / Aircraft-first views
   - Clear red/green readiness status
   - Six domain-specific dashboards:
     - Maintenance Dashboard
     - Crew Dashboard
     - Flight Plan Dashboard
     - Ground Operations Dashboard
     - Fuel Dashboard
     - Parts Dashboard
     - Grounded Aircraft Dashboard

2. **Agentic APIs** (`/api/agent/*`)
   - POST endpoints for natural language queries
   - AI-powered intent classification
   - Dynamic agent routing based on query context
   - Six specialized agents:
     - MaintenanceAgent
     - CrewAgent
     - FlightPlanAgent
     - GroundAgent
     - PartsAgent
     - GroundedAircraftAgent
     - ComprehensiveAgent

### Technology Stack

- **.NET 8.0**: Modern C# framework
- **ASP.NET Core**: Web API framework
- **Azure Functions v4**: Backend function app integration
- **Google Cloud Platform**: Deployment target (Cloud Run)
- **Swagger/OpenAPI**: API documentation

## Project Structure

```
FlightReadinessEngine.BFF/
├── Controllers/
│   ├── DashboardController.cs       # Dashboard GET endpoints
│   ├── AgentController.cs           # Agentic POST endpoints
│   └── ReadinessController.cs       # Legacy unified endpoint
├── Models/
│   ├── Dashboard/
│   │   └── DashboardModels.cs       # Dashboard card models
│   ├── Agent/
│   │   └── AgentModels.cs           # Agent query/response models
│   ├── BffResponseModels.cs         # Common response models
│   └── QueryRequest.cs              # Request models
├── Services/
│   ├── Agent/
│   │   ├── AgentIntentClassifier.cs # Intent classification logic
│   │   └── IAgentIntentClassifier.cs
│   ├── FunctionAppClient.cs         # HTTP client for Function App
│   ├── IntentClassifierService.cs   # Legacy intent classifier
│   └── ReadinessOrchestratorService.cs
├── appsettings.json                 # Development configuration
├── appsettings.Production.json      # Production configuration
├── Dockerfile                       # Container image definition
├── Program.cs                       # Application startup
└── FlightReadinessEngine.BFF.csproj

## API Endpoints

### Dashboard Endpoints

#### Maintenance Dashboard
```http
GET /api/dashboard/maintenance?timeWindow=next_2_hours&flightIds=AI-102,AA-123
```

Response:
```json
{
  "success": true,
  "dashboardType": "maintenance",
  "data": [
    {
      "flightId": "AI-102",
      "aircraftId": "N12345",
      "status": "not_ready",
      "title": "Critical Maintenance Issue",
      "severity": "high",
      "actionItems": [
        {
          "description": "Engine inspection required",
          "priority": "high",
          "estimatedTime": "2 hours"
        }
      ]
    }
  ]
}
```

#### Crew Dashboard
```http
GET /api/dashboard/crew?timeWindow=next_6_hours
```

#### Flight Plan Dashboard
```http
GET /api/dashboard/flightplan?flightIds=AI-102
```

#### Ground Operations Dashboard
```http
GET /api/dashboard/ground
```

#### Fuel Dashboard
```http
GET /api/dashboard/fuel
```

#### Parts Dashboard
```http
GET /api/dashboard/parts
```

#### Grounded Aircraft Dashboard
```http
GET /api/dashboard/grounded
```

#### Quick Views
```http
GET /api/dashboard/quick/departures-next-2-hours
GET /api/dashboard/quick/not-ready
```

### Agentic Endpoints

#### Process Natural Language Query
```http
POST /api/agent/query
Content-Type: application/json

{
  "userQuery": "Is flight AI-102 on tomorrow 10:00 AM departure ready?",
  "context": {
    "userId": "user123",
    "sessionId": "session456"
  }
}
```

Response:
```json
{
  "success": true,
  "query": "Is flight AI-102 on tomorrow 10:00 AM departure ready?",
  "intent": "comprehensive_readiness",
  "agent": "comprehensive_agent",
  "extractedEntities": ["AI-102", "tomorrow", "10:00 AM"],
  "analysis": {
    "summary": "Flight AI-102 has 2 critical blockers",
    "data": { /* detailed readiness data */ },
    "confidence": "high",
    "explainability": "Maintenance and crew issues detected"
  },
  "recommendations": [
    {
      "action": "Complete engine inspection",
      "priority": "high",
      "estimatedImpact": "2 hours delay"
    }
  ]
}
```

#### Get Agent Capabilities
```http
GET /api/agent/capabilities
```

#### Get Sample Queries
```http
GET /api/agent/samples
```

### Health Check
```http
GET /health
GET /api/health
```

## Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `FUNCTION_APP_BASE_URL` | Azure Function App URL | `http://localhost:7041` |
| `FRONTEND_URL` | Allowed CORS origins (comma-separated) | `http://localhost:3000,http://localhost:5173` |
| `ASPNETCORE_ENVIRONMENT` | Environment name | `Development` |

### appsettings.json Structure

```json
{
  "FunctionApp": {
    "BaseUrl": "http://localhost:7041",
    "TimeoutSeconds": 120,
    "RetryCount": 3,
    "RetryDelaySeconds": 2
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:3000"]
  }
}
```

## Development

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- Azure Function App (FlightReadinessEngine-Functions) running on port 7041

### Running Locally

```powershell
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run

# Or use Visual Studio launch profiles
# The API will be available at:
# - http://localhost:5000 (Kestrel)
# - https://localhost:5001 (Kestrel HTTPS)
# - Swagger UI at http://localhost:5000
```

### Testing Endpoints

Use the Swagger UI at the root URL or test with PowerShell:

```powershell
# Test dashboard endpoint
Invoke-RestMethod -Uri "http://localhost:5000/api/dashboard/maintenance" -Method Get

# Test agent endpoint
$body = @{
    userQuery = "Which aircraft have pending critical maintenance?"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/agent/query" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

## Deployment to Google Cloud Platform

### Prerequisites

- Google Cloud SDK installed
- GCP project created
- Docker installed (for local testing)
- Cloud Run API enabled

### Deployment Steps

#### 1. Build and Test Docker Image Locally

```powershell
# Navigate to the BFF directory
cd FlightReadinessEngine.BFF

# Build Docker image
docker build -t flight-readiness-bff:local -f Dockerfile .

# Run locally
docker run -p 8080:8080 `
  -e FUNCTION_APP_BASE_URL="http://your-function-app-url" `
  -e ASPNETCORE_ENVIRONMENT="Production" `
  flight-readiness-bff:local

# Test health endpoint
Invoke-RestMethod -Uri "http://localhost:8080/health"
```

#### 2. Deploy to Cloud Run using Cloud Build

```powershell
# Set your GCP project
gcloud config set project YOUR_PROJECT_ID

# Submit build and deploy
gcloud builds submit --config=../cloudbuild.yaml `
  --substitutions=_FUNCTION_APP_URL="http://your-function-app-url"
```

#### 3. Manual Cloud Run Deployment

```powershell
# Build and push to Google Container Registry
docker build -t gcr.io/YOUR_PROJECT_ID/flight-readiness-bff:latest -f Dockerfile .
docker push gcr.io/YOUR_PROJECT_ID/flight-readiness-bff:latest

# Deploy to Cloud Run
gcloud run deploy flight-readiness-bff `
  --image gcr.io/YOUR_PROJECT_ID/flight-readiness-bff:latest `
  --platform managed `
  --region us-central1 `
  --allow-unauthenticated `
  --port 8080 `
  --memory 512Mi `
  --cpu 1 `
  --set-env-vars FUNCTION_APP_BASE_URL="http://your-function-app-url" `
  --set-env-vars ASPNETCORE_ENVIRONMENT="Production"
```

#### 4. Configure CI/CD

Set up Cloud Build trigger in GCP Console:
- **Trigger Type**: Push to branch
- **Repository**: Connect your Git repository
- **Branch**: `^main$` or `^master$`
- **Build Configuration**: Cloud Build configuration file (cloudbuild.yaml)
- **Substitution Variables**:
  - `_FUNCTION_APP_URL`: Your Azure Function App URL

### Production Configuration

Update `appsettings.Production.json` with production values:

```json
{
  "FunctionApp": {
    "BaseUrl": "${FUNCTION_APP_BASE_URL}",
    "TimeoutSeconds": 120
  },
  "Cors": {
    "AllowedOrigins": [
      "https://your-production-frontend.com"
    ]
  }
}
```

### Post-Deployment Verification

```powershell
# Get Cloud Run service URL
$SERVICE_URL = gcloud run services describe flight-readiness-bff `
  --platform managed `
  --region us-central1 `
  --format "value(status.url)"

# Test health endpoint
Invoke-RestMethod -Uri "$SERVICE_URL/health"

# Test dashboard endpoint
Invoke-RestMethod -Uri "$SERVICE_URL/api/dashboard/maintenance"

# Test agent endpoint
$body = @{
    userQuery = "Show all maintenance blockers for today"
} | ConvertTo-Json

Invoke-RestMethod -Uri "$SERVICE_URL/api/agent/query" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"
```

## Sample Queries Supported

The Agentic API supports the following types of natural language queries:

### Maintenance Queries
- "Which aircraft have pending critical maintenance?"
- "Is the engine status OK for flight AI-102?"
- "Show all maintenance blockers for today"

### Crew Queries
- "Is the assigned crew for flight AI-102 compliant?"
- "Which flights have crew not assigned?"
- "Check pilot rest hours for AA-123"

### Flight Planning Queries
- "What is the fuel plan vs uplift for flight AI-102?"
- "Is the flight plan filed for AA-123?"
- "Are there any fuel ticket issues?"

### Ground Operations Queries
- "Is APU overrun for any flights?"
- "Which flights require ground power?"
- "Check baggage loading status for AI-102"

### Comprehensive Queries
- "Is flight AI-102 on tomorrow 10:00 AM departure ready?"
- "Show all readiness blockers for today"
- "Give me readiness summary for next 6 hours"
- "Which flights are not ready in next 2 hours?"

## Dashboard Features

### Flight-First View
- Dashboard organized by flight/aircraft
- Each card represents one flight or aircraft
- Quick identification of issues

### Clear Readiness Status
- **Green**: Ready for departure, all checks passed
- **Red**: Blockers present, not ready for departure
- **Yellow**: Warning, attention required

### Quick Views
- **Departures Next 2 Hours**: Immediate focus on upcoming departures
- **Not Ready Flights**: All flights with blockers
- **Crew Issues**: Flights with crew-related problems
- **Maintenance Issues**: Flights with maintenance blockers

### Actionable Detail
- Click on any card to see detailed breakdown
- View which area reported the issue
- See specific actions needed
- Estimated resolution time

### Explainability & Traceability
- Every flag traces back to source system
- Audit trail for all status changes
- Clear reasoning for readiness decisions

## Troubleshooting

### Common Issues

**Issue**: Connection refused to Function App
```
Solution: Verify FUNCTION_APP_BASE_URL environment variable is set correctly
```

**Issue**: CORS errors in browser
```
Solution: Add your frontend URL to FRONTEND_URL environment variable
```

**Issue**: Health check failing
```
Solution: Check that port 8080 is exposed and Function App is reachable
```

### Logs

View Cloud Run logs:
```powershell
gcloud run services logs read flight-readiness-bff `
  --platform managed `
  --region us-central1 `
  --limit 100
```

## License

Copyright © 2024 Flight Operations Team

## Support

For issues or questions, contact the Flight Operations Team.
