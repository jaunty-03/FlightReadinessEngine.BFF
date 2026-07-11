using FlightReadinessEngine.BFF.Models;
using FlightReadinessEngine.BFF.Models.Dashboard;
using FlightReadinessEngine.BFF.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlightReadinessEngine.BFF.Controllers;

/// <summary>
/// Dashboard API Controller - Direct endpoints for dashboard data
/// Provides structured data for React dashboard cards
/// </summary>
[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IFunctionAppClient _functionClient;
    private readonly ILogger<DashboardController> _logger;

    public DashboardController(IFunctionAppClient functionClient, ILogger<DashboardController> logger)
    {
        _functionClient = functionClient;
        _logger = logger;
    }

    /// <summary>
    /// Get Maintenance Dashboard - Shows aircraft maintenance status
    /// </summary>
    [HttpGet("maintenance")]
    [ProducesResponseType(typeof(DashboardResponse<MaintenanceDashboardCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<MaintenanceDashboardCard>>> GetMaintenanceDashboard([FromQuery] DashboardFilter? filter)
    {
        try
        {
            _logger.LogInformation("Fetching maintenance dashboard with filter: {Filter}", filter?.TimeWindow);

            var payload = BuildPayload(filter);
            var functionResponse = await _functionClient.CallFunctionAsync<object>("/api/maintenance/readiness", payload);

            var dashboard = MapToMaintenanceDashboard(functionResponse, filter);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching maintenance dashboard");
            return StatusCode(500, CreateErrorResponse<MaintenanceDashboardCard>("FETCH_ERROR", "Failed to fetch maintenance dashboard", ex.Message));
        }
    }

    /// <summary>
    /// Get Crew Dashboard - Shows crew assignment and compliance status
    /// </summary>
    [HttpGet("crew")]
    [ProducesResponseType(typeof(DashboardResponse<CrewDashboardCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<CrewDashboardCard>>> GetCrewDashboard([FromQuery] DashboardFilter? filter)
    {
        try
        {
            _logger.LogInformation("Fetching crew dashboard");

            var payload = BuildPayload(filter);
            var functionResponse = await _functionClient.CallFunctionAsync<object>("/api/crew/readiness", payload);

            var dashboard = MapToCrewDashboard(functionResponse, filter);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching crew dashboard");
            return StatusCode(500, CreateErrorResponse<CrewDashboardCard>("FETCH_ERROR", "Failed to fetch crew dashboard", ex.Message));
        }
    }

    /// <summary>
    /// Get Flight Planning Dashboard - Shows flight plan status and weather
    /// </summary>
    [HttpGet("flightplan")]
    [ProducesResponseType(typeof(DashboardResponse<FlightPlanDashboardCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<FlightPlanDashboardCard>>> GetFlightPlanDashboard([FromQuery] DashboardFilter? filter)
    {
        try
        {
            _logger.LogInformation("Fetching flight plan dashboard");

            var payload = BuildPayload(filter);
            var functionResponse = await _functionClient.CallFunctionAsync<object>("/api/planning/readiness", payload);

            var dashboard = MapToFlightPlanDashboard(functionResponse, filter);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching flight plan dashboard");
            return StatusCode(500, CreateErrorResponse<FlightPlanDashboardCard>("FETCH_ERROR", "Failed to fetch flight plan dashboard", ex.Message));
        }
    }

    /// <summary>
    /// Get Ground Operations Dashboard - Shows ground ops and APU status
    /// </summary>
    [HttpGet("ground")]
    [ProducesResponseType(typeof(DashboardResponse<GroundDashboardCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<GroundDashboardCard>>> GetGroundDashboard([FromQuery] DashboardFilter? filter)
    {
        try
        {
            _logger.LogInformation("Fetching ground operations dashboard");

            var payload = BuildPayload(filter);
            var functionResponse = await _functionClient.CallFunctionAsync<object>("/api/ground/readiness", payload);

            var dashboard = MapToGroundDashboard(functionResponse, filter);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching ground dashboard");
            return StatusCode(500, CreateErrorResponse<GroundDashboardCard>("FETCH_ERROR", "Failed to fetch ground dashboard", ex.Message));
        }
    }

    /// <summary>
    /// Get Fuel Dashboard - Shows fuel status and tickets
    /// </summary>
    [HttpGet("fuel")]
    [ProducesResponseType(typeof(DashboardResponse<FuelDashboardCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<FuelDashboardCard>>> GetFuelDashboard([FromQuery] DashboardFilter? filter)
    {
        try
        {
            _logger.LogInformation("Fetching fuel dashboard");

            var payload = BuildPayload(filter);
            var functionResponse = await _functionClient.CallFunctionAsync<object>("/api/fuel/readiness", payload);

            var dashboard = MapToFuelDashboard(functionResponse, filter);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching fuel dashboard");
            return StatusCode(500, CreateErrorResponse<FuelDashboardCard>("FETCH_ERROR", "Failed to fetch fuel dashboard", ex.Message));
        }
    }

    /// <summary>
    /// Get Parts Dashboard - Shows parts availability and inventory
    /// </summary>
    [HttpGet("parts")]
    [ProducesResponseType(typeof(DashboardResponse<PartsDashboardCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<PartsDashboardCard>>> GetPartsDashboard([FromQuery] DashboardFilter? filter)
    {
        try
        {
            _logger.LogInformation("Fetching parts dashboard");

            // Note: Assuming parts data comes from maintenance endpoint
            var payload = BuildPayload(filter);
            var functionResponse = await _functionClient.CallFunctionAsync<object>("/api/maintenance/readiness", payload);

            var dashboard = MapToPartsDashboard(functionResponse, filter);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching parts dashboard");
            return StatusCode(500, CreateErrorResponse<PartsDashboardCard>("FETCH_ERROR", "Failed to fetch parts dashboard", ex.Message));
        }
    }

    /// <summary>
    /// Get Grounded Aircraft Dashboard - Shows all grounded aircraft
    /// </summary>
    [HttpGet("grounded")]
    [ProducesResponseType(typeof(DashboardResponse<GroundedAircraftCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<GroundedAircraftCard>>> GetGroundedAircraftDashboard()
    {
        try
        {
            _logger.LogInformation("Fetching grounded aircraft dashboard");

            // Query maintenance endpoint for grounded aircraft
            var payload = new { flightId = "" };
            var functionResponse = await _functionClient.CallFunctionAsync<object>("/api/maintenance/readiness", payload);

            var dashboard = MapToGroundedAircraftDashboard(functionResponse);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching grounded aircraft dashboard");
            return StatusCode(500, CreateErrorResponse<GroundedAircraftCard>("FETCH_ERROR", "Failed to fetch grounded aircraft dashboard", ex.Message));
        }
    }

    /// <summary>
    /// Get Quick View - Departures in next 2 hours
    /// </summary>
    [HttpGet("quick/departures-next-2-hours")]
    [ProducesResponseType(typeof(DashboardResponse<FlightReadinessCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<FlightReadinessCard>>> GetDeparturesNext2Hours()
    {
        var filter = new DashboardFilter { TimeWindow = "next_2_hours" };
        return await GetComprehensiveDashboard(filter);
    }

    /// <summary>
    /// Get Quick View - Not Ready Flights
    /// </summary>
    [HttpGet("quick/not-ready")]
    [ProducesResponseType(typeof(DashboardResponse<FlightReadinessCard>), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardResponse<FlightReadinessCard>>> GetNotReadyFlights()
    {
        var filter = new DashboardFilter { StatusFilter = "not_ready" };
        return await GetComprehensiveDashboard(filter);
    }

    // Helper methods
    private object BuildPayload(DashboardFilter? filter)
    {
        var flightId = filter?.FlightIds != null && filter.FlightIds.Any()
            ? string.Join(",", filter.FlightIds)
            : string.Empty;

        return new { flightId };
    }

    private async Task<ActionResult<DashboardResponse<FlightReadinessCard>>> GetComprehensiveDashboard(DashboardFilter filter)
    {
        try
        {
            var payload = BuildPayload(filter);
            var functionResponse = await _functionClient.CallFunctionAsync<object>("/api/flight/comprehensive-readiness", payload);

            var dashboard = MapToComprehensiveDashboard(functionResponse, filter);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching comprehensive dashboard");
            return StatusCode(500, CreateErrorResponse<FlightReadinessCard>("FETCH_ERROR", "Failed to fetch comprehensive dashboard", ex.Message));
        }
    }

    // Mapping methods (simplified - expand based on actual Function App response structure)
    private DashboardResponse<MaintenanceDashboardCard> MapToMaintenanceDashboard(object? response, DashboardFilter? filter)
    {
        // TODO: Map actual response to MaintenanceDashboardCard
        return new DashboardResponse<MaintenanceDashboardCard>
        {
            Success = true,
            DashboardType = DashboardTypes.Maintenance,
            Data = new List<MaintenanceDashboardCard>(),
            Metadata = new DashboardMetadata { TimeWindow = filter?.TimeWindow ?? "all" }
        };
    }

    private DashboardResponse<CrewDashboardCard> MapToCrewDashboard(object? response, DashboardFilter? filter)
    {
        return new DashboardResponse<CrewDashboardCard>
        {
            Success = true,
            DashboardType = DashboardTypes.Crew,
            Data = new List<CrewDashboardCard>(),
            Metadata = new DashboardMetadata { TimeWindow = filter?.TimeWindow ?? "all" }
        };
    }

    private DashboardResponse<FlightPlanDashboardCard> MapToFlightPlanDashboard(object? response, DashboardFilter? filter)
    {
        return new DashboardResponse<FlightPlanDashboardCard>
        {
            Success = true,
            DashboardType = DashboardTypes.FlightPlan,
            Data = new List<FlightPlanDashboardCard>(),
            Metadata = new DashboardMetadata { TimeWindow = filter?.TimeWindow ?? "all" }
        };
    }

    private DashboardResponse<GroundDashboardCard> MapToGroundDashboard(object? response, DashboardFilter? filter)
    {
        return new DashboardResponse<GroundDashboardCard>
        {
            Success = true,
            DashboardType = DashboardTypes.Ground,
            Data = new List<GroundDashboardCard>(),
            Metadata = new DashboardMetadata { TimeWindow = filter?.TimeWindow ?? "all" }
        };
    }

    private DashboardResponse<FuelDashboardCard> MapToFuelDashboard(object? response, DashboardFilter? filter)
    {
        return new DashboardResponse<FuelDashboardCard>
        {
            Success = true,
            DashboardType = "fuel",
            Data = new List<FuelDashboardCard>(),
            Metadata = new DashboardMetadata { TimeWindow = filter?.TimeWindow ?? "all" }
        };
    }

    private DashboardResponse<PartsDashboardCard> MapToPartsDashboard(object? response, DashboardFilter? filter)
    {
        return new DashboardResponse<PartsDashboardCard>
        {
            Success = true,
            DashboardType = DashboardTypes.Parts,
            Data = new List<PartsDashboardCard>(),
            Metadata = new DashboardMetadata { TimeWindow = filter?.TimeWindow ?? "all" }
        };
    }

    private DashboardResponse<GroundedAircraftCard> MapToGroundedAircraftDashboard(object? response)
    {
        return new DashboardResponse<GroundedAircraftCard>
        {
            Success = true,
            DashboardType = DashboardTypes.GroundedAircraft,
            Data = new List<GroundedAircraftCard>(),
            Metadata = new DashboardMetadata { TimeWindow = "all" }
        };
    }

    private DashboardResponse<FlightReadinessCard> MapToComprehensiveDashboard(object? response, DashboardFilter filter)
    {
        return new DashboardResponse<FlightReadinessCard>
        {
            Success = true,
            DashboardType = "comprehensive",
            Data = new List<FlightReadinessCard>(),
            Metadata = new DashboardMetadata { TimeWindow = filter.TimeWindow ?? "all" }
        };
    }

    private DashboardResponse<T> CreateErrorResponse<T>(string code, string message, string detail)
    {
        return new DashboardResponse<T>
        {
            Success = false,
            Error = new ErrorDetails { Code = code, Message = message, Detail = detail }
        };
    }
}
