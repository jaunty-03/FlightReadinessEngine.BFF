# Flight Readiness Engine - Supported Query Examples

## Overview
The Flight Readiness Engine BFF supports natural language queries across two main categories:
1. **Readiness Checks** - Domain-specific status verification
2. **Operational Intelligence** - Advanced analytics and predictions

---

## 1. Readiness Check Queries

### 1.1 Comprehensive Readiness
Get complete status across all domains for a specific flight.

**Examples:**
- "Is flight AA-123 ready?"
- "Show comprehensive readiness for UPS902"
- "Complete status for AI-101"
- "Give me full readiness check for FL456"

**Endpoint:** `/api/flight/comprehensive-readiness`

---

### 1.2 Crew Readiness
Check crew compliance, rest hours, and assignments.

**Examples:**
- "Check crew status for AA-123"
- "Are pilots compliant for UPS902?"
- "Show me crew roster for AI-101"
- "Is the crew ready for FL456?"

**Endpoint:** `/api/crew/readiness`

---

### 1.3 Fuel Readiness
Verify fuel status and uplift requirements.

**Examples:**
- "Check fuel for AA-123"
- "Is there enough fuel for UPS902?"
- "Show fuel status for AI-101"
- "Fuel readiness for FL456"

**Endpoint:** `/api/fuel/readiness`

---

### 1.4 Maintenance Readiness
Check for pending maintenance issues and aircraft availability.

**Examples:**
- "Check maintenance for AA-123"
- "Are there any maintenance issues for UPS902?"
- "Which aircraft have pending maintenance?"
- "Show me all grounded aircraft"
- "Critical maintenance blockers"

**Endpoint:** `/api/maintenance/readiness`

---

### 1.5 Flight Planning Readiness
Verify route, weather, and ATC clearances.

**Examples:**
- "Check flight plan for AA-123"
- "Is the route approved for UPS902?"
- "Show weather status for AI-101"
- "ATC clearance for FL456"

**Endpoint:** `/api/planning/readiness`

---

### 1.6 Ground Operations Readiness
Check gate, baggage, and boarding status.

**Examples:**
- "Check ground operations for AA-123"
- "Is boarding complete for UPS902?"
- "Show gate status for AI-101"
- "Baggage loading for FL456"

**Endpoint:** `/api/ground/readiness`

---

## 2. Operational Intelligence Queries

### 2.1 Root Cause Analysis
Understand what happened and why.

**Examples:**
- "What happened with AA-123?"
- "Why did the fuel ticket fail for UPS902?"
- "What caused the delay for AI-101?"
- "Root cause for FL456 issue"

**Response Example:**
```json
{
  "flightId": "AA-123",
  "issue": "Fuel ticket not issued",
  "rootCause": "System integration timeout with fuel provider API",
  "sourceSystem": "FuelManagementSystem",
  "lastUpdateTime": "2024-01-15T14:30:00Z",
  "contributingFactors": [
    "Network latency spike at 14:25",
    "Fuel provider API response time > 30s",
    "Retry mechanism failed after 3 attempts"
  ]
}
```

**Endpoint:** `/api/intelligence/root-cause`

---

### 2.2 Explainability
Understand why a flight has a specific status.

**Examples:**
- "Why is flight AA-123 red?"
- "Explain the status of UPS902"
- "Why is AI-101 showing yellow?"
- "What rule failed for FL456?"

**Response Example:**
```json
{
  "flightId": "AA-123",
  "status": "Red",
  "failedRule": "FuelUpliftValidation",
  "sourceSystem": "FuelAgent",
  "lastUpdateTime": "2024-01-15T14:30:00Z",
  "explanation": "Fuel uplift requirement not met. Required: 5000 gallons, Actual: 3500 gallons",
  "details": {
    "requiredFuel": "5000 gallons",
    "actualFuel": "3500 gallons",
    "shortfall": "1500 gallons"
  }
}
```

**Endpoint:** `/api/intelligence/explain`

---

### 2.3 Next Best Action
Get recommended actions for operations teams.

**Examples:**
- "What should I do about AA-123?"
- "Next action for UPS902"
- "What should operations do for AI-101?"
- "Recommend action for FL456"

**Response Example:**
```json
{
  "flightId": "AA-123",
  "recommendedAction": "Contact Fuel Operations immediately to expedite fuel uplift",
  "priority": "High",
  "contactDepartment": "Fuel Operations",
  "actionSteps": [
    "Call Fuel Ops at ext. 5555",
    "Reference ticket #FU-2024-001",
    "Request priority fueling for gate B12",
    "Verify completion within 20 minutes"
  ],
  "estimatedResolutionTimeMinutes": 20
}
```

**Endpoint:** `/api/intelligence/next-action`

---

### 2.4 Readiness Score
Get a percentage-based readiness score with domain breakdown.

**Examples:**
- "How ready is flight AA-123?"
- "Readiness score for UPS902"
- "Overall readiness for AI-101"
- "Show me the score for FL456"

**Response Example:**
```json
{
  "flightId": "AA-123",
  "overallReadinessPercentage": 84,
  "domainScores": {
    "crew": {
      "domain": "Crew",
      "isReady": true,
      "scorePercentage": 100,
      "status": "?"
    },
    "fuel": {
      "domain": "Fuel",
      "isReady": false,
      "scorePercentage": 70,
      "status": "?"
    },
    "maintenance": {
      "domain": "Maintenance",
      "isReady": true,
      "scorePercentage": 95,
      "status": "?"
    },
    "planning": {
      "domain": "Planning",
      "isReady": true,
      "scorePercentage": 100,
      "status": "?"
    },
    "ground": {
      "domain": "Ground",
      "isReady": true,
      "scorePercentage": 88,
      "status": "?"
    }
  },
  "overallStatus": "Caution"
}
```

