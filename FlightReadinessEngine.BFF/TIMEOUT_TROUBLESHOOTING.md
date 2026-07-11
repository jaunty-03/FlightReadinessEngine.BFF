# Timeout Troubleshooting Guide

## Issue Overview
**Error:** "The request was canceled due to the configured HttpClient.Timeout of 120 seconds elapsing."

This error occurs when the Function App doesn't respond within the configured timeout period (default: 120 seconds).

---

## Quick Fixes

### 1. **Increase Timeout (Temporary Solution)**

Edit `appsettings.json`:
```json
{
  "FunctionApp": {
    "BaseUrl": "http://localhost:7041",
    "TimeoutSeconds": 300  // Increase from 120 to 300 (5 minutes)
  }
}
```

?? **Warning:** This is a temporary fix. Long timeouts indicate underlying performance issues.

---

### 2. **Check if Function App is Running**

```powershell
# Test Function App health
Invoke-RestMethod -Uri "http://localhost:7041/api/health" -Method Get

# Or use curl
curl http://localhost:7041/api/health
```

If the Function App isn't running:
1. Start the Function App project
2. Verify it's listening on port `7041`
3. Check the Function App logs for startup errors

---

### 3. **Simplify Complex Queries**

Instead of:
```
"What happened with all flights and show cascading impact?"
```

Try:
```
"What happened with flight AA-123?"
```

**Complex queries that may timeout:**
- Queries without flight IDs (all aircraft)
- Multiple operational intelligence operations
- Cascading impact analysis for many flights

---

## Root Cause Analysis

### Common Causes

| Cause | Symptoms | Solution |
|-------|----------|----------|
| **Function App Not Running** | Immediate timeout or connection refused | Start the Function App |
| **Cold Start** | First request times out | Wait and retry |
| **Large Dataset** | Timeouts on "all flights" queries | Filter by flight ID |
| **Complex AI Operations** | Timeouts on RCA/Explainability | Optimize AI prompts |
| **Database Performance** | Slow query responses | Index optimization |
| **Network Issues** | Intermittent timeouts | Check network/firewall |

---

## Configuration Options

### Enhanced Configuration (Already Applied)

Your `appsettings.json` now includes:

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

### Timeout Recommendations by Intent Type

| Intent Type | Recommended Timeout |
|-------------|---------------------|
| Readiness Checks | 30 seconds |
| Crew/Fuel/Maintenance | 45 seconds |
| Comprehensive Readiness | 60 seconds |
| Root Cause Analysis | 90 seconds |
| Explainability | 90 seconds |
| Delay Prediction | 60 seconds |
| Cascading Impact | 120 seconds |
| Readiness Score | 45 seconds |

---

## Error Messages

### Before Enhancement
```json
{
  "success": false,
  "error": {
    "code": "FUNCTION_APP_ERROR",
    "message": "Failed to call the Function App",
    "detail": "The request was canceled..."
  }
}
```

### After Enhancement (New)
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
    "detail": "The Function App did not respond within the timeout period. Request to /api/intelligence/cascading-impact timed out after 120.0 seconds. The Function App may be processing a complex query or experiencing high load. Try simplifying your query or check if the Function App is running."
  }
}
```

---

## Debugging Steps

### Step 1: Verify BFF Configuration
```powershell
# Check appsettings.json
Get-Content .\appsettings.json | ConvertFrom-Json | Select-Object -ExpandProperty FunctionApp
```

### Step 2: Test Function App Directly
```powershell
# Test a simple endpoint
$body = @{ FlightId = "AA-123" } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:7041/api/crew/readiness" `
  -Method Post -Body $body -ContentType "application/json"
```

### Step 3: Check BFF Logs
Look for these log entries:
```
[Info] Calling Function App endpoint: /api/intelligence/cascading-impact
[Info] Function App response received in 125000ms for /api/intelligence/cascading-impact
[Error] Timeout calling Function App endpoint: /api/intelligence/cascading-impact after 120000ms
```

### Step 4: Monitor Response Times
The enhanced logging now shows duration:
```
[Info] Function App response received in 45234ms for /api/crew/readiness
```

---

## Performance Optimization

### For Function App Team

#### 1. Implement Timeouts in AI Calls
```csharp
var chatClient = new ChatClient(endpoint, credential);
var options = new ChatCompletionOptions
{
    Timeout = TimeSpan.FromSeconds(30) // Prevent long-running AI calls
};
```

#### 2. Add Caching
```csharp
// Cache frequently requested data
[MemoryCache(Duration = 300)] // 5 minutes
public async Task<ReadinessResponse> GetCrewReadiness(string flightId)
```

#### 3. Implement Pagination
```csharp
// For "all flights" queries
public async Task<PagedResponse> GetAllMaintenance(int page = 1, int pageSize = 50)
```

#### 4. Use Background Processing
```csharp
// For complex operations like cascading impact
[QueueTrigger("cascading-impact-queue")]
public async Task ProcessCascadingImpact(string flightId)
```

---

## Resilience Patterns (Future Enhancement)

### Option 1: Polly Retry Policy

Add to `Program.cs`:
```csharp
builder.Services.AddHttpClient<IFunctionAppClient, FunctionAppClient>()
    .AddPolicyHandler(Policy
        .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
        .Or<HttpRequestException>()
        .WaitAndRetryAsync(2, retryAttempt => 
            TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));
