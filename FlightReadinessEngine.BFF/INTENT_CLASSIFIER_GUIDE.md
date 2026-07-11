# Enhanced Intent Classifier - Query Pattern Guide

## Overview

The intent classifier has been enhanced to handle all query patterns from your requirements, including:

✅ **Queries with flight IDs and date/time context**  
✅ **Broad queries without specific flight IDs** ("Which aircraft...", "Show all...")  
✅ **Domain-specific queries** (crew compliance, fuel plan, maintenance blockers)  
✅ **What-if scenarios** (detected but returns helpful error)  
✅ **Summary queries with time ranges**

---

## Supported Query Patterns

### 1. Flight-Specific Queries with Date/Time Context

**Sample Query:**
```
"Is flight AI-102 on tomorrow 10:00 AM departure ready?"
```

**Classification:**
- **Intent:** `comprehensive_readiness`
- **Flight IDs:** `["AI-102"]`
- **Endpoint:** `/api/flight/comprehensive-readiness`
- **Date/Time Context:** `tomorrow 10:00 AM` (logged for context)
- **Payload:**
  ```json
  { "flightId": "AI-102" }
  ```

**How It Works:**
1. Regex extracts flight ID: `AI-102`
2. Detects date/time pattern: `tomorrow 10:00 AM`
3. Keywords: "ready", "departure" → comprehensive readiness
4. Calls MasterFlightSupervisor with flight ID

**Note:** Date/time is extracted and logged but not sent to Function App (API limitation). The Vertex AI agents handle time-based logic internally.

---

### 2. Broad Maintenance Queries (No Flight ID)

**Sample Query:**
```
"Which aircraft have pending critical maintenance?"
```

**Classification:**
- **Intent:** `maintenance_readiness`
- **Flight IDs:** `[]` (empty)
- **Endpoint:** `/api/maintenance/readiness`
- **Payload:**
  ```json
  { "flightId": "" }
  ```

**How It Works:**
1. No flight IDs found
2. Keywords: "pending", "critical", "maintenance" → maintenance domain
3. Broad query indicators: "which", "pending" detected
4. Sends **empty flightId** to trigger "all flights" query
5. Function App returns **all aircraft** with maintenance data
6. Vertex AI filters for critical issues

**Result:** Returns all flights with pending critical maintenance issues.

---

### 3. Crew Compliance Query

**Sample Query:**
```
"Is the assigned crew for flight AI-102 compliant?"
```

**Classification:**
- **Intent:** `crew_readiness`
- **Flight IDs:** `["AI-102"]`
- **Endpoint:** `/api/crew/readiness`
- **Payload:**
  ```json
  { "flightId": "AI-102" }
  ```

**How It Works:**
1. Flight ID extracted: `AI-102`
2. Keywords: "crew", "compliant" → crew domain
3. Calls CrewOrchestrator with flight ID
4. Returns crew roster, rest hours, compliance status

---

### 4. Fuel Plan vs Uplift Query

**Sample Query:**
```
"What is the fuel plan vs uplift for flight AI-102?"
```

**Classification:**
- **Intent:** `fuel_readiness`
- **Flight IDs:** `["AI-102"]`
- **Endpoint:** `/api/fuel/readiness`
- **Payload:**
  ```json
  { "flightId": "AI-102" }
  ```

**How It Works:**
1. Flight ID extracted: `AI-102`
2. Keywords: "fuel", "plan", "uplift" → fuel domain
3. Calls FuelOrchestrator
4. Returns fuel ordered, uplift status, supplier info

---

### 5. All Readiness Blockers Query

**Sample Query:**
```
"Show all readiness blockers for today."
```

**Classification:**
- **Intent:** `maintenance_readiness`
- **Flight IDs:** `[]` (empty)
- **Endpoint:** `/api/maintenance/readiness`
- **Payload:**
  ```json
  { "flightId": "" }
  ```

**How It Works:**
1. No flight IDs found
2. Keywords: "blockers", "all" → maintenance domain + broad query
3. Date context: "today" (extracted for logging)
4. Sends empty flightId → all flights
5. BigQuery filters by today's timestamp
6. Returns all blocking maintenance issues

**Result:** All flights with readiness blockers for today.

---

### 6. What-If Scenario (Unsupported)

**Sample Query:**
```
"What-if we change aircraft for flight AI-102?"
```

**Classification:**
- **Intent:** `what_if_scenario`
- **Flight IDs:** `["AI-102"]`
- **Endpoint:** `""` (empty - not supported)
- **Response:**
  ```json
  {
    "success": false,
    "intent": "what_if_scenario",
    "extractedFlightIds": ["AI-102"],
    "error": {
      "code": "UNSUPPORTED_FEATURE",
      "message": "What-if scenario analysis is not currently supported",
      "detail": "To compare aircraft, query each flight separately: 1) Check current flight readiness, 2) Check substitute aircraft readiness, 3) Compare the results manually."
    }
  }
  ```

