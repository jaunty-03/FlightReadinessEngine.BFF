namespace FlightReadinessEngine.BFF.Models;

/// <summary>
/// Request models for Function App endpoints
/// </summary>
public class UnifiedTelemetryRequest
{
    public string FlightId { get; set; } = string.Empty;
}

public class FlightTelemetry
{
    public string FlightId { get; set; } = string.Empty;
    public double Score { get; set; }
    public string Issue { get; set; } = string.Empty;
}

public class MaintTelemetryRequest
{
    public string FlightId { get; set; } = string.Empty;
}

/// <summary>
/// Response models from Function App
/// </summary>
public class DomainReadinessResponse
{
    public string FlightId { get; set; } = string.Empty;
    public string AgentDomain { get; set; } = string.Empty;
    public string ClearanceStatus { get; set; } = string.Empty;
    public string DomainRiskSummary { get; set; } = string.Empty;
    public List<string> MitigationSteps { get; set; } = new();
}

public class MultipleDomainReadinessResponse
{
    public List<DomainReadinessResponse> Flights { get; set; } = new();
    public int TotalCount { get; set; }
}

public class MaintenanceReadinessResponse
{
    public string FlightId { get; set; } = string.Empty;
    public string ClearanceStatus { get; set; } = string.Empty;
    public string RiskAssessmentSummary { get; set; } = string.Empty;
    public List<string> MitigationSteps { get; set; } = new();
}

public class MasterFlightSupervisorResponse
{
    public string FlightId { get; set; } = string.Empty;
    public string FinalDispatchDecision { get; set; } = string.Empty;
    public string CriticalRiskSynthesis { get; set; } = string.Empty;
    public DomainClearanceChecklist DomainClearanceChecklist { get; set; } = new();
    public List<string> MasterActionItems { get; set; } = new();
}

public class DomainClearanceChecklist
{
    public string CrewClearance { get; set; } = string.Empty;
    public string FuelClearance { get; set; } = string.Empty;
    public string PlanningClearance { get; set; } = string.Empty;
    public string GroundClearance { get; set; } = string.Empty;
}

public class CrewSyncAgentResponse
{
    public string SystemStatus { get; set; } = string.Empty;
    public List<DomainReadinessResponse> UpdatedCrewAssessments { get; set; } = new();
}

/// <summary>
/// Operational Intelligence Response Models
/// </summary>
public class RootCauseAnalysisResponse
{
    public string FlightId { get; set; } = string.Empty;
    public string Issue { get; set; } = string.Empty;
    public string RootCause { get; set; } = string.Empty;
    public string SourceSystem { get; set; } = string.Empty;
    public DateTime LastUpdateTime { get; set; }
    public List<string> ContributingFactors { get; set; } = new();
}

public class ExplainabilityResponse
{
    public string FlightId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string FailedRule { get; set; } = string.Empty;
    public string SourceSystem { get; set; } = string.Empty;
    public DateTime LastUpdateTime { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public Dictionary<string, string> Details { get; set; } = new();
}

public class NextBestActionResponse
{
    public string FlightId { get; set; } = string.Empty;
    public string RecommendedAction { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string ContactDepartment { get; set; } = string.Empty;
    public List<string> ActionSteps { get; set; } = new();
    public int EstimatedResolutionTimeMinutes { get; set; }
}

public class ReadinessScoreResponse
{
    public string FlightId { get; set; } = string.Empty;
    public int OverallReadinessPercentage { get; set; }
    public Dictionary<string, DomainScore> DomainScores { get; set; } = new();
    public string OverallStatus { get; set; } = string.Empty;
}

public class DomainScore
{
    public string Domain { get; set; } = string.Empty;
    public bool IsReady { get; set; }
    public int ScorePercentage { get; set; }
    public string Status { get; set; } = string.Empty; // "?" or "?"
}

public class DelayPredictionResponse
{
    public string FlightId { get; set; } = string.Empty;
    public int ExpectedDelayMinutes { get; set; }
    public int ConfidencePercentage { get; set; }
    public string DelayReason { get; set; } = string.Empty;
    public List<string> ContributingFactors { get; set; } = new();
    public DateTime EstimatedDepartureTime { get; set; }
}

public class CascadingImpactResponse
{
    public string FlightId { get; set; } = string.Empty;
    public List<ImpactNode> ImpactChain { get; set; } = new();
    public int TotalFlightsImpacted { get; set; }
    public int TotalCrewMembersImpacted { get; set; }
    public int TotalGatesImpacted { get; set; }
}

public class ImpactNode
{
    public string Description { get; set; } = string.Empty;
    public string ImpactType { get; set; } = string.Empty;
    public int Level { get; set; }
    public List<string> AffectedResources { get; set; } = new();
}

public class ConfidenceScoreResponse
{
    public string FlightId { get; set; } = string.Empty;
    public int RecommendationConfidencePercentage { get; set; }
    public string ConfidenceLevel { get; set; } = string.Empty; // "High", "Medium", "Low"
    public Dictionary<string, int> DataQualityScores { get; set; } = new();
    public List<string> ConfidenceFactors { get; set; } = new();
}

