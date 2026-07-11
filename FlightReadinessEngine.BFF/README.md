# Flight Readiness Engine - BFF API

## Overview

This Backend for Frontend (BFF) API serves as an intelligent routing layer between a React frontend and the Flight Readiness Azure Function App. It provides natural language query processing, intent classification, and automatic payload formation.

## Features

✅ **Natural Language Processing**: Accepts queries like "Is flight AA-123 ready?" instead of requiring structured API calls  
✅ **Intent Classification**: Automatically determines which Function App endpoint to call  
✅ **Entity Extraction**: Extracts flight IDs and other entities from queries  
✅ **Payload Formation**: Builds appropriate request payloads for each Function endpoint  
✅ **React-Friendly Responses**: Returns structured JSON optimized for dashboard display  
✅ **Multi-Flight Support**: Handles queries for multiple flights simultaneously  
✅ **Comprehensive Error Handling**: Provides clear error messages and guidance

## Architecture

```
React Frontend
      ↓
   BFF API (this project)
      ↓
   Intent Classifier → Entity Extractor → Payload Builder
      ↓
Function App (8 endpoints)
```

## Prerequisites

- .NET 8.0 SDK
- Flight Readiness Function App running on `http://localhost:7041`

## Getting Started

### 1. Clone and Build

```powershell
cd c:\Users\PXX8DRY\source\repos\FlightReadinessEngine-bff\FlightReadinessEngine.BFF
dotnet restore
dotnet build
```

### 2. Configure Function App URL

Update `appsettings.json` or `appsettings.Development.json`:

```json
{
  "FunctionApp": {
    "BaseUrl": "http://localhost:7041",
    "TimeoutSeconds": 120
  }
}
```

### 3. Run the API

```powershell
dotnet run
```

The API will start on:
- HTTPS: `https://localhost:7042`
- HTTP: `http://localhost:5042`

Swagger UI is available at the root: `https://localhost:7042`

## API Endpoints

### Main Query Endpoint

**POST** `/api/readiness/query`

Accepts natural language queries and routes to appropriate Function App endpoints.

**Request Body:**
```json
{
  "userQuery": "Is flight AA-123 ready?"
}
```

**Response:**
```json
{
  "success": true,
  "intent": "comprehensive_readiness",
  "query": "Is flight AA-123 ready?",
  "extractedFlightIds": ["AA-123"],
  "targetEndpoint": "/api/flight/comprehensive-readiness",
  "data": {
    "flightId": "AA-123",
    "finalDispatchDecision": "APPROVED_FOR_DEPARTURE",
    "criticalRiskSynthesis": "All systems nominal...",
    "domainClearanceChecklist": {
      "crewClearance": "CLEARED",
      "fuelClearance": "CLEARED",
      "planningClearance": "CLEARED",
      "groundClearance": "CLEARED"
    },
    "masterActionItems": []
  },
  "timestamp": "2026-07-10T10:30:00Z"
}
```

### Health Check

**GET** `/api/readiness/health`

Returns service health status.

### Examples

**GET** `/api/readiness/examples`

Returns supported query examples and intent types.

## Supported Query Patterns

### Comprehensive Readiness
- "Is flight AA-123 ready?"
- "Check complete status for AI-101"
- "Full readiness for FL-456"
- "Dispatch decision for UA-789"

### Domain-Specific Queries

**Crew:**
- "Check crew status for AA-123"
- "Are pilots ready for AI-101?"
- "Crew readiness for FL-456"

**Fuel:**
- "Fuel status for AA-123"
- "Do we have enough fuel for AI-101?"

**Flight Planning:**
- "Weather route for AA-123"
- "Flight plan readiness for AI-101"
- "ATC clearance for FL-456"

**Ground Operations:**
- "Ground status for AA-123"
- "Baggage loading for AI-101"
- "Gate readiness for FL-456"

**Maintenance:**
- "Maintenance check for AA-123"
- "Engine status for AI-101"
- "Is FL-456 grounded?"

**Multi-Flight:**
- "Compare readiness for AA-123, AI-456, FL-789"

**Crew Sync Agent:**
- "Sync crew updates"
- "Check crew changes"

## Intent Classification

The BFF uses keyword-based classification with entity extraction:

1. **Extract Flight IDs**: Regex pattern matches formats like `AA-123`, `AI101`, `FL-456`
2. **Normalize Format**: Converts to standard `XX-NNN` format
3. **Identify Domain**: Matches keywords to determine domain (crew, fuel, etc.)
4. **Route to Endpoint**: Maps intent to appropriate Function App endpoint
5. **Build Payload**: Creates request object with extracted entities