**How It Works:**
1. Detects what-if keywords: "what-if", "change aircraft"
2. Returns helpful error with workaround instructions
3. Suggests querying each aircraft separately

---

### 7. Readiness Summary for Time Range

**Sample Query:**
```
"Give me readiness summary for next 6 hours."
```

**Classification:**
- **Intent:** `maintenance_readiness` (broad query)
- **Flight IDs:** `[]` (empty)
- **Endpoint:** `/api/maintenance/readiness`
- **Date/Time Context:** `next 6 hours`
- **Payload:**
  ```json
  { "flightId": "" }
  ```

**How It Works:**
1. No specific flight ID
2. Keywords: "summary", "readiness" + time range "next 6 hours"
3. Defaults to maintenance for broad summaries
4. Sends empty flightId → all flights
5. Vertex AI evaluates time-based priorities

**Alternative:** If you want comprehensive summary for a specific flight:
```
"Give me readiness summary for flight AA-123 for next 6 hours"
```
→ Intent: `comprehensive_readiness` (flight ID present)

---

## Intent Classification Logic

### Priority Order

1. **What-If Detection** (highest priority)
   - Keywords: "what-if", "change aircraft", "substitute"
   - Returns unsupported error

2. **Domain-Specific Keywords** (sorted by length)
   - Matches longest phrases first
   - Example: "fuel plan" before "fuel"

3. **Broad Query Indicators**
   - "all", "which", "show all", "blockers", "pending", "critical"
   - Triggers empty flightId for domain queries

4. **Readiness + Flight ID**
   - General readiness words + flight ID
   - Defaults to comprehensive

5. **Flight ID Only**
   - Flight ID without domain keywords
   - Defaults to comprehensive

### Confidence Scoring

| Scenario | Confidence | Reason |
|----------|-----------|---------|
| Domain keyword + Flight ID(s) | **High** | Clear intent and target |
| Broad query + Domain keyword | **High** | Clear domain, intentional broad query |
| Domain keyword, no Flight ID | **Medium** | Clear domain, unclear scope |
| Unknown intent | **Low** | Cannot classify |

---

## Flight ID Extraction

### Supported Formats

All formats normalized to `XX-NNN`:

| Input Format | Normalized |
|--------------|-----------|
| `AI-102` | `AI-102` |
| `AI102` | `AI-102` |
| `AI 102` | `AI-102` |
| `ai-102` | `AI-102` |
| `AA-123, AI-456` | `["AA-123", "AI-456"]` |

### Regex Pattern
```regex
\b([A-Z]{2,3}[-\s]?\d{2,4})\b
```

Matches:
- 2-3 letter airline codes
- Optional hyphen or space
- 2-4 digit flight numbers

---

## Date/Time Context Extraction

### Supported Patterns

| Pattern | Example | Extracted |
|---------|---------|-----------|
| Tomorrow | "tomorrow 10:00 AM" | `tomorrow 10:00 AM` |
| Today | "today" | `today` |
| Relative hours | "next 6 hours" | `next 6 hours` |
| Relative hours | "in 3 hours" | `in 3 hours` |
| Specific time | "10:00 AM" | `10:00 AM` |

