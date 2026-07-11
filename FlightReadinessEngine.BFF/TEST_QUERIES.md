# Test Queries for Operational Intelligence

## Purpose
This file contains test queries for validating the enhanced intent classification system. Use these with the `/api/readiness/query` endpoint.

---

## 1. Root Cause Analysis Queries

### Test Case 1.1 - Direct "What Happened"
```
What happened with flight AA-123?
```
**Expected Intent:** `root_cause_analysis`
**Expected Endpoint:** `/api/intelligence/root-cause`
**Expected FlightId:** `["AA-123"]`

### Test Case 1.2 - Specific Issue
```
Why did the fuel ticket fail for UPS902?
```
**Expected Intent:** `root_cause_analysis`
**Expected Endpoint:** `/api/intelligence/root-cause`
**Expected FlightId:** `["UPS902"]`

### Test Case 1.3 - Multiple Flights
```
What caused the delays for AA-123 and AI-101?
```
**Expected Intent:** `root_cause_analysis`
**Expected Endpoint:** `/api/intelligence/root-cause`
**Expected FlightId:** `["AA-123", "AI-101"]`

---

## 2. Explainability Queries

### Test Case 2.1 - Status Color
```
Why is flight AA-123 red?
```
**Expected Intent:** `explainability`
**Expected Endpoint:** `/api/intelligence/explain`
**Expected FlightId:** `["AA-123"]`

### Test Case 2.2 - General Explain
```
Explain the status of UPS902
```
**Expected Intent:** `explainability`
**Expected Endpoint:** `/api/intelligence/explain`
**Expected FlightId:** `["UPS902"]`

### Test Case 2.3 - Failed Rule
```
What rule failed for AI-101?
```
**Expected Intent:** `explainability`
**Expected Endpoint:** `/api/intelligence/explain`
**Expected FlightId:** `["AI-101"]`

---

## 3. Next Best Action Queries

### Test Case 3.1 - Direct Action Request
```
What should I do about flight AA-123?
```
**Expected Intent:** `next_best_action`
**Expected Endpoint:** `/api/intelligence/next-action`
**Expected FlightId:** `["AA-123"]`

### Test Case 3.2 - Next Steps
```
Next action for UPS902
```
**Expected Intent:** `next_best_action`
**Expected Endpoint:** `/api/intelligence/next-action`
**Expected FlightId:** `["UPS902"]`

### Test Case 3.3 - Recommendation Request
```
Recommend action for AI-101
```
**Expected Intent:** `next_best_action`
**Expected Endpoint:** `/api/intelligence/next-action`
**Expected FlightId:** `["AI-101"]`

---

## 4. Readiness Score Queries

### Test Case 4.1 - How Ready
```
How ready is flight AA-123?
```
**Expected Intent:** `readiness_score`
**Expected Endpoint:** `/api/intelligence/readiness-score`
**Expected FlightId:** `["AA-123"]`

### Test Case 4.2 - Readiness Score
```
Readiness score for UPS902
```
**Expected Intent:** `readiness_score`
**Expected Endpoint:** `/api/intelligence/readiness-score`
**Expected FlightId:** `["UPS902"]`

### Test Case 4.3 - Overall Readiness
```
Overall readiness for AI-101
```
**Expected Intent:** `readiness_score`
**Expected Endpoint:** `/api/intelligence/readiness-score`
**Expected FlightId:** `["AI-101"]`

### Test Case 4.4 - Just "Score"
```
Score for FL456
```
**Expected Intent:** `readiness_score`
**Expected Endpoint:** `/api/intelligence/readiness-score`
**Expected FlightId:** `["FL456"]`

---

## 5. Delay Prediction Queries

### Test Case 5.1 - Will Be Delayed
```
Will flight AA-123 be delayed?
```
**Expected Intent:** `delay_prediction`
**Expected Endpoint:** `/api/intelligence/delay-prediction`
**Expected FlightId:** `["AA-123"]`

