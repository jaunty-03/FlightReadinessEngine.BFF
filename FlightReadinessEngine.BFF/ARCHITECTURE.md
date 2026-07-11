# Flight Readiness Engine - System Architecture

## Complete Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────┐
│                         React Frontend                               │
│  ┌─────────────────────────────────────────────────────────────┐   │
│  │  Flight Readiness Dashboard Component                       │   │
│  │  - Natural language query input                              │   │
│  │  - Real-time status display                                  │   │
│  │  - Color-coded indicators                                    │   │
│  │  - Multi-flight comparison                                   │   │
│  └─────────────────────────────────────────────────────────────┘   │
└─────────────────────────────┬───────────────────────────────────────┘
                              │
                              │ HTTP POST /api/readiness/query
                              │ { "userQuery": "Is flight AA-123 ready?" }
                              ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    BFF API (This Project)                            │
│                  https://localhost:7042                              │
│                                                                       │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │          ReadinessController                                │    │
│  │  - POST /api/readiness/query                                │    │
│  │  - GET /api/readiness/health                                │    │
│  │  - GET /api/readiness/examples                              │    │
│  └────────────────────┬───────────────────────────────────────┘    │
│                       │                                              │
│                       ▼                                              │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │      ReadinessOrchestratorService                           │    │
│  │  - Coordinates workflow                                     │    │
│  │  - Handles errors                                           │    │
│  │  - Formats responses                                        │    │
│  └────────┬───────────────────────────┬─────────────────────┘    │
│           │                           │                            │
│           ▼                           ▼                            │
│  ┌──────────────────────┐  ┌──────────────────────────┐          │
│  │ IntentClassifier     │  │  FunctionAppClient       │          │
│  │ Service              │  │  - HTTP calls            │          │
│  │ - Extract flight IDs │  │  - Error handling        │          │
│  │ - Detect keywords    │  │  - JSON serialization    │          │
│  │ - Map to endpoint    │  │  - Timeout management    │          │
│  │ - Normalize format   │  └──────────┬───────────────┘          │
│  └──────────────────────┘             │                            │
│                                        │                            │
└────────────────────────────────────────┼────────────────────────────┘
                                         │
                                         │ HTTP POST
                                         ▼
┌─────────────────────────────────────────────────────────────────────┐
│              Flight Readiness Function App                           │
│                http://localhost:7041                                 │
│                                                                       │
│  ┌────────────────────────────────────────────────────────────┐    │
│  │  MasterFlightSupervisor                                     │    │
│  │  POST /api/flight/comprehensive-readiness                   │    │
│  │  Returns: Dispatch decision + cross-domain analysis         │    │
│  └────────────────────────────────────────────────────────────┘    │
│                                                                       │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐             │
│  │ CrewOrch     │  │ FuelOrch     │  │ PlanningOrch │             │
│  │ /crew/       │  │ /fuel/       │  │ /planning/   │             │
│  │ readiness    │  │ readiness    │  │ readiness    │             │
│  └──────────────┘  └──────────────┘  └──────────────┘             │
│                                                                       │
│  ┌──────────────┐  ┌──────────────────────────────┐                │
│  │ GroundOrch   │  │ MaintenanceOrchestrator      │                │
│  │ /ground/     │  │ /maintenance/readiness       │                │
│  │ readiness    │  │                              │                │
│  └──────────────┘  └──────────────────────────────┘                │
│                                                                       │
│  ┌──────────────────────────────────────┐                           │
│  │ CrewChangeDetectorAndEvaluator       │                           │
│  │ POST /crew/sync-agent                │                           │
│  │ (Autonomous agent)                   │                           │
│  └──────────────────────────────────────┘                           │
│                                                                       │
│  ┌──────────────────────────────────────┐                           │
│  │ ReadinessOrchestrator                │                           │
│  │ POST /api/ReadinessOrchestrator      │                           │
│  └──────────────────────────────────────┘                           │
└───────────────────────────┬───────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────────────┐
│                    Google Cloud Platform                             │
│                                                                       │
│  ┌────────────────────┐         ┌─────────────────────┐            │
│  │  BigQuery          │         │  Vertex AI          │            │
│  │  - crew_ops        │         │  - Gemini 2.5 Flash │            │
│  │  - fuel_ops        │         │  - Structured JSON  │            │
│  │  - planning_ops    │         │  - Tool calling     │            │
│  │  - ground_ops      │         └─────────────────────┘            │
│  │  - maintenance_ops │                                             │
│  │  - knowledge_hub   │                                             │
│  └────────────────────┘                                             │
└─────────────────────────────────────────────────────────────────────┘
```

## Request Flow Example

### User Query: "Is flight AA-123 ready?"

```
Step 1: React Component
  ↓
  POST /api/readiness/query
  Body: { "userQuery": "Is flight AA-123 ready?" }
  
