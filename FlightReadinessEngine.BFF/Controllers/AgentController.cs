using FlightReadinessEngine.BFF.Models;
using FlightReadinessEngine.BFF.Models.Agent;
using FlightReadinessEngine.BFF.Services;
using FlightReadinessEngine.BFF.Services.Agent;
using Microsoft.AspNetCore.Mvc;

namespace FlightReadinessEngine.BFF.Controllers;

/// <summary>
/// Agent API Controller - Agentic query processing with AI
/// Handles natural language queries and routes to appropriate agents
/// </summary>
[ApiController]
[Route("api/agent")]
public class AgentController : ControllerBase
{
    private readonly IAgentIntentClassifier _intentClassifier;
    private readonly IFunctionAppClient _functionClient;
    private readonly ILogger<AgentController> _logger;

    public AgentController(
        IAgentIntentClassifier intentClassifier,
        IFunctionAppClient functionClient,
        ILogger<AgentController> logger)
    {
        _intentClassifier = intentClassifier;
        _functionClient = functionClient;
        _logger = logger;
    }

    /// <summary>
    /// Process natural language query with AI agents
    /// </summary>
    [HttpPost("query")]
    [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AgentQueryResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AgentQueryResponse>> ProcessQuery([FromBody] AgentQueryRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.UserQuery))
            {
                return BadRequest(CreateErrorResponse(
                    request.UserQuery,
                    "INVALID_REQUEST",
                    "userQuery field is required and cannot be empty",
                    "Please provide a query about flight readiness, crew, maintenance, etc."));
            }

            _logger.LogInformation("Processing agent query: {Query}", request.UserQuery);

            // Step 1: Classify intent and determine agent
            var intent = _intentClassifier.ClassifyIntent(request.UserQuery);