### Test Case 5.2 - Expected Delay
```
Expected delay for UPS902
```
**Expected Intent:** `delay_prediction`
**Expected Endpoint:** `/api/intelligence/delay-prediction`
**Expected FlightId:** `["UPS902"]`

### Test Case 5.3 - Predict Delay
```
Predict delay for AI-101
```
**Expected Intent:** `delay_prediction`
**Expected Endpoint:** `/api/intelligence/delay-prediction`
**Expected FlightId:** `["AI-101"]`

### Test Case 5.4 - Late Departure
```
Late departure prediction for FL456
```
**Expected Intent:** `delay_prediction`
**Expected Endpoint:** `/api/intelligence/delay-prediction`
**Expected FlightId:** `["FL456"]`

---

## 6. Cascading Impact Queries

### Test Case 6.1 - What Else Affected
```
What else will be affected by flight AA-123?
```
**Expected Intent:** `cascading_impact`
**Expected Endpoint:** `/api/intelligence/cascading-impact`
**Expected FlightId:** `["AA-123"]`

### Test Case 6.2 - Cascading Impact
```
Cascading impact of UPS902 delay
```
**Expected Intent:** `cascading_impact`
**Expected Endpoint:** `/api/intelligence/cascading-impact`
**Expected FlightId:** `["UPS902"]`

### Test Case 6.3 - Ripple Effect
```
Ripple effect for AI-101
```
**Expected Intent:** `cascading_impact`
**Expected Endpoint:** `/api/intelligence/cascading-impact`
**Expected FlightId:** `["AI-101"]`

### Test Case 6.4 - Downstream Impact
```
Downstream impact of FL456
```
**Expected Intent:** `cascading_impact`
**Expected Endpoint:** `/api/intelligence/cascading-impact`
**Expected FlightId:** `["FL456"]`

---

## 7. Confidence Score Queries

### Test Case 7.1 - How Confident
```
How confident is the recommendation for AA-123?
```
**Expected Intent:** `confidence_score`
**Expected Endpoint:** `/api/intelligence/confidence`
**Expected FlightId:** `["AA-123"]`

### Test Case 7.2 - Confidence Score
```
Confidence score for UPS902 prediction
```
**Expected Intent:** `confidence_score`
**Expected Endpoint:** `/api/intelligence/confidence`
**Expected FlightId:** `["UPS902"]`

### Test Case 7.3 - Confidence Level
```
Confidence level for AI-101
```
**Expected Intent:** `confidence_score`
**Expected Endpoint:** `/api/intelligence/confidence`
**Expected FlightId:** `["AI-101"]`

---

## 8. Traditional Readiness Queries (Regression Tests)

### Test Case 8.1 - Comprehensive Readiness
```
Is flight AA-123 ready?
```
**Expected Intent:** `comprehensive_readiness`
**Expected Endpoint:** `/api/flight/comprehensive-readiness`

### Test Case 8.2 - Crew Readiness
```
Check crew status for UPS902
```
**Expected Intent:** `crew_readiness`
**Expected Endpoint:** `/api/crew/readiness`

### Test Case 8.3 - Fuel Readiness
```
Check fuel for AI-101
```
**Expected Intent:** `fuel_readiness`
**Expected Endpoint:** `/api/fuel/readiness`

### Test Case 8.4 - Maintenance Readiness
```
Check maintenance for FL456
```
**Expected Intent:** `maintenance_readiness`
**Expected Endpoint:** `/api/maintenance/readiness`

### Test Case 8.5 - No Flight ID (Default to Maintenance)
```
Which aircraft have pending maintenance?
```
**Expected Intent:** `maintenance_readiness`
**Expected Endpoint:** `/api/maintenance/readiness`
**Expected FlightId:** `[]` (empty)

---

## 9. Edge Cases