Step 2: BFF - ReadinessController
  ↓
  Validates request
  
Step 3: BFF - IntentClassifierService
  ↓
  - Extracts: ["AA-123"]
  - Detects: "ready" → readiness query
  - No specific domain keywords
  - Maps to: comprehensive_readiness
  - Target: /api/flight/comprehensive-readiness
  
Step 4: BFF - ReadinessOrchestratorService
  ↓
  Builds payload: { "flightId": "AA-123" }
  
Step 5: BFF - FunctionAppClient
  ↓
  POST http://localhost:7041/api/flight/comprehensive-readiness
  Body: { "flightId": "AA-123" }
  
Step 6: Function App - MasterFlightSupervisor
  ↓
  Parallel execution of 4 domain agents:
  - CrewOrchestrator → BigQuery crew_ops → Gemini AI
  - FuelOrchestrator → BigQuery fuel_ops → Gemini AI
  - FlightPlanningOrchestrator → BigQuery planning_ops → Gemini AI
  - GroundOrchestrator → BigQuery ground_ops → Gemini AI
  ↓
  Aggregates results → Manager AI synthesis
  
Step 7: Function App Response
  ↓
  {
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
  }
  
Step 8: BFF - ReadinessOrchestratorService
  ↓
  Wraps in unified response format
  
Step 9: BFF Response to React
  ↓
  {
    "success": true,
    "intent": "comprehensive_readiness",
    "query": "Is flight AA-123 ready?",
    "extractedFlightIds": ["AA-123"],
    "targetEndpoint": "/api/flight/comprehensive-readiness",
    "data": { /* Function response */ },
    "timestamp": "2026-07-10T10:30:00Z"
  }
  
Step 10: React Dashboard
  ↓
  Displays:
  - Dispatch decision badge (green/red)
  - Risk synthesis text
  - Clearance checklist (4 domains)
  - Action items (if any)
```

## Intent Classification Flow

```
User Query
    ↓
┌───────────────────────────┐
│ Extract Flight IDs        │
│ Regex: [A-Z]{2,3}-?\d{2,4}│
│ AA-123, AI101, FL 456     │
└───────────┬───────────────┘
            │
            ▼
┌───────────────────────────┐
│ Normalize Format          │
│ AA123 → AA-123            │
│ AI 101 → AI-101           │
└───────────┬───────────────┘
            │
            ▼
┌───────────────────────────┐
│ Keyword Detection         │
│ - crew, pilot, captain    │
│ - fuel, refuel            │
│ - maintenance, engine     │
│ - ground, baggage, gate   │
│ - route, weather, atc     │
│ - comprehensive, dispatch │
└───────────┬───────────────┘
            │
            ▼
┌───────────────────────────┐
│ Map to Intent & Endpoint  │
│                           │
│ crew → crew_readiness     │
│        /api/crew/readiness│
│                           │
│ fuel → fuel_readiness     │
│        /api/fuel/readiness│
│                           │
│ etc.                      │
└───────────┬───────────────┘
            │
            ▼
┌───────────────────────────┐
│ Build Appropriate Payload │
│                           │
│ UnifiedTelemetryRequest   │
│ MaintTelemetryRequest     │
│ FlightTelemetry           │
│ or null                   │
└───────────┬───────────────┘
            │
            ▼
    Function App Call
