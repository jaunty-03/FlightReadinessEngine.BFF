# Timeout Handling Enhancement - Summary

## Issue Resolved
**Original Error:** "The request was canceled due to the configured HttpClient.Timeout of 120 seconds elapsing."

**Solution:** Enhanced timeout handling with better error messages, detailed logging, and increased timeout for development.

---

## Changes Applied

### 1. **Enhanced Error Handling in FunctionAppClient.cs**

#### Added:
- ? Specific `TaskCanceledException` handling for timeouts
- ? Request duration tracking and logging
- ? User-friendly timeout error messages
- ? Differentiation between timeout and cancellation

#### Before:
```csharp
catch (HttpRequestException ex)
{
    _logger.LogError(ex, "HTTP error calling Function App endpoint: {Endpoint}", endpoint);
    throw;
}
```

#### After:
```csharp
catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
{
    var duration = DateTime.UtcNow - startTime;
    _logger.LogError(ex, "Timeout calling Function App endpoint: {Endpoint} after {Duration}ms",
        endpoint, duration.TotalMilliseconds);
    throw new HttpRequestException(
        $"Request to {endpoint} timed out after {duration.TotalSeconds:F1} seconds. " +
        $"The Function App may be processing a complex query or experiencing high load.", ex);
}
```

---

### 2. **Enhanced Error Handling in ReadinessOrchestratorService.cs**

#### Added:
- ? Timeout-specific error code: `FUNCTION_APP_TIMEOUT`
- ? Context preservation (intent, flight IDs, endpoint)
- ? Actionable error messages with troubleshooting hints

#### Before:
```json
{
  "success": false,
  "intent": "unknown",
  "error": {
    "code": "FUNCTION_APP_ERROR",
    "message": "Failed to call the Function App",
    "detail": "TaskCanceledException..."
  }
}
```

#### After:
```json
{
  "success": false,
  "intent": "cascading_impact",
  "query": "What else affected by AA-123?",
  "extractedFlightIds": ["AA-123"],
  "targetEndpoint": "/api/intelligence/cascading-impact",
  "error": {
    "code": "FUNCTION_APP_TIMEOUT",
    "message": "The request to the Function App timed out",
    "detail": "Request to /api/intelligence/cascading-impact timed out after 120.0 seconds. Try simplifying your query or check if the Function App is running."
  }
}
```

---

### 3. **Configuration Updates**

#### appsettings.json (Production)
```json
{
  "FunctionApp": {
    "BaseUrl": "http://localhost:7041",
    "TimeoutSeconds": 120,
    "RetryCount": 2,
    "RetryDelaySeconds": 1,
    "CircuitBreakerThreshold": 5,
    "CircuitBreakerDurationSeconds": 30
  },
  "Resilience": {
    "EnableRetry": true,
    "EnableCircuitBreaker": false,
    "OperationalIntelligenceTimeoutSeconds": 60,
    "ReadinessCheckTimeoutSeconds": 30
  }
}
```

#### appsettings.Development.json (Local Development)
```json
{
  "FunctionApp": {
    "BaseUrl": "http://localhost:7041",
    "TimeoutSeconds": 300,  // 5 minutes for debugging
    "RetryCount": 2,
    "RetryDelaySeconds": 1
  },
  "Resilience": {
    "EnableRetry": true,
    "EnableCircuitBreaker": false,
    "OperationalIntelligenceTimeoutSeconds": 180,
    "ReadinessCheckTimeoutSeconds": 60
  }
}
```

---

## Immediate Actions

### Option 1: Hot Reload (If Debugging)
Since you're currently debugging, try **Hot Reload**:
1. Press `Ctrl+Alt+F5` or click the Hot Reload button
2. The changes should apply without restarting

### Option 2: Restart Application
1. Stop the current debug session (`Shift+F5`)
2. Restart the application (`F5`)
3. The new 300-second timeout will apply

### Option 3: Check Function App Status
```powershell
# Test if Function App is running
Invoke-RestMethod -Uri "http://localhost:7041/api/health" -Method Get
```

---

## New Error Codes