### Test Case 9.1 - Multiple Keywords
```
Why is the crew not ready for flight AA-123?
```
**Expected Intent:** `explainability` (higher priority than crew_readiness)
**Expected Endpoint:** `/api/intelligence/explain`
**Expected FlightId:** `["AA-123"]`

### Test Case 9.2 - What-If Scenario (Unsupported)
```
What if we swap aircraft for AA-123?
```
**Expected Intent:** `what_if_scenario`
**Expected Endpoint:** `""` (empty)
**Expected Success:** `false`
**Expected Error Code:** `UNSUPPORTED_FEATURE`

### Test Case 9.3 - Ambiguous Query
```
Tell me about AA-123
```
**Expected Intent:** `comprehensive_readiness` (flight ID detected, default behavior)
**Expected Endpoint:** `/api/flight/comprehensive-readiness`

### Test Case 9.4 - No Flight ID, No Keywords
```
Show me everything
```
**Expected Intent:** `maintenance_readiness` (default for no flight ID)
**Expected Endpoint:** `/api/maintenance/readiness`
**Expected FlightId:** `[]` (empty)

---

## 10. Complex Scenarios

### Test Case 10.1 - Multiple Flights + Operational Intelligence
```
Why are flights AA-123 and UPS902 red?
```
**Expected Intent:** `explainability`
**Expected Endpoint:** `/api/intelligence/explain`
**Expected FlightId:** `["AA-123", "UPS902"]`

### Test Case 10.2 - Chained Questions (Context)
```
What happened with AA-123 and what should we do?
```
**Expected Intent:** `root_cause_analysis` (first keyword match)
**Expected Endpoint:** `/api/intelligence/root-cause`
**Expected FlightId:** `["AA-123"]`
**Note:** Second part ("what should we do") would need separate query

### Test Case 10.3 - Natural Language Variations
```
Can you tell me why AA-123 is showing red status?
```
**Expected Intent:** `explainability`
**Expected Endpoint:** `/api/intelligence/explain`
**Expected FlightId:** `["AA-123"]`

---

## Testing Methodology

### Manual Testing
1. Use Swagger UI at `https://localhost:7042/`
2. Navigate to `/api/readiness/query` endpoint
3. Submit each test query
4. Verify response matches expected values

### Automated Testing (Recommended)
```csharp
[Theory]
[InlineData("What happened with flight AA-123?", "root_cause_analysis", "/api/intelligence/root-cause", "AA-123")]
[InlineData("Why is flight AA-123 red?", "explainability", "/api/intelligence/explain", "AA-123")]
public async Task ClassifyIntent_ShouldReturnCorrectIntent(
    string query, 
    string expectedIntent, 
    string expectedEndpoint, 
    string expectedFlightId)
{
    // Arrange
    var classifier = new IntentClassifierService(_logger);
    
    // Act
    var result = classifier.ClassifyIntent(query);
    
    // Assert
    Assert.Equal(expectedIntent, result.Intent);
    Assert.Equal(expectedEndpoint, result.TargetEndpoint);
    Assert.Contains(expectedFlightId, result.FlightIds);
}
```

---

## Success Criteria

? All test cases return expected intent type
? All flight IDs extracted correctly
? All endpoints routed correctly
? No regression in existing functionality
? Edge cases handled gracefully
? Error messages are user-friendly

---

## Validation Checklist

- [ ] Root Cause Analysis queries (3/3 tests pass)
- [ ] Explainability queries (3/3 tests pass)
- [ ] Next Best Action queries (3/3 tests pass)
- [ ] Readiness Score queries (4/4 tests pass)
- [ ] Delay Prediction queries (4/4 tests pass)
- [ ] Cascading Impact queries (4/4 tests pass)
- [ ] Confidence Score queries (3/3 tests pass)
- [ ] Traditional Readiness queries (5/5 tests pass)
- [ ] Edge Cases (4/4 tests pass)
- [ ] Complex Scenarios (3/3 tests pass)

**Total Test Cases: 36**
