using FlightReadinessEngine.BFF.Models;
using FlightReadinessEngine.BFF.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlightReadinessEngine.BFF.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReadinessController : ControllerBase
{
    private readonly IReadinessOrchestratorService _orchestrator;
    private readonly ILogger<ReadinessController> _logger;

    public ReadinessController(
        IReadinessOrchestratorService orchestrator,
        ILogger<ReadinessController> logger)
    {
        _orchestrator = orchestrator;
        _logger = logger;
    }

    /// <summary>
    /// Process a natural language query about flight readiness
    /// </summary>
    /// <param name="request">Query request containing userQuery field</param>
    /// <returns>Structured readiness response suitable for React frontend</returns>
    [HttpPost("query")]
    [ProducesResponseType(typeof(ReadinessQueryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ReadinessQueryResponse>> ProcessQuery([FromBody] QueryRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request?.UserQuery))
            {
                return BadRequest(new ErrorDetails
                {
                    Code = "INVALID_REQUEST",
                    Message = "userQuery field is required and cannot be empty",
                    Detail = "Please provide a query like: 'Is flight AA-123 ready?'"
                });
            }

            _logger.LogInformation("Received query request: {Query}", request.UserQuery);

            var response = await _orchestrator.ProcessQueryAsync(request.UserQuery);

            if (!response.Success)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in ReadinessController");
            return StatusCode(500, new ErrorDetails
            {
                Code = "INTERNAL_SERVER_ERROR",
                Message = "An unexpected error occurred while processing your request",
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<object> HealthCheck()
    {
        return Ok(new
        {
            status = "healthy",
            service = "Flight Readiness BFF API",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }

    /// <summary>
    /// Get supported query examples
    /// </summary>
    [HttpGet("examples")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<object> GetExamples()
    {
        return Ok(new
        {
            examples = new[]
            {
                new
                {
                    query = "Is flight AI-102 on tomorrow 10:00 AM departure ready?",
                    intent = "comprehensive_readiness",
                    description = "Check comprehensive readiness with date/time context",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Which aircraft have pending critical maintenance?",
                    intent = "maintenance_readiness",
                    description = "Broad query for all aircraft with maintenance issues",
                    hasFlightId = false,
                    broadQuery = true
                },
                new
                {
                    query = "Is the assigned crew for flight AI-102 compliant?",
                    intent = "crew_readiness",
                    description = "Check crew compliance for specific flight",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "What is the fuel plan vs uplift for flight AI-102?",
                    intent = "fuel_readiness",
                    description = "Check fuel status for specific flight",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Show all readiness blockers for today.",
                    intent = "maintenance_readiness",
                    description = "Broad query for all blocking issues",
                    hasFlightId = false,
                    broadQuery = true
                },
                new
                {
                    query = "What-if we change aircraft for flight AI-102?",
                    intent = "what_if_scenario",
                    description = "What-if scenario (not currently supported)",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Give me readiness summary for next 6 hours.",
                    intent = "maintenance_readiness",
                    description = "Broad summary query with time context",
                    hasFlightId = false,
                    broadQuery = true
                },
                new
                {
                    query = "Is flight AA-123 ready?",
                    intent = "comprehensive_readiness",
                    description = "Get comprehensive readiness status for a flight",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Check crew status for AI-101",
                    intent = "crew_readiness",
                    description = "Get crew-specific readiness information",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Fuel readiness for FL-456",
                    intent = "fuel_readiness",
                    description = "Check fuel status for a flight",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "What's the weather route for AA-789?",
                    intent = "flight_planning_readiness",
                    description = "Get flight planning and weather information",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Ground operations for UA-321",
                    intent = "ground_readiness",
                    description = "Check ground operations status",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Maintenance check for DL-555",
                    intent = "maintenance_readiness",
                    description = "Get maintenance status and risk assessment",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Compare readiness for AA-123, AI-456, FL-789",
                    intent = "comprehensive_readiness",
                    description = "Get readiness for multiple flights",
                    hasFlightId = true,
                    broadQuery = false
                },
                new
                {
                    query = "Sync crew updates",
                    intent = "crew_sync",
                    description = "Trigger autonomous crew change detection",
                    hasFlightId = false,
                    broadQuery = false
                }
            },
            supportedIntents = new[]
            {
                "comprehensive_readiness",
                "crew_readiness",
                "fuel_readiness",
                "flight_planning_readiness",
                "ground_readiness",
                "maintenance_readiness",
                "crew_sync",
                "what_if_scenario (not supported - returns error with guidance)"
            },
            queryPatterns = new
            {
                withFlightId = "Queries with specific flight IDs (e.g., 'Is flight AA-123 ready?')",
                withoutFlightId = "Broad queries for all flights (e.g., 'Which aircraft have pending maintenance?')",
                multipleFlights = "Queries with multiple flight IDs (e.g., 'Compare AA-123, AI-456')",
                withDateTime = "Queries with date/time context (e.g., 'tomorrow 10:00 AM', 'next 6 hours')",
                domainSpecific = "Queries targeting specific domains (crew, fuel, maintenance, planning, ground)"
            }
        });
    }
}
