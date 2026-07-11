# Flight Readiness Engine - Quick Reference Card

## ?? Quick Start

**BFF Endpoint:** `POST /api/readiness/query`

**Request:**
```json
{
  "query": "Why is flight AA-123 red?"
}
```

**Response:**
```json
{
  "success": true,
  "intent": "explainability",
  "query": "Why is flight AA-123 red?",
  "extractedFlightIds": ["AA-123"],
  "targetEndpoint": "/api/intelligence/explain",
  "data": { /* Intent-specific response */ },
  "timestamp": "2024-01-15T14:30:00Z"
}
```

---

## ?? Supported Query Categories

### 1?? Readiness Checks
- **Comprehensive** - "Is flight AA-123 ready?"
- **Crew** - "Check crew for AA-123"
- **Fuel** - "Check fuel for AA-123"
- **Maintenance** - "Check maintenance for AA-123"
- **Planning** - "Check flight plan for AA-123"
- **Ground** - "Check ground ops for AA-123"

### 2?? Operational Intelligence
- **Root Cause** - "What happened with AA-123?"
- **Explainability** - "Why is AA-123 red?"
- **Next Best Action** - "What should I do about AA-123?"
- **Readiness Score** - "How ready is AA-123?"
- **Delay Prediction** - "Will AA-123 be delayed?"
- **Cascading Impact** - "What else affected by AA-123?"
- **Confidence** - "How confident is the recommendation?"

---

## ?? Intent Type ? Endpoint Mapping

| Intent Type | Endpoint | Example Query |
|------------|----------|---------------|
| `root_cause_analysis` | `/api/intelligence/root-cause` | "What happened?" |
| `explainability` | `/api/intelligence/explain` | "Why is this red?" |
| `next_best_action` | `/api/intelligence/next-action` | "What should I do?" |
| `readiness_score` | `/api/intelligence/readiness-score` | "How ready?" |
| `delay_prediction` | `/api/intelligence/delay-prediction` | "Will be delayed?" |
| `cascading_impact` | `/api/intelligence/cascading-impact` | "What else affected?" |
| `confidence_score` | `/api/intelligence/confidence` | "How confident?" |
| `comprehensive_readiness` | `/api/flight/comprehensive-readiness` | "Is flight ready?" |
| `crew_readiness` | `/api/crew/readiness` | "Check crew" |
| `fuel_readiness` | `/api/fuel/readiness` | "Check fuel" |
| `maintenance_readiness` | `/api/maintenance/readiness` | "Check maintenance" |
| `flight_planning_readiness` | `/api/planning/readiness` | "Check flight plan" |
| `ground_readiness` | `/api/ground/readiness` | "Check ground ops" |

---

## ?? Flight ID Extraction

The system automatically extracts flight IDs from queries:

| Format | Example | Normalized |
|--------|---------|------------|
| Hyphenated | `AA-123` | `AA-123` |
| Space-separated | `AA 123` | `AA-123` |
| No separator | `AA123` | `AA-123` |
| Multiple | `AA-123 and AI-101` | `["AA-123", "AI-101"]` |

---

## ?? Testing Quick Commands

### Using Swagger UI
1. Navigate to `https://localhost:7042/`
2. Find `/api/readiness/query` endpoint
3. Click "Try it out"
4. Paste query from TEST_QUERIES.md
5. Execute and verify response

### Using cURL
```bash
curl -X POST https://localhost:7042/api/readiness/query \
  -H "Content-Type: application/json" \
  -d '{"query":"Why is flight AA-123 red?"}'
```

### Using PowerShell
```powershell
$body = @{ query = "Why is flight AA-123 red?" } | ConvertTo-Json
Invoke-RestMethod -Uri "https://localhost:7042/api/readiness/query" `
  -Method Post -Body $body -ContentType "application/json"
