using FlightReadinessEngine.BFF.Models;

namespace FlightReadinessEngine.BFF.Services;

/// <summary>
/// Orchestration service that coordinates intent classification, 
/// payload formation, and function invocation
/// </summary>
public interface IReadinessOrchestratorService
{
    Task<ReadinessQueryResponse> ProcessQueryAsync(string userQuery);
}

public class ReadinessOrchestratorService : IReadinessOrchestratorService
{
    private readonly IIntentClassifierService _intentClassifier;
    private readonly IFunctionAppClient _functionClient;
    private readonly ILogger<ReadinessOrchestratorService> _logger;

    public ReadinessOrchestratorService(
        IIntentClassifierService intentClassifier,
        IFunctionAppClient functionClient,
        ILogger<ReadinessOrchestratorService> logger)
    {
        _intentClassifier = intentClassifier;
        _functionClient = functionClient;
        _logger = logger;
    }

    public async Task<ReadinessQueryResponse> ProcessQueryAsync(string userQuery)
    {
        try
        {
            _logger.LogInformation("Processing user query: {Query}", userQuery);

            // Step 1: Classify intent and extract entities
            var classification = _intentClassifier.ClassifyIntent(userQuery);

            // Handle what-if scenarios (not supported by Function App)
            if (classification.Intent == IntentTypes.WhatIfScenario)
            {
                return new ReadinessQueryResponse
                {
                    Success = false,
                    Intent = IntentTypes.WhatIfScenario,
                    Query = userQuery,
                    ExtractedFlightIds = classification.FlightIds,
                    Error = new ErrorDetails
                    {
                        Code = "UNSUPPORTED_FEATURE",
                        Message = "What-if scenario analysis is not currently supported",
                        Detail = "To compare aircraft, query each flight separately: " +
                                "1) Check current flight readiness, " +
                                "2) Check substitute aircraft readiness, " +
                                "3) Compare the results manually."
                    }
                };
            }

            if (classification.Intent == IntentTypes.Unknown || string.IsNullOrEmpty(classification.TargetEndpoint))
            {
                return new ReadinessQueryResponse
                {
                    Success = false,
                    Intent = IntentTypes.Unknown,
                    Query = userQuery,
                    Error = new ErrorDetails
                    {
                        Code = "UNKNOWN_INTENT",
                        Message = "Could not understand the query. Please specify domain (crew, fuel, maintenance, etc.) or flight ID",
                        Detail = "Try queries like: 'Is flight AA-123 ready?', 'Check crew status for AI-101', 'Which aircraft have pending maintenance?'"
                    }
                };
            }

            // Step 2: Build appropriate payload based on intent
            var payload = BuildPayload(classification);

            // Step 3: Call the appropriate Function App endpoint
            object? functionResponse = await CallFunctionEndpointAsync(classification, payload);

            // Step 4: Format response for React frontend
            return new ReadinessQueryResponse
            {
                Success = true,
                Intent = classification.Intent,
                Query = userQuery,
                ExtractedFlightIds = classification.FlightIds,
                TargetEndpoint = classification.TargetEndpoint,
                Data = functionResponse,
                Timestamp = DateTime.UtcNow
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error calling Function App for query: {Query}", userQuery);
            return new ReadinessQueryResponse
            {
                Success = false,
                Intent = IntentTypes.Unknown,
                Query = userQuery,
                Error = new ErrorDetails
                {
                    Code = "FUNCTION_APP_ERROR",
                    Message = "Failed to call the Function App",
                    Detail = ex.Message
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error processing query: {Query}", userQuery);
            return new ReadinessQueryResponse
            {
                Success = false,
                Intent = IntentTypes.Unknown,
                Query = userQuery,
                Error = new ErrorDetails
                {
                    Code = "INTERNAL_ERROR",
                    Message = "An unexpected error occurred",
                    Detail = ex.Message
                }
            };
        }
    }

    private static object? BuildPayload(IntentClassificationResult classification)
    {
        // CrewSync doesn't require a payload
        if (classification.Intent == IntentTypes.CrewSync)
        {
            return null;
        }

        // Handle flight IDs: empty if no IDs (for "all flights" queries), comma-separated if multiple
        var flightIdString = classification.FlightIds.Any() 
            ? string.Join(",", classification.FlightIds) 
            : string.Empty; // Empty string triggers "all flights" query in Function App

        return classification.Intent switch
        {
            IntentTypes.MaintenanceReadiness => new MaintTelemetryRequest 
            { 
                FlightId = flightIdString 
            },
            IntentTypes.GeneralReadiness => new FlightTelemetry 
            { 
                FlightId = classification.FlightIds.FirstOrDefault() ?? string.Empty,
                Score = 0,
                Issue = string.Empty
            },
            // Operational Intelligence intents use UnifiedTelemetryRequest
            IntentTypes.RootCauseAnalysis or
            IntentTypes.Explainability or
            IntentTypes.NextBestAction or
            IntentTypes.ReadinessScore or
            IntentTypes.DelayPrediction or
            IntentTypes.CascadingImpact or
            IntentTypes.ConfidenceScore => new UnifiedTelemetryRequest 
            { 
                FlightId = flightIdString 
            },
            _ => new UnifiedTelemetryRequest 
            { 
                FlightId = flightIdString 
            }
        };
    }

    private async Task<object?> CallFunctionEndpointAsync(
        IntentClassificationResult classification, 
        object? payload)
    {
        return classification.Intent switch
        {
            IntentTypes.ComprehensiveReadiness => 
                await _functionClient.CallFunctionAsync<MasterFlightSupervisorResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.CrewReadiness => 
                await HandleDomainResponseAsync<DomainReadinessResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.FuelReadiness => 
                await HandleDomainResponseAsync<DomainReadinessResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.FlightPlanningReadiness => 
                await HandleDomainResponseAsync<DomainReadinessResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.GroundReadiness => 
                await HandleDomainResponseAsync<DomainReadinessResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.MaintenanceReadiness => 
                await HandleMaintenanceResponseAsync(classification.TargetEndpoint, payload),

            IntentTypes.CrewSync => 
                await _functionClient.CallFunctionAsync<CrewSyncAgentResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.GeneralReadiness => 
                await _functionClient.CallFunctionAsync<string>(
                    classification.TargetEndpoint, payload),

            // Operational Intelligence Intents
            IntentTypes.RootCauseAnalysis => 
                await _functionClient.CallFunctionAsync<RootCauseAnalysisResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.Explainability => 
                await _functionClient.CallFunctionAsync<ExplainabilityResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.NextBestAction => 
                await _functionClient.CallFunctionAsync<NextBestActionResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.ReadinessScore => 
                await _functionClient.CallFunctionAsync<ReadinessScoreResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.DelayPrediction => 
                await _functionClient.CallFunctionAsync<DelayPredictionResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.CascadingImpact => 
                await _functionClient.CallFunctionAsync<CascadingImpactResponse>(
                    classification.TargetEndpoint, payload),

            IntentTypes.ConfidenceScore => 
                await _functionClient.CallFunctionAsync<ConfidenceScoreResponse>(
                    classification.TargetEndpoint, payload),

            _ => throw new InvalidOperationException($"Unknown intent: {classification.Intent}")
        };
    }

    private async Task<object?> HandleDomainResponseAsync<T>(string endpoint, object? payload) where T : class
    {
        // Try to get single response first
        var singleResponse = await _functionClient.CallFunctionAsync<T>(endpoint, payload);
        if (singleResponse != null)
        {
            return singleResponse;
        }

        // If single response is null, try multiple response format
        var multiResponse = await _functionClient.CallFunctionAsync<MultipleDomainReadinessResponse>(
            endpoint, payload);
        return multiResponse;
    }

    private async Task<object?> HandleMaintenanceResponseAsync(string endpoint, object? payload)
    {
        // Try single response
        var singleResponse = await _functionClient.CallFunctionAsync<MaintenanceReadinessResponse>(
            endpoint, payload);
        if (singleResponse != null)
        {
            return singleResponse;
        }

        // Try array response for multiple flights
        var multiResponse = await _functionClient.CallFunctionAsync<List<MaintenanceReadinessResponse>>(
            endpoint, payload);
        return multiResponse;
    }
}