**Endpoint:** `/api/intelligence/readiness-score`

---

### 2.5 Delay Prediction
Predict potential delays with confidence levels.

**Examples:**
- "Will flight AA-123 be delayed?"
- "Predict delay for UPS902"
- "Expected delay for AI-101"
- "Late departure prediction for FL456"

**Response Example:**
```json
{
  "flightId": "AA-123",
  "expectedDelayMinutes": 18,
  "confidencePercentage": 92,
  "delayReason": "Fuel uplift shortfall",
  "contributingFactors": [
    "Fuel truck delayed by 12 minutes",
    "Additional 1500 gallons needed",
    "Fueling rate: 100 gallons/minute"
  ],
  "estimatedDepartureTime": "2024-01-15T15:48:00Z"
}
```

**Endpoint:** `/api/intelligence/delay-prediction`

---

### 2.6 Cascading Impact Analysis
Understand downstream effects of a delay or issue.

**Examples:**
- "What else will be affected by AA-123?"
- "Cascading impact of UPS902 delay"
- "Ripple effect for AI-101"
- "Downstream impact of FL456"

**Response Example:**
```json
{
  "flightId": "AA-123",
  "impactChain": [
    {
      "description": "AA-123 delayed by 18 minutes",
      "impactType": "Primary",
      "level": 1,
      "affectedResources": ["Aircraft N12345", "Gate B12"]
    },
    {
      "description": "Aircraft arrives late at destination",
      "impactType": "Aircraft",
      "level": 2,
      "affectedResources": ["Aircraft N12345"]
    },
    {
      "description": "Next flight AA-456 impacted",
      "impactType": "Flight",
      "level": 3,
      "affectedResources": ["AA-456"]
    },
    {
      "description": "Crew rotation affected",
      "impactType": "Crew",
      "level": 4,
      "affectedResources": ["Crew ID 789", "Crew ID 790"]
    },
    {
      "description": "Gate conflict at destination",
      "impactType": "Ground",
      "level": 5,
      "affectedResources": ["Gate C5"]
    }
  ],
  "totalFlightsImpacted": 3,
  "totalCrewMembersImpacted": 12,
  "totalGatesImpacted": 2
}
```

**Endpoint:** `/api/intelligence/cascading-impact`

---

### 2.7 Confidence Score
Get confidence levels for recommendations and predictions.

**Examples:**
- "How confident is the recommendation for AA-123?"
- "Confidence score for UPS902 prediction"
- "Confidence level for AI-101"
- "How reliable is the FL456 assessment?"

**Response Example:**
```json
{
  "flightId": "AA-123",
  "recommendationConfidencePercentage": 96,
  "confidenceLevel": "High",
  "dataQualityScores": {
    "crewData": 100,
    "fuelData": 95,
    "maintenanceData": 98,
    "planningData": 92,
    "groundData": 94
  },
  "confidenceFactors": [
    "All source systems reporting within last 5 minutes",
    "No missing data points",
    "Historical prediction accuracy: 94%",
    "Data validation passed all checks"
  ]
}
```

**Endpoint:** `/api/intelligence/confidence`

---

## Query Patterns Without Flight IDs

When no flight ID is detected, the system defaults to showing maintenance readiness for all aircraft:

**Examples:**
- "Show me all aircraft"
- "Which flights have issues?"
- "Show me readiness blockers"
- "Any pending maintenance?"

These queries will call `/api/maintenance/readiness` with an empty FlightId parameter.

---

## Response Format

All queries return a unified BFF response:

```json
{
  "success": true,
  "intent": "readiness_score",
  "query": "How ready is flight AA-123?",
  "extractedFlightIds": ["AA-123"],
  "targetEndpoint": "/api/intelligence/readiness-score",
  "data": { /* Intent-specific response */ },
  "error": null,
  "timestamp": "2024-01-15T14:30:00Z"
}
```

---

## Error Handling

### Unknown Intent
```json
{
  "success": false,
  "intent": "unknown",
  "query": "Something unclear",
  "extractedFlightIds": [],
  "error": {
    "code": "UNKNOWN_INTENT",
    "message": "Could not understand the query. Please specify domain (crew, fuel, maintenance, etc.) or flight ID",
    "detail": "Try queries like: 'Is flight AA-123 ready?', 'Check crew status for AI-101', 'Which aircraft have pending maintenance?'"
  }
}
```

### Unsupported Feature (What-If Scenarios)
```json
{
  "success": false,
  "intent": "what_if_scenario",
  "query": "What if we swap aircraft for AA-123?",
  "extractedFlightIds": ["AA-123"],
  "error": {
    "code": "UNSUPPORTED_FEATURE",
    "message": "What-if scenario analysis is not currently supported",
    "detail": "To compare aircraft, query each flight separately: 1) Check current flight readiness, 2) Check substitute aircraft readiness, 3) Compare the results manually."
  }
}
```

---

## Flight ID Formats

The system recognizes various flight ID formats:
- `AA-123` (hyphenated)
- `AA 123` (space-separated)
- `AA123` (no separator)
- `AI-101`, `UPS902`, `FL456`, etc.

All formats are normalized to the hyphenated format (e.g., `AA-123`).