```

## Data Models Flow

```
┌──────────────────────────┐
│   React Component        │
│   { userQuery: string }  │
└──────────┬───────────────┘
           │
           ▼
┌──────────────────────────┐
│   BFF Unified Response   │
│   {                      │
│     success: bool        │
│     intent: string       │
│     extractedFlightIds   │
│     data: object         │
│     error?: ErrorDetails │
│   }                      │
└──────────┬───────────────┘
           │
           ▼
┌──────────────────────────────────────────┐
│   Function-Specific Models               │
│                                          │
│   MasterFlightSupervisorResponse         │
│   - finalDispatchDecision                │
│   - criticalRiskSynthesis                │
│   - domainClearanceChecklist             │
│   - masterActionItems                    │
│                                          │
│   DomainReadinessResponse                │
│   - clearanceStatus                      │
│   - domainRiskSummary                    │
│   - mitigationSteps                      │
│                                          │
│   MaintenanceReadinessResponse           │
│   - clearanceStatus                      │
│   - riskAssessmentSummary                │
│   - mitigationSteps                      │
└──────────────────────────────────────────┘
```

## Technology Stack

```
┌─────────────────────────────────────────┐
│           Frontend Layer                 │
│  - React (TypeScript)                    │
│  - Fetch API                             │
│  - CSS-in-JS or styled-components        │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│           BFF Layer (This Project)       │
│  - .NET 8.0                              │
│  - ASP.NET Core Web API                  │
│  - System.Text.Json                      │
│  - HttpClient                            │
│  - Swagger/OpenAPI                       │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│        Function App Layer                │
│  - .NET 8.0 (Isolated Worker)            │
│  - Azure Functions v4                    │
│  - Google.Cloud.BigQuery.V2              │
│  - Google.Cloud.AIPlatform.V1            │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│         Data & AI Layer                  │
│  - Google BigQuery                       │
│  - Vertex AI (Gemini 2.5 Flash)          │
└─────────────────────────────────────────┘
```

## Deployment Architecture

```
                    ┌──────────────────┐
                    │   Azure CDN      │
                    │   (React App)    │
                    └────────┬─────────┘
                             │
                             ▼
                    ┌──────────────────┐
                    │  Azure App       │
                    │  Service         │
                    │  (BFF API)       │
                    └────────┬─────────┘
                             │
                             ▼
                    ┌──────────────────┐
                    │  Azure Functions │
                    │  (8 endpoints)   │
                    └────────┬─────────┘
                             │
                             ▼
                    ┌──────────────────┐
                    │  Google Cloud    │
                    │  - BigQuery      │
                    │  - Vertex AI     │
                    └──────────────────┘
```

## Security Flow

```
User Request
    ↓
┌─────────────────┐
│ React App       │
│ (CORS origin)   │
└────────┬────────┘
         │
         ▼
┌─────────────────────┐
│ BFF API             │
│ - CORS validation   │
│ - (Future: Auth)    │
│ - Rate limiting     │
└────────┬────────────┘
         │
         ▼
┌─────────────────────┐
│ Function App        │
│ - Anonymous auth    │
│ - (API Gateway)     │
└────────┬────────────┘
         │
         ▼
┌─────────────────────┐
│ GCP                 │
│ - Service Account   │
│ - IAM roles         │
└─────────────────────┘
```

---

## Component Responsibilities

### React Frontend
- User interface
- Query input
- Response visualization
- Error display

### BFF API (This Project)
- Natural language processing
- Intent classification
- Entity extraction
- Payload formation
- Response transformation
- CORS management
- Error handling

### Function App
- Business logic
- Domain orchestration
- AI integration
- Data retrieval
- Risk analysis

### Google Cloud
- Data storage (BigQuery)
- AI inference (Vertex AI)
- Authentication (Service Account)

---

This architecture provides:
✅ Separation of concerns
✅ Scalability
✅ Maintainability
✅ Type safety
✅ Comprehensive error handling
✅ Production-ready deployment