            // Step 2: Route to appropriate agent
            var response = await RouteToAgent(intent, request.UserQuery);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing agent query: {Query}", request.UserQuery);
            return StatusCode(500, CreateErrorResponse(
                request.UserQuery,
                "INTERNAL_ERROR",
                "An unexpected error occurred while processing your query",
                ex.Message));
        }
    }

    /// <summary>
    /// Get agent capabilities and supported query types
    /// </summary>
    [HttpGet("capabilities")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<object> GetCapabilities()
    {
        return Ok(new
        {
            agents = new[]
            {
                new
                {
                    name = AgentTypes.MaintenanceAgent,
                    description = "Analyzes aircraft maintenance status, critical issues, and grounding requirements",
                    capabilities = new[] { "maintenance_status", "critical_issues", "grounding_analysis", "repair_tracking" },
                    sampleQueries = new[]
                    {
                        "Which aircraft have pending critical maintenance?",
                        "Is the engine status OK for flight AI-102?",
                        "Show all maintenance blockers for today"
                    }
                },
                new
                {
                    name = AgentTypes.CrewAgent,
                    description = "Analyzes crew assignment, compliance, and rest hours",
                    capabilities = new[] { "crew_assignment", "rest_hours", "compliance_check", "crew_availability" },
                    sampleQueries = new[]
                    {
                        "Is the assigned crew for flight AI-102 compliant?",
                        "Which flights have crew issues?",
                        "Check pilot rest hours for AA-123"
                    }
                },
                new
                {
                    name = AgentTypes.FlightPlanAgent,
                    description = "Analyzes flight plans, weather, fuel, and ATC clearance",
                    capabilities = new[] { "flight_plan_status", "weather_analysis", "fuel_planning", "atc_clearance" },
                    sampleQueries = new[]
                    {
                        "What is the fuel plan vs uplift for flight AI-102?",
                        "Is the flight plan filed for AA-123?",
                        "Check weather conditions for FL-456"
                    }
                },
                new
                {
                    name = AgentTypes.GroundAgent,
                    description = "Analyzes ground operations, APU status, and gate connections",
                    capabilities = new[] { "ground_operations", "apu_monitoring", "baggage_status", "gate_readiness" },
                    sampleQueries = new[]
                    {
                        "Is APU overrun for any flights?",
                        "Check baggage loading status for AI-102",
                        "Which flights need ground power?"
                    }
                },
                new
                {
                    name = AgentTypes.PartsAgent,
                    description = "Analyzes parts availability and inventory status",
                    capabilities = new[] { "parts_availability", "inventory_status", "missing_parts", "parts_tracking" },
                    sampleQueries = new[]
                    {
                        "Are all required parts available for flight AI-102?",
                        "Which aircraft have missing parts?",
                        "Show parts inventory status"
                    }
                },
                new
                {
                    name = AgentTypes.GroundedAircraftAgent,
                    description = "Analyzes grounded aircraft and clearance requirements",
                    capabilities = new[] { "grounded_status", "clearance_tracking", "grounding_reasons", "affected_flights" },
                    sampleQueries = new[]
                    {
                        "Which aircraft are currently grounded?",
                        "Why is aircraft N12345 grounded?",
                        "What clearance is required for grounded flights?"
                    }
                },
                new
                {
                    name = AgentTypes.ComprehensiveAgent,
                    description = "Provides comprehensive readiness analysis across all domains",
                    capabilities = new[] { "comprehensive_readiness", "cross_domain_analysis", "dispatch_decision", "action_items" },
                    sampleQueries = new[]
                    {
                        "Is flight AI-102 ready for departure?",
                        "Give me readiness summary for next 6 hours",
                        "Show overall status for AA-123"
                    }
                }
            },
            queryTypes = new[]
            {
                "specific_query - Query about specific flight/aircraft",
                "broad_query - Query about all flights or multiple aircraft",
                "root_cause_analysis - Why/cause/reason questions",
                "explainability - Explain/details requests",
                "next_best_action - Action recommendations",
                "what_if_scenario - Hypothetical scenarios"
            },
            supportedEntities = new[]
            {
                "flight_id - Flight identifiers (e.g., AI-102, AA-123)",
                "aircraft_id - Aircraft identifiers",
                "time - Time references (tomorrow, next 2 hours, etc.)",
                "status - Status keywords (ready, grounded, delayed, etc.)"
            }
        });
    }

    /// <summary>
    /// Get sample queries for testing
    /// </summary>
    [HttpGet("samples")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<object> GetSampleQueries()
    {
        return Ok(new
        {
            categories = new[]
            {
                new
                {
                    category = "Maintenance Queries",
                    samples = new[]
                    {
                        "Which aircraft have pending critical maintenance?",
                        "Is the engine status OK for flight AI-102?",
                        "Show all maintenance blockers for today",
                        "Why is aircraft N12345 out of service?"
                    }
                },
                new
                {
                    category = "Crew Queries",
                    samples = new[]
                    {
                        "Is the assigned crew for flight AI-102 compliant?",
                        "Which flights have crew not assigned?",
                        "Check pilot rest hours for AA-123",
                        "Are all crew members available for tomorrow's flights?"
                    }
                },
                new
                {
                    category = "Flight Planning Queries",
                    samples = new[]
                    {
                        "What is the fuel plan vs uplift for flight AI-102?",
                        "Is the flight plan filed for AA-123?",
                        "Are there any fuel ticket issues?",
                        "Check weather conditions for next 2 hours"
                    }
                },
                new
                {
                    category = "Ground Operations Queries",
                    samples = new[]
                    {
                        "Is APU overrun for any flights?",
                        "Which flights require ground power?",
                        "Check baggage loading status for AI-102",
                        "Are all ground checkpoints complete?"
                    }
                },
                new
                {
                    category = "Comprehensive Queries",
                    samples = new[]
                    {
                        "Is flight AI-102 on tomorrow 10:00 AM departure ready?",
                        "Show all readiness blockers for today",
                        "Give me readiness summary for next 6 hours",
                        "Which flights are not ready in next 2 hours?"
                    }
                }
            }
        });
    }

    // Private helper methods
    private async Task<AgentQueryResponse> RouteToAgent(AgentIntent intent, string userQuery)
    {
        // Map agent type to Function App endpoint
        var endpoint = MapAgentToEndpoint(intent.AgentType);
        
        if (string.IsNullOrEmpty(endpoint))
        {
            return CreateErrorResponse(
                userQuery,
                "UNKNOWN_AGENT",
                "Could not determine appropriate agent for this query",
                $"Detected agent: {intent.AgentType}, Confidence: {intent.Confidence}");
        }

        // Build payload from extracted entities
        var payload = BuildPayloadFromIntent(intent);

        // Call Function App
        var functionResponse = await _functionClient.CallFunctionAsync<object>(endpoint, payload);

        // Build agent response
        return BuildAgentResponse(userQuery, intent, functionResponse);
    }

    private string MapAgentToEndpoint(string agentType)
    {
        return agentType switch
        {
            AgentTypes.MaintenanceAgent => FunctionEndpoints.MaintenanceReadiness,
            AgentTypes.CrewAgent => FunctionEndpoints.CrewReadiness,
            AgentTypes.FlightPlanAgent => FunctionEndpoints.FlightPlanningReadiness,
            AgentTypes.GroundAgent => FunctionEndpoints.GroundReadiness,
            AgentTypes.PartsAgent => FunctionEndpoints.MaintenanceReadiness, // Parts data from maintenance
            AgentTypes.GroundedAircraftAgent => FunctionEndpoints.MaintenanceReadiness,
            AgentTypes.ComprehensiveAgent => FunctionEndpoints.ComprehensiveReadiness,
            _ => string.Empty
        };
    }

    private object BuildPayloadFromIntent(AgentIntent intent)
    {
        var flightIds = intent.Entities
            .Where(e => e.Type == "flight_id")
            .Select(e => e.Value)
            .ToList();

        var flightIdString = flightIds.Any() ? string.Join(",", flightIds) : string.Empty;

        return new { flightId = flightIdString };
    }

    private AgentQueryResponse BuildAgentResponse(string userQuery, AgentIntent intent, object? functionResponse)
    {
        return new AgentQueryResponse
        {
            Success = true,
            Query = userQuery,
            Intent = intent.IntentCategory,
            Agent = intent.AgentType,
            ExtractedEntities = intent.Entities.Select(e => e.Value).ToList(),
            Analysis = new AgentAnalysis
            {
                Summary = $"Analysis completed by {intent.AgentType}",
                Data = functionResponse,
                Confidence = intent.Confidence,
                Explainability = $"Query classified as {intent.IntentCategory} with {intent.Confidence} confidence"
            },
            Recommendations = new List<ActionRecommendation>(),
            Timestamp = DateTime.UtcNow
        };
    }

    private AgentQueryResponse CreateErrorResponse(string query, string code, string message, string detail)
    {
        return new AgentQueryResponse
        {
            Success = false,
            Query = query,
            Error = new ErrorDetails
            {
                Code = code,
                Message = message,
                Detail = detail
            }
        };
    }
}