| Error Code | Meaning | Action Required |
|------------|---------|-----------------|
| `FUNCTION_APP_TIMEOUT` | Request exceeded timeout | Check Function App status, simplify query, or increase timeout |
| `FUNCTION_APP_ERROR` | General HTTP error | Check Function App logs |
| `UNKNOWN_INTENT` | Query not understood | Rephrase query with flight ID or domain |
| `UNSUPPORTED_FEATURE` | What-if scenarios | Query flights separately |
| `INTERNAL_ERROR` | BFF internal error | Check BFF logs |

---

## Timeout Recommendations by Query Type

| Query Type | Recommended Timeout | Rationale |
|------------|---------------------|-----------|
| **Crew Readiness** | 30-45s | Simple database query |
| **Fuel Readiness** | 30-45s | Simple database query |
| **Maintenance Readiness** | 45-60s | May query multiple systems |
| **Comprehensive Readiness** | 60-90s | Aggregates multiple domains |
| **Root Cause Analysis** | 90-120s | AI processing required |
| **Explainability** | 90-120s | AI processing required |
| **Delay Prediction** | 60-90s | Statistical analysis |
| **Cascading Impact** | 120-180s | Complex graph traversal |
| **Readiness Score** | 45-60s | Calculation across domains |

---

## Logging Enhancements

### New Log Entries

#### Success Case:
```
[Info] Calling Function App endpoint: /api/crew/readiness
[Info] Function App response received in 2345ms for /api/crew/readiness
```

#### Timeout Case:
```
[Info] Calling Function App endpoint: /api/intelligence/cascading-impact
[Error] Timeout calling Function App endpoint: /api/intelligence/cascading-impact after 120000ms
```

#### Request Canceled:
```
[Info] Calling Function App endpoint: /api/crew/readiness
[Error] Request canceled for Function App endpoint: /api/crew/readiness after 5678ms
```

---

## Troubleshooting Steps

### Step 1: Verify Timeout Configuration
```powershell
# Check current configuration
Get-Content .\appsettings.Development.json | ConvertFrom-Json | Select-Object -ExpandProperty FunctionApp
```

**Expected Output:**
```
BaseUrl              : http://localhost:7041
TimeoutSeconds       : 300
RetryCount          : 2
RetryDelaySeconds   : 1
```

### Step 2: Test Function App Connectivity
```powershell
# Simple connectivity test
Test-NetConnection -ComputerName localhost -Port 7041
```

