namespace FlightReadinessEngine.BFF.Models.Dashboard;

/// <summary>
/// Base dashboard response for all dashboard types
/// </summary>
public class DashboardResponse<T>
{
    public bool Success { get; set; }
    public string DashboardType { get; set; } = string.Empty;
    public List<T> Data { get; set; } = new();
    public DashboardMetadata Metadata { get; set; } = new();
    public ErrorDetails? Error { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class DashboardMetadata
{
    public int TotalCount { get; set; }
    public int ReadyCount { get; set; }
    public int NotReadyCount { get; set; }
    public int CriticalCount { get; set; }
    public string TimeWindow { get; set; } = string.Empty;
}

/// <summary>
/// Flight readiness card - common structure for all dashboard items
/// </summary>
public class FlightReadinessCard
{
    public string FlightId { get; set; } = string.Empty;
    public string AircraftId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // GREEN, RED, YELLOW
    public string StatusReason { get; set; } = string.Empty;
    public DateTime? ScheduledDeparture { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public Dictionary<string, string> DomainStatuses { get; set; } = new();
    public List<ActionItem> ActionItems { get; set; } = new();
    public DateTime LastUpdated { get; set; }
}

public class ActionItem
{
    public string Priority { get; set; } = string.Empty; // CRITICAL, HIGH, MEDIUM, LOW
    public string Area { get; set; } = string.Empty; // Crew, Maintenance, Fuel, etc.
    public string Issue { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string SourceSystem { get; set; } = string.Empty;
}

/// <summary>
/// Maintenance Dashboard Card
/// </summary>
public class MaintenanceDashboardCard : FlightReadinessCard
{
    public string MaintenanceStatus { get; set; } = string.Empty;
    public double MaintenanceScore { get; set; }
    public int DaysUntilMaintenance { get; set; }
    public string NextCheckType { get; set; } = string.Empty;
    public double TireWearPercent { get; set; }
    public string EngineStatus { get; set; } = string.Empty;
    public List<string> CriticalIssues { get; set; } = new();
    public bool IsGrounded { get; set; }
}

/// <summary>
/// Crew Dashboard Card
/// </summary>
public class CrewDashboardCard : FlightReadinessCard
{
    public string CrewStatus { get; set; } = string.Empty;
    public string CaptainName { get; set; } = string.Empty;
    public double CaptainRestHours { get; set; }
    public string PurserStatus { get; set; } = string.Empty;
    public int TotalCrewCount { get; set; }
    public int AssignedCrewCount { get; set; }
    public bool IsCompliant { get; set; }
    public List<string> CrewIssues { get; set; } = new();
}

/// <summary>
/// Fuel Dashboard Card
/// </summary>
public class FuelDashboardCard : FlightReadinessCard
{
    public string FuelStatus { get; set; } = string.Empty;
    public double FuelPlannedGallons { get; set; }
    public double FuelActualGallons { get; set; }
    public string FuelProvider { get; set; } = string.Empty;
    public string FuelTicketStatus { get; set; } = string.Empty;
    public bool IsFuelTicketMissing { get; set; }
    public double FuelVariancePercent { get; set; }
}

/// <summary>
/// Flight Planning Dashboard Card
/// </summary>
public class FlightPlanDashboardCard : FlightReadinessCard
{
    public string FlightPlanStatus { get; set; } = string.Empty;
    public bool IsFlightPlanFiled { get; set; }
    public double WeatherRiskIndex { get; set; }
    public string RoutePath { get; set; } = string.Empty;
    public string AtcClearanceStatus { get; set; } = string.Empty;
    public List<string> WeatherConcerns { get; set; } = new();
}

/// <summary>
/// Ground Operations Dashboard Card
/// </summary>
public class GroundDashboardCard : FlightReadinessCard
{
    public string GroundStatus { get; set; } = string.Empty;
    public double BaggageLoadingPercent { get; set; }
    public string GateConnection { get; set; } = string.Empty;
    public string ApuStatus { get; set; } = string.Empty;
    public bool IsApuOverrun { get; set; }
    public bool RequiresGroundPower { get; set; }
    public List<string> GroundCheckpoints { get; set; } = new();
}

/// <summary>
/// Parts/Inventory Dashboard Card
/// </summary>
public class PartsDashboardCard : FlightReadinessCard
{
    public string PartsStatus { get; set; } = string.Empty;
    public List<RequiredPart> RequiredParts { get; set; } = new();
    public List<RequiredPart> MissingParts { get; set; } = new();
    public int PartsReadyCount { get; set; }
    public int PartsPendingCount { get; set; }
}

public class RequiredPart
{
    public string PartNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Location { get; set; } = string.Empty;
}

/// <summary>
/// Grounded Aircraft Dashboard Card
/// </summary>
public class GroundedAircraftCard
{
    public string AircraftId { get; set; } = string.Empty;
    public string GroundedReason { get; set; } = string.Empty;
    public DateTime GroundedSince { get; set; }
    public string GroundedBy { get; set; } = string.Empty;
    public string ClearanceRequired { get; set; } = string.Empty;
    public List<string> BlockingIssues { get; set; } = new();
    public DateTime? EstimatedClearanceDate { get; set; }
    public List<string> AffectedFlights { get; set; } = new();
}

/// <summary>
/// Dashboard filter options
/// </summary>
public class DashboardFilter
{
    public string? TimeWindow { get; set; } // "next_2_hours", "next_6_hours", "today", "tomorrow"
    public string? StatusFilter { get; set; } // "not_ready", "ready", "critical"
    public string? AreaFilter { get; set; } // "crew", "maintenance", "fuel", etc.
    public List<string>? FlightIds { get; set; }
    public List<string>? AircraftIds { get; set; }
}

/// <summary>
/// Dashboard types enum
/// </summary>
public static class DashboardTypes
{
    public const string Maintenance = "maintenance";
    public const string Parts = "parts";
    public const string FlightPlan = "flight_plan";
    public const string Crew = "crew";
    public const string Ground = "ground";
    public const string GroundedAircraft = "grounded_aircraft";
}
