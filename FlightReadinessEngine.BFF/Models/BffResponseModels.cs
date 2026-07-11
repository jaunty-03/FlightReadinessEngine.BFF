namespace FlightReadinessEngine.BFF.Models;

/// <summary>
/// Unified BFF response model for React frontend
/// </summary>
public class ReadinessQueryResponse
{
    public bool Success { get; set; }
    public string Intent { get; set; } = string.Empty;
    public string Query { get; set; } = string.Empty;
    public List<string> ExtractedFlightIds { get; set; } = new();
    public string TargetEndpoint { get; set; } = string.Empty;
    public object? Data { get; set; }
    public ErrorDetails? Error { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class ErrorDetails
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Detail { get; set; }
}

/// <summary>
/// Intent classification result
/// </summary>
public class IntentClassificationResult
{
    public string Intent { get; set; } = string.Empty;
    public List<string> FlightIds { get; set; } = new();
    public string TargetEndpoint { get; set; } = string.Empty;
    public string Confidence { get; set; } = "High";
}

/// <summary>
/// Supported intent types
/// </summary>
public static class IntentTypes
{
    // Readiness Check Intents
    public const string ComprehensiveReadiness = "comprehensive_readiness";
    public const string CrewReadiness = "crew_readiness";
    public const string FuelReadiness = "fuel_readiness";
    public const string FlightPlanningReadiness = "flight_planning_readiness";
    public const string GroundReadiness = "ground_readiness";
    public const string MaintenanceReadiness = "maintenance_readiness";
    public const string CrewSync = "crew_sync";
    public const string GeneralReadiness = "general_readiness";
    
    // Operational Intelligence Intents
    public const string RootCauseAnalysis = "root_cause_analysis";
    public const string Explainability = "explainability";
    public const string NextBestAction = "next_best_action";
    public const string ReadinessScore = "readiness_score";
    public const string DelayPrediction = "delay_prediction";
    public const string CascadingImpact = "cascading_impact";
    public const string ConfidenceScore = "confidence_score";
    
    // Special Cases
    public const string WhatIfScenario = "what_if_scenario";
    public const string Unknown = "unknown";
}

/// <summary>
/// Function App endpoints
/// </summary>
public static class FunctionEndpoints
{
    // Readiness Check Endpoints
    public const string ComprehensiveReadiness = "/api/flight/comprehensive-readiness";
    public const string CrewReadiness = "/api/crew/readiness";
    public const string FuelReadiness = "/api/fuel/readiness";
    public const string FlightPlanningReadiness = "/api/planning/readiness";
    public const string GroundReadiness = "/api/ground/readiness";
    public const string MaintenanceReadiness = "/api/maintenance/readiness";
    public const string CrewSync = "/api/crew/sync-agent";
    public const string GeneralReadiness = "/api/ReadinessOrchestrator";
    
    // Operational Intelligence Endpoints
    public const string RootCauseAnalysis = "/api/intelligence/root-cause";
    public const string Explainability = "/api/intelligence/explain";
    public const string NextBestAction = "/api/intelligence/next-action";
    public const string ReadinessScore = "/api/intelligence/readiness-score";
    public const string DelayPrediction = "/api/intelligence/delay-prediction";
    public const string CascadingImpact = "/api/intelligence/cascading-impact";
    public const string ConfidenceScore = "/api/intelligence/confidence";
}