**Note:** Date/time is extracted for context and logging but **not sent to Function App** (API doesn't support date parameters). Time logic is handled by Vertex AI.

---

## Payload Formation

### Empty Flight ID (Broad Queries)

```csharp
// Query: "Which aircraft have pending maintenance?"
// Classification: maintenance_readiness, FlightIds = []

new MaintTelemetryRequest 
{ 
    FlightId = string.Empty  // Triggers "all flights" in Function App
}
```

### Single Flight ID

```csharp
// Query: "Is flight AI-102 ready?"
// Classification: comprehensive_readiness, FlightIds = ["AI-102"]

new UnifiedTelemetryRequest 
{ 
    FlightId = "AI-102"
}
```

### Multiple Flight IDs

```csharp
// Query: "Compare AA-123, AI-456, FL-789"
// Classification: comprehensive_readiness, FlightIds = ["AA-123", "AI-456", "FL-789"]

new UnifiedTelemetryRequest 
{ 
    FlightId = "AA-123,AI-456,FL-789"  // Comma-separated
}
```

---

## Keyword Mappings

### Crew Domain
- crew, pilot, captain, purser
- rest hours, fatigue
- **compliant, compliance** ← NEW
- **assigned crew, crew roster** ← NEW

### Fuel Domain
- fuel, refuel, gallons
- **fuel plan, uplift** ← NEW
- **fuel vs** ← NEW

### Maintenance Domain
- maintenance, repair, engine, tire, grounded
- **critical maintenance** ← NEW
- **pending maintenance** ← NEW
- **aircraft maintenance** ← NEW

### Comprehensive
- comprehensive, dispatch, full readiness
- **departure ready** ← NEW
- **readiness summary** ← NEW

### Broad Query Indicators
- all, any, which
- **show all, list all** ← NEW
- **blockers, pending, critical** ← NEW
- **today** ← NEW

---

## Testing Examples

All sample queries are in `FlightReadinessEngine.BFF.http`:

```http
###
# Sample 1: Date/Time + Flight ID
POST /api/readiness/query
{
  "userQuery": "Is flight AI-102 on tomorrow 10:00 AM departure ready?"
}

###
# Sample 2: Broad Maintenance Query
POST /api/readiness/query
{
  "userQuery": "Which aircraft have pending critical maintenance?"
}

###
# Sample 3: Crew Compliance
POST /api/readiness/query
{
  "userQuery": "Is the assigned crew for flight AI-102 compliant?"
}

###
# Sample 4: Fuel Plan vs Uplift
POST /api/readiness/query
{
  "userQuery": "What is the fuel plan vs uplift for flight AI-102?"
}

###
# Sample 5: All Blockers
POST /api/readiness/query
{
  "userQuery": "Show all readiness blockers for today."
}

###
# Sample 6: What-If (Returns Error)
POST /api/readiness/query
{
  "userQuery": "What-if we change aircraft for flight AI-102?"
}

###
# Sample 7: Summary with Time Range
POST /api/readiness/query
{
  "userQuery": "Give me readiness summary for next 6 hours."
}
```

---

## Response Examples

### Broad Query Response

**Query:** "Which aircraft have pending critical maintenance?"

**Response:**
```json
{
  "success": true,
  "intent": "maintenance_readiness",
  "query": "Which aircraft have pending critical maintenance?",
  "extractedFlightIds": [],
  "targetEndpoint": "/api/maintenance/readiness",
  "data": [
    {
      "flightId": "AA-123",
      "clearanceStatus": "GROUNDED_IMMEDIATELY",
      "riskAssessmentSummary": "Critical engine inspection overdue...",
      "mitigationSteps": ["Schedule emergency inspection", "Ground aircraft"]
    },
    {
      "flightId": "FL-789",
      "clearanceStatus": "GROUNDED_IMMEDIATELY",
      "riskAssessmentSummary": "Tire wear at 5% - replacement required...",
      "mitigationSteps": ["Replace tires immediately"]
    }
  ],
  "timestamp": "2026-07-10T10:30:00Z"
}
```

### What-If Error Response

**Query:** "What-if we change aircraft for flight AI-102?"

**Response:**
```json
{
  "success": false,
  "intent": "what_if_scenario",
  "query": "What-if we change aircraft for flight AI-102?",
  "extractedFlightIds": ["AI-102"],
  "error": {
    "code": "UNSUPPORTED_FEATURE",
    "message": "What-if scenario analysis is not currently supported",
    "detail": "To compare aircraft, query each flight separately: 1) Check current flight readiness, 2) Check substitute aircraft readiness, 3) Compare the results manually."
  }
}
```

---

## Summary of Enhancements

| Feature | Status | Notes |
|---------|--------|-------|
| Flight ID extraction | ✅ Enhanced | Multiple formats supported |
| Date/time extraction | ✅ New | Extracted for context (not sent to API) |
| Broad queries (no flight ID) | ✅ New | Empty flightId triggers "all flights" |
| Domain-specific keywords | ✅ Enhanced | 20+ new keywords added |
| What-if scenarios | ✅ New | Detected and returns helpful error |
| Compliance queries | ✅ New | Maps to crew domain |
| Blocker queries | ✅ New | Maps to maintenance domain |
| Summary queries | ✅ New | Maps to appropriate domain |
| Multi-flight queries | ✅ Existing | Comma-separated flight IDs |
| Confidence scoring | ✅ Enhanced | Context-aware scoring |

---

## Limitations

1. **Date/Time Parameters:** Extracted but not sent to Function App (API doesn't support date filtering)
2. **What-If Scenarios:** Not supported by Function App - returns error with workaround
3. **Custom Aircraft Substitution:** Not available - must query each aircraft separately

---

## Future Enhancements (Optional)

- [ ] AI-powered NLU (OpenAI/Azure OpenAI) for better intent classification
- [ ] Date range filtering support (requires Function App updates)
- [ ] What-if scenario analysis (requires new Function App endpoint)
- [ ] Multi-language support
- [ ] Query history and suggestions

---

**Last Updated:** 2026-07-10  
**Version:** 2.0 (Enhanced Intent Classifier)