## Function App Endpoint Mapping

| Intent | Function Endpoint | Request Model |
|--------|------------------|---------------|
| Comprehensive Readiness | `/api/flight/comprehensive-readiness` | `UnifiedTelemetryRequest` |
| Crew Readiness | `/api/crew/readiness` | `UnifiedTelemetryRequest` |
| Fuel Readiness | `/api/fuel/readiness` | `UnifiedTelemetryRequest` |
| Flight Planning | `/api/planning/readiness` | `UnifiedTelemetryRequest` |
| Ground Readiness | `/api/ground/readiness` | `UnifiedTelemetryRequest` |
| Maintenance | `/api/maintenance/readiness` | `MaintTelemetryRequest` |
| Crew Sync | `/api/crew/sync-agent` | None |
| General Readiness | `/api/ReadinessOrchestrator` | `FlightTelemetry` |

## React Integration Example

```typescript
// TypeScript/React example
async function checkFlightReadiness(query: string) {
  const response = await fetch('http://localhost:5042/api/readiness/query', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ userQuery: query })
  });

  const data = await response.json();

  if (data.success) {
    // Display data.data in your dashboard
    console.log('Intent:', data.intent);
    console.log('Flight IDs:', data.extractedFlightIds);
    console.log('Response:', data.data);
  } else {
    // Handle error
    console.error('Error:', data.error.message);
  }
}

// Usage
checkFlightReadiness("Is flight AA-123 ready?");
```

## Error Handling

The API returns structured error responses:

```json
{
  "success": false,
  "intent": "unknown",
  "query": "invalid query",
  "error": {
    "code": "UNKNOWN_INTENT",
    "message": "Could not understand the query",
    "detail": "Try queries like: 'Is flight AA-123 ready?'..."
  }
}
```

**Error Codes:**
- `UNKNOWN_INTENT`: Could not classify the query
- `INVALID_REQUEST`: Missing or empty userQuery
- `FUNCTION_APP_ERROR`: Function App returned an error
- `INTERNAL_ERROR`: Unexpected server error

## Project Structure

```
FlightReadinessEngine.BFF/
├── Controllers/
│   └── ReadinessController.cs       # API endpoints
├── Services/
│   ├── IntentClassifierService.cs   # NLU & entity extraction
│   ├── FunctionAppClient.cs         # HTTP client for Functions
│   └── ReadinessOrchestratorService.cs  # Orchestration logic
├── Models/
│   ├── QueryRequest.cs              # User input model
│   ├── BffResponseModels.cs         # BFF response models
│   └── FunctionAppModels.cs         # Function App DTOs
├── Program.cs                       # DI & app configuration
├── appsettings.json                 # Configuration
└── README.md                        # This file
```

## Configuration

### appsettings.json

```json
{
  "FunctionApp": {
    "BaseUrl": "http://localhost:7041",  // Function App URL
    "TimeoutSeconds": 120                // HTTP timeout
  }
}
```

### CORS

The API is configured to accept requests from:
- `http://localhost:3000` (Create React App)
- `http://localhost:5173` (Vite)

Update `Program.cs` to add more origins if needed.

## Testing

Use the included `FlightReadinessEngine.BFF.http` file with VS Code REST Client extension:

```http
### Health Check
GET https://localhost:7042/api/readiness/health

### Query Examples
POST https://localhost:7042/api/readiness/query
Content-Type: application/json

{
  "userQuery": "Is flight AA-123 ready?"
}
```

## Logging

The API logs:
- All incoming queries
- Intent classification results
- Function App calls and responses
- Errors and exceptions

Configure log levels in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "FlightReadinessEngine.BFF": "Debug"
    }
  }
}
```

## Deployment Considerations

1. **Function App URL**: Update `BaseUrl` for production Function App
2. **CORS**: Configure allowed origins for production React app
3. **Authentication**: Add authentication middleware if needed
4. **Rate Limiting**: Consider adding rate limiting for production
5. **Caching**: Add response caching for frequently accessed flights

## Future Enhancements

- [ ] Add AI-powered intent classification (OpenAI/Azure OpenAI)
- [ ] Implement response caching
- [ ] Add request rate limiting
- [ ] Support date/time extraction for historical queries
- [ ] Add multi-language support
- [ ] Implement WebSocket for real-time updates

## Support

For issues or questions, please refer to the Function App documentation or contact the development team.

---

**Version:** 1.0.0  
**Target Framework:** .NET 8.0  
**Last Updated:** 2026-07-10