```

---

## ?? Response Models

### Root Cause Analysis
```json
{
  "flightId": "AA-123",
  "issue": "Fuel ticket not issued",
  "rootCause": "System integration timeout",
  "sourceSystem": "FuelManagementSystem",
  "lastUpdateTime": "2024-01-15T14:30:00Z",
  "contributingFactors": ["Network latency", "API timeout"]
}
```

### Explainability
```json
{
  "flightId": "AA-123",
  "status": "Red",
  "failedRule": "FuelUpliftValidation",
  "sourceSystem": "FuelAgent",
  "lastUpdateTime": "2024-01-15T14:30:00Z",
  "explanation": "Fuel uplift requirement not met",
  "details": { "requiredFuel": "5000 gallons" }
}
```

### Next Best Action
```json
{
  "flightId": "AA-123",
  "recommendedAction": "Contact Fuel Operations immediately",
  "priority": "High",
  "contactDepartment": "Fuel Operations",
  "actionSteps": ["Call ext. 5555", "Reference ticket #FU-001"],
  "estimatedResolutionTimeMinutes": 20
}
```

### Readiness Score
```json
{
  "flightId": "AA-123",
  "overallReadinessPercentage": 84,
  "domainScores": {
    "crew": { "isReady": true, "status": "?" },
    "fuel": { "isReady": false, "status": "?" }
  },
  "overallStatus": "Caution"
}
```

### Delay Prediction
```json
{
  "flightId": "AA-123",
  "expectedDelayMinutes": 18,
  "confidencePercentage": 92,
  "delayReason": "Fuel uplift shortfall",
  "estimatedDepartureTime": "2024-01-15T15:48:00Z"
}
```

### Cascading Impact
```json
{
  "flightId": "AA-123",
  "impactChain": [
    { "description": "AA-123 delayed", "level": 1 },
    { "description": "Next flight impacted", "level": 2 }
  ],
  "totalFlightsImpacted": 3,
  "totalCrewMembersImpacted": 12
}
```

### Confidence Score
```json
{
  "flightId": "AA-123",
  "recommendationConfidencePercentage": 96,
  "confidenceLevel": "High",
  "dataQualityScores": { "crewData": 100, "fuelData": 95 },
  "confidenceFactors": ["All systems current", "No missing data"]
}
```

---

## ?? Error Responses

### Unknown Intent
```json
{
  "success": false,
  "intent": "unknown",
  "error": {
    "code": "UNKNOWN_INTENT",
    "message": "Could not understand the query",
    "detail": "Try: 'Is flight AA-123 ready?'"
  }
}
```

### Unsupported Feature
```json
{
  "success": false,
  "intent": "what_if_scenario",
  "error": {
    "code": "UNSUPPORTED_FEATURE",
    "message": "What-if scenario analysis not supported"
  }
}
```

### Function App Error
```json
{
  "success": false,
  "error": {
    "code": "FUNCTION_APP_ERROR",
    "message": "Failed to call the Function App",
    "detail": "Connection timeout"
  }
}
```

---

## ??? Configuration

### appsettings.json
```json
{
  "FunctionApp": {
    "BaseUrl": "http://localhost:7041",
    "TimeoutSeconds": 120
  }
}
```

### CORS (for React frontend)
```csharp
AllowedOrigins: ["http://localhost:3000", "http://localhost:5173"]
```

---

## ?? Documentation Files

| File | Purpose |
|------|---------|
| `QUERY_EXAMPLES.md` | Comprehensive query documentation with response schemas |
| `TEST_QUERIES.md` | 36 test cases for validation |
| `OPERATIONAL_INTELLIGENCE_SUMMARY.md` | Implementation details and technical summary |
| This file | Quick reference card |

---

## ?? Key Features

? **Natural Language Processing** - Understands conversational queries
? **Intent Classification** - Automatically routes to correct endpoint
? **Flight ID Extraction** - Supports multiple formats and multiple flights
? **Operational Intelligence** - 7 advanced analytics capabilities
? **Backward Compatible** - All existing readiness checks still work
? **Error Handling** - User-friendly error messages
? **Extensible** - Easy to add new intent types

---

## ?? Common Patterns

### Pattern 1: Single Flight Status
```
Query: "Is flight AA-123 ready?"
Intent: comprehensive_readiness
FlightIds: ["AA-123"]
```

### Pattern 2: Domain-Specific Check
```
Query: "Check crew for AA-123"
Intent: crew_readiness
FlightIds: ["AA-123"]
```

### Pattern 3: Analytical Query
```
Query: "Why is AA-123 red?"
Intent: explainability
FlightIds: ["AA-123"]
```

### Pattern 4: No Flight ID (All Aircraft)
```
Query: "Show pending maintenance"
Intent: maintenance_readiness
FlightIds: [] (empty)
```

### Pattern 5: Multiple Flights
```
Query: "Check AA-123 and UPS902"
Intent: comprehensive_readiness
FlightIds: ["AA-123", "UPS902"]
```

---

## ?? Priority Order

When multiple keywords match, priority is:
1. Operational Intelligence (highest)
2. Domain-Specific Readiness
3. Comprehensive Readiness (default)

Example: "Why is crew not ready?" ? explainability (not crew_readiness)

---

## ?? Support

- **Documentation:** See `QUERY_EXAMPLES.md`
- **Testing:** See `TEST_QUERIES.md`
- **Technical Details:** See `OPERATIONAL_INTELLIGENCE_SUMMARY.md`
- **Swagger UI:** `https://localhost:7042/`

---

**Version:** 1.0.0  
**Last Updated:** January 2024  
**Build Status:** ? Successful
