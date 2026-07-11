namespace FlightReadinessEngine.BFF.Models.Agent;

/// <summary>
/// Agentic API request model
/// </summary>
public class AgentQueryRequest
{
    public string UserQuery { get; set; } = string.Empty;
    public string? Context { get; set; }
    public Dictionary<string, string>? Metadata { get; set; }
}

/// <summary>
/// Agentic API response model
/// </summary>
public class AgentQueryResponse
{
    public bool Success { get; set; }
    public string Query { get; set; } = string.Empty;
    public string Intent { get; set; } = string.Empty;
    public string Agent { get; set; } = string.Empty;
    public List<string> ExtractedEntities { get; set; } = new();
    public AgentAnalysis Analysis { get; set; } = new();
    public List<ActionRecommendation> Recommendations { get; set; } = new();
    public ErrorDetails? Error { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Agent analysis result
/// </summary>
public class AgentAnalysis
{
    public string Summary { get; set; } = string.Empty;
    public object? Data { get; set; }
    public Dictionary<string, object> Insights { get; set; } = new();
    public List<string> AffectedFlights { get; set; } = new();
    public string Confidence { get; set; } = string.Empty;
    public string Explainability { get; set; } = string.Empty;
}

/// <summary>
/// Action recommendation from agent
/// </summary>
public class ActionRecommendation
{
    public string Priority { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public Dictionary<string, string> Context { get; set; } = new();
}

/// <summary>
/// Agent types matching dashboard domains
/// </summary>
public static class AgentTypes
{
    public const string MaintenanceAgent = "maintenance_agent";
    public const string PartsAgent = "parts_agent";
    public const string FlightPlanAgent = "flight_plan_agent";
    public const string CrewAgent = "crew_agent";
    public const string GroundAgent = "ground_agent";
    public const string GroundedAircraftAgent = "grounded_aircraft_agent";
    public const string ComprehensiveAgent = "comprehensive_agent";
    public const string UnknownAgent = "unknown_agent";
}

/// <summary>
/// Enhanced intent classification for agents
/// </summary>
public class AgentIntent
{
    public string AgentType { get; set; } = string.Empty;
    public string IntentCategory { get; set; } = string.Empty;
    public List<ExtractedEntity> Entities { get; set; } = new();
    public string QueryType { get; set; } = string.Empty; // "specific", "broad", "analytical", "what-if"
    public string Confidence { get; set; } = string.Empty;
    public Dictionary<string, double> AgentScores { get; set; } = new();
}

/// <summary>
/// Extracted entity from query
/// </summary>
public class ExtractedEntity
{
    public string Type { get; set; } = string.Empty; // "flight_id", "aircraft_id", "time", "status", etc.
    public string Value { get; set; } = string.Empty;
    public double Confidence { get; set; }
}