```

### Option 2: Circuit Breaker

```csharp
builder.Services.AddHttpClient<IFunctionAppClient, FunctionAppClient>()
    .AddPolicyHandler(Policy
        .HandleResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
        .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)));
```

### Option 3: Timeout per Endpoint

```csharp
var timeout = classification.Intent switch
{
    IntentTypes.CascadingImpact => TimeSpan.FromSeconds(180),
    IntentTypes.ComprehensiveReadiness => TimeSpan.FromSeconds(90),
    _ => TimeSpan.FromSeconds(60)
};

using var cts = new CancellationTokenSource(timeout);
var response = await _httpClient.PostAsync(endpoint, content, cts.Token);
```

---

## Monitoring and Alerts

### Key Metrics to Track

1. **Average Response Time by Intent Type**
   ```csharp
   _logger.LogInformation("Function App response received in {Duration}ms for {Endpoint}",
       duration.TotalMilliseconds, endpoint);
   ```

2. **Timeout Rate**
   ```csharp
   // Track: (Timeout Count / Total Requests) * 100
   ```

3. **Error Rate by Endpoint**
   ```csharp
   // Group errors by TargetEndpoint
   ```

### Sample Application Insights Query
```kusto
traces
| where message contains "Timeout calling Function App"
| summarize TimeoutCount = count() by endpoint = extract("/api/[^\"]+", 0, message)
| order by TimeoutCount desc
```

---

## Testing Timeout Scenarios

### Test Case 1: Simulated Slow Response
```powershell
# In Function App, add artificial delay
await Task.Delay(TimeSpan.FromSeconds(130));
```

### Test Case 2: Connection Refused
```powershell
# Stop Function App
# Try query from BFF - should get immediate error
```

### Test Case 3: Partial Response
```powershell
# Return incomplete JSON - should get JSON parse error
```

---

## Best Practices

### For BFF Development
? **DO:**
- Set appropriate timeouts per operation type
- Log request duration for monitoring
- Return user-friendly error messages
- Include context (intent, flight IDs) in errors

? **DON'T:**
- Use infinite timeouts
- Ignore timeout exceptions
- Return generic error messages
- Retry indefinitely without backoff

### For Query Design
? **DO:**
- Include flight IDs when possible
- Use specific domain queries
- Break complex queries into parts

? **DON'T:**
- Request "all flights" unless necessary
- Chain multiple complex operations
- Use vague queries like "show everything"

---

## Production Deployment Considerations

### 1. Azure Function App Timeout Limits
- **Consumption Plan:** Max 5 minutes (300 seconds)
- **Premium Plan:** Max 30 minutes (1800 seconds)
- **App Service Plan:** Configurable, typically 230 seconds

### 2. Recommended BFF Timeout
```json
{
  "FunctionApp": {
    "TimeoutSeconds": 60  // Less than Function App max
  }
}
```

### 3. Azure API Management (if used)
```xml
<policies>
    <inbound>
        <timeout value="90" />
    </inbound>
</policies>
```

---

## Troubleshooting Checklist

- [ ] Function App is running and healthy
- [ ] BFF can ping Function App base URL
- [ ] Timeout is appropriately configured
- [ ] Query includes flight ID (if applicable)
- [ ] Function App logs show the request was received
- [ ] Function App logs show processing started
- [ ] Check for slow database queries
- [ ] Check for slow AI API calls
- [ ] Verify network connectivity
- [ ] Check for high CPU/memory usage
- [ ] Review Application Insights for patterns

---

## Getting Help

### Log Collection
```powershell
# Collect BFF logs
Get-Content .\logs\app.log | Select-String "Timeout"

# Collect Function App logs
func azure functionapp fetch-app-settings <app-name>
```

### Key Information to Provide
1. Query that caused timeout
2. Intent type and endpoint
3. Flight IDs (if any)
4. Duration before timeout
5. Function App status
6. BFF and Function App logs

---

## Quick Reference

| Timeout Type | Configuration Location | Default | Recommended |
|--------------|----------------------|---------|-------------|
| HttpClient | appsettings.json | 120s | 60-90s |
| Function App (Consumption) | Azure Portal | 300s | 300s (max) |
| Function App (Premium) | Azure Portal | 1800s | 300s |
| Per-Request | Code | N/A | Varies by intent |

---

**Last Updated:** January 2024  
**Version:** 1.1.0 (Enhanced Timeout Handling)