### Step 3: Test Function App Endpoint Directly
```powershell
# Bypass BFF and test Function App directly
$body = @{ FlightId = "AA-123" } | ConvertTo-Json
Measure-Command {
    Invoke-RestMethod -Uri "http://localhost:7041/api/crew/readiness" `
        -Method Post -Body $body -ContentType "application/json"
}
```

### Step 4: Review Logs for Patterns
```powershell
# Check for timeout patterns
Get-Content .\logs\*.log | Select-String "Timeout" | Group-Object | Sort-Object Count -Descending
```

---

## Performance Optimization Tips

### For Queries Timing Out

#### 1. Add Flight ID
? **Slow:** "Show me all pending maintenance"
? **Fast:** "Show maintenance for flight AA-123"

#### 2. Use Domain-Specific Queries
? **Slow:** "Is everything ready?"
? **Fast:** "Is crew ready for AA-123?"

#### 3. Break Down Complex Queries
? **Slow:** "What happened with all delayed flights and show cascading impact?"
? **Fast:** Query one at a time:
- "What happened with flight AA-123?"
- "Show cascading impact for AA-123"

---

## Documentation Created

### 1. TIMEOUT_TROUBLESHOOTING.md
Comprehensive guide covering:
- Quick fixes
- Root cause analysis
- Configuration options
- Debugging steps
- Performance optimization
- Production considerations
- Monitoring and alerts

### 2. This Summary Document
Quick reference for the changes made.

---

## Testing the Fix

### Test Case 1: Normal Query (Should Succeed)
```json
POST /api/readiness/query
{
  "query": "Check crew for AA-123"
}
```

**Expected:** Success within 5-10 seconds

### Test Case 2: Complex Query (May Timeout)
```json
POST /api/readiness/query
{
  "query": "Show cascading impact for all delayed flights"
}
```

**Expected:** 
- May timeout if Function App not optimized
- Should return `FUNCTION_APP_TIMEOUT` error with helpful message

### Test Case 3: Function App Down
Stop Function App, then:
```json
POST /api/readiness/query
{
  "query": "Is flight AA-123 ready?"
}
```

**Expected:** Connection error with clear message

---

## Next Steps

### Immediate (You)
1. ? **Restart the application** to apply timeout changes
2. ? **Verify Function App is running** on port 7041
3. ? **Test a simple query** (e.g., "Check crew for AA-123")
4. ? **Monitor response times** in logs

### Short Term (Function App Team)
1. ? **Add health check endpoint** (`/api/health`)
2. ? **Optimize slow queries** (especially "all flights")
3. ? **Implement caching** for frequently requested data
4. ? **Add timeout to AI calls** to prevent hanging

### Long Term (DevOps)
1. ?? **Implement Polly for retry policies**
2. ?? **Add circuit breaker pattern**
3. ?? **Set up Application Insights**
4. ?? **Configure alerts for timeout rates**

---

## Files Modified

1. ? `FlightReadinessEngine.BFF/Services/FunctionAppClient.cs`
   - Enhanced timeout exception handling
   - Added request duration logging
   - Improved error messages

2. ? `FlightReadinessEngine.BFF/Services/ReadinessOrchestratorService.cs`
   - Added timeout-specific error code
   - Preserved context in error responses
   - Enhanced error details

3. ? `FlightReadinessEngine.BFF/appsettings.json`
   - Added retry configuration
   - Added resilience settings
   - Added circuit breaker config (for future use)

4. ? `FlightReadinessEngine.BFF/appsettings.Development.json`
   - Increased timeout to 300 seconds
   - Enhanced logging levels
   - Added resilience settings

5. ? `FlightReadinessEngine.BFF/TIMEOUT_TROUBLESHOOTING.md` (NEW)
   - Comprehensive troubleshooting guide

6. ? `FlightReadinessEngine.BFF/TIMEOUT_SUMMARY.md` (THIS FILE)
   - Quick reference summary

---

## Key Benefits

? **Better User Experience**
- Clear error messages explaining what went wrong
- Actionable suggestions for resolution
- Context preserved (intent, flight IDs)

? **Improved Debugging**
- Request duration logged for every call
- Specific timeout vs general error differentiation
- Detailed error context

? **Production Ready**
- Configurable timeouts per environment
- Resilience patterns ready to implement
- Monitoring-friendly log structure

? **Developer Friendly**
- Longer timeout for local development (5 minutes)
- Comprehensive troubleshooting documentation
- Clear recommendations by query type

---

## Quick Reference

### Current Timeout Values

| Environment | Timeout | Purpose |
|------------|---------|---------|
| Development | 300s (5 min) | Allow debugging and complex queries |
| Production | 120s (2 min) | Prevent resource exhaustion |
| Per-Intent | Varies | Future enhancement |

### Error Response Example

```json
{
  "success": false,
  "intent": "cascading_impact",
  "query": "What else will be affected by AA-123?",
  "extractedFlightIds": ["AA-123"],
  "targetEndpoint": "/api/intelligence/cascading-impact",
  "error": {
    "code": "FUNCTION_APP_TIMEOUT",
    "message": "The request to the Function App timed out",
    "detail": "Request to /api/intelligence/cascading-impact timed out after 120.0 seconds. The Function App may be processing a complex query or experiencing high load. Try simplifying your query or check if the Function App is running."
  },
  "timestamp": "2024-01-15T14:30:00Z"
}
```

---

## Support

- **Troubleshooting Guide:** See `TIMEOUT_TROUBLESHOOTING.md`
- **Configuration Options:** See `appsettings.json` and `appsettings.Development.json`
- **Query Examples:** See `QUERY_EXAMPLES.md`
- **Test Cases:** See `TEST_QUERIES.md`

---

**Status:** ? **Ready to Deploy**  
**Build Status:** ? **Successful**  
**Hot Reload:** ?? **Restart recommended for timeout changes**

---

**Last Updated:** January 2024  
**Version:** 1.1.0 (Enhanced Timeout Handling)
