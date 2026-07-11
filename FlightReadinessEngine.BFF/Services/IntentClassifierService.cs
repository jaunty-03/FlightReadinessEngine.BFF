using FlightReadinessEngine.BFF.Models;
using System.Text.RegularExpressions;

namespace FlightReadinessEngine.BFF.Services;

/// <summary>
/// Intent classification service that analyzes natural language queries
/// and determines the appropriate Function App endpoint to call
/// </summary>
public interface IIntentClassifierService
{
    IntentClassificationResult ClassifyIntent(string userQuery);
}

public class IntentClassifierService : IIntentClassifierService
{
    private readonly ILogger<IntentClassifierService> _logger;

    // Flight ID pattern: matches formats like AA-123, AI-101, FL123, etc.
    private static readonly Regex FlightIdPattern = new(
        @"\b([A-Z]{2,3}[-\s]?\d{2,4})\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );

    // Date/Time patterns (for future use and context extraction)
    private static readonly Regex DateTimePattern = new(
        @"\b(tomorrow|today|tonight|next\s+\d+\s+hours?|in\s+\d+\s+hours?|\d{1,2}:\d{2}\s*(?:AM|PM)?)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );

    // Domain-specific keyword mappings (enhanced for broader coverage)
    private static readonly Dictionary<string, (string Intent, string Endpoint)> KeywordMappings = new()
    {
        // Operational Intelligence Keywords (checked first for priority)
        { "what happened", (IntentTypes.RootCauseAnalysis, FunctionEndpoints.RootCauseAnalysis) },
        { "root cause", (IntentTypes.RootCauseAnalysis, FunctionEndpoints.RootCauseAnalysis) },
        { "why did", (IntentTypes.RootCauseAnalysis, FunctionEndpoints.RootCauseAnalysis) },
        { "what caused", (IntentTypes.RootCauseAnalysis, FunctionEndpoints.RootCauseAnalysis) },
        
        { "why is", (IntentTypes.Explainability, FunctionEndpoints.Explainability) },
        { "why red", (IntentTypes.Explainability, FunctionEndpoints.Explainability) },
        { "why green", (IntentTypes.Explainability, FunctionEndpoints.Explainability) },
        { "why yellow", (IntentTypes.Explainability, FunctionEndpoints.Explainability) },
        { "explain", (IntentTypes.Explainability, FunctionEndpoints.Explainability) },
        { "failed rule", (IntentTypes.Explainability, FunctionEndpoints.Explainability) },
        
        { "what should", (IntentTypes.NextBestAction, FunctionEndpoints.NextBestAction) },
        { "next action", (IntentTypes.NextBestAction, FunctionEndpoints.NextBestAction) },
        { "what to do", (IntentTypes.NextBestAction, FunctionEndpoints.NextBestAction) },
        { "recommend", (IntentTypes.NextBestAction, FunctionEndpoints.NextBestAction) },
        { "next step", (IntentTypes.NextBestAction, FunctionEndpoints.NextBestAction) },
        
        { "readiness score", (IntentTypes.ReadinessScore, FunctionEndpoints.ReadinessScore) },
        { "how ready", (IntentTypes.ReadinessScore, FunctionEndpoints.ReadinessScore) },
        { "overall readiness", (IntentTypes.ReadinessScore, FunctionEndpoints.ReadinessScore) },
        { "score", (IntentTypes.ReadinessScore, FunctionEndpoints.ReadinessScore) },
        
        { "delay prediction", (IntentTypes.DelayPrediction, FunctionEndpoints.DelayPrediction) },
        { "will be delayed", (IntentTypes.DelayPrediction, FunctionEndpoints.DelayPrediction) },
        { "expected delay", (IntentTypes.DelayPrediction, FunctionEndpoints.DelayPrediction) },
        { "predict delay", (IntentTypes.DelayPrediction, FunctionEndpoints.DelayPrediction) },
        { "late departure", (IntentTypes.DelayPrediction, FunctionEndpoints.DelayPrediction) },
        
        { "cascading impact", (IntentTypes.CascadingImpact, FunctionEndpoints.CascadingImpact) },
        { "what else affected", (IntentTypes.CascadingImpact, FunctionEndpoints.CascadingImpact) },
        { "ripple effect", (IntentTypes.CascadingImpact, FunctionEndpoints.CascadingImpact) },
        { "downstream impact", (IntentTypes.CascadingImpact, FunctionEndpoints.CascadingImpact) },
        { "impact chain", (IntentTypes.CascadingImpact, FunctionEndpoints.CascadingImpact) },
        
        { "confidence score", (IntentTypes.ConfidenceScore, FunctionEndpoints.ConfidenceScore) },
        { "how confident", (IntentTypes.ConfidenceScore, FunctionEndpoints.ConfidenceScore) },
        { "confidence level", (IntentTypes.ConfidenceScore, FunctionEndpoints.ConfidenceScore) },
        
        // Crew-related keywords
        { "crew", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "pilot", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "captain", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "purser", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "rest hours", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "fatigue", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "compliant", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "compliance", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "assigned crew", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        { "crew roster", (IntentTypes.CrewReadiness, FunctionEndpoints.CrewReadiness) },
        
        // Fuel-related keywords
        { "fuel", (IntentTypes.FuelReadiness, FunctionEndpoints.FuelReadiness) },
        { "refuel", (IntentTypes.FuelReadiness, FunctionEndpoints.FuelReadiness) },
        { "gallons", (IntentTypes.FuelReadiness, FunctionEndpoints.FuelReadiness) },
        { "fuel plan", (IntentTypes.FuelReadiness, FunctionEndpoints.FuelReadiness) },
        { "uplift", (IntentTypes.FuelReadiness, FunctionEndpoints.FuelReadiness) },
        { "fuel vs", (IntentTypes.FuelReadiness, FunctionEndpoints.FuelReadiness) },
        
        // Flight planning keywords
        { "route", (IntentTypes.FlightPlanningReadiness, FunctionEndpoints.FlightPlanningReadiness) },
        { "weather", (IntentTypes.FlightPlanningReadiness, FunctionEndpoints.FlightPlanningReadiness) },
        { "atc", (IntentTypes.FlightPlanningReadiness, FunctionEndpoints.FlightPlanningReadiness) },
        { "clearance", (IntentTypes.FlightPlanningReadiness, FunctionEndpoints.FlightPlanningReadiness) },
        { "flight plan", (IntentTypes.FlightPlanningReadiness, FunctionEndpoints.FlightPlanningReadiness) },
        
        // Ground operations keywords
        { "ground", (IntentTypes.GroundReadiness, FunctionEndpoints.GroundReadiness) },
        { "baggage", (IntentTypes.GroundReadiness, FunctionEndpoints.GroundReadiness) },
        { "gate", (IntentTypes.GroundReadiness, FunctionEndpoints.GroundReadiness) },
        { "boarding", (IntentTypes.GroundReadiness, FunctionEndpoints.GroundReadiness) },
        
        // Maintenance keywords
        { "maintenance", (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness) },
        { "repair", (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness) },
        { "engine", (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness) },
        { "tire", (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness) },
        { "grounded", (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness) },
        { "critical maintenance", (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness) },
        { "pending maintenance", (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness) },
        { "aircraft maintenance", (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness) },
        
        // Crew sync keywords
        { "sync", (IntentTypes.CrewSync, FunctionEndpoints.CrewSync) },
        { "update crew", (IntentTypes.CrewSync, FunctionEndpoints.CrewSync) },
        { "crew changes", (IntentTypes.CrewSync, FunctionEndpoints.CrewSync) },
        
        // Comprehensive keywords
        { "comprehensive", (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness) },
        { "full readiness", (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness) },
        { "complete status", (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness) },
        { "all checks", (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness) },
        { "dispatch", (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness) },
        { "departure ready", (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness) },
        { "readiness summary", (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness) },
    };

    public IntentClassifierService(ILogger<IntentClassifierService> logger)
    {
        _logger = logger;
    }

    public IntentClassificationResult ClassifyIntent(string userQuery)
    {
        if (string.IsNullOrWhiteSpace(userQuery))
        {
            return new IntentClassificationResult
            {
                Intent = IntentTypes.Unknown,
                TargetEndpoint = string.Empty,
                Confidence = "Low"
            };
        }

        var normalizedQuery = userQuery.ToLowerInvariant();
        
        // Extract flight IDs
        var flightIds = ExtractFlightIds(userQuery);
        
        // Extract date/time context (for logging and future use)
        var dateTimeContext = ExtractDateTimeContext(userQuery);
        if (!string.IsNullOrEmpty(dateTimeContext))
        {
            _logger.LogInformation("Detected date/time context: {Context}", dateTimeContext);
        }
        
        _logger.LogInformation("Classifying query: '{Query}', Extracted flight IDs: {FlightIds}", 
            userQuery, string.Join(", ", flightIds));

        // Check for unsupported what-if scenarios
        if (IsWhatIfScenario(normalizedQuery))
        {
            return new IntentClassificationResult
            {
                Intent = IntentTypes.WhatIfScenario,
                FlightIds = flightIds,
                TargetEndpoint = string.Empty,
                Confidence = "High"
            };
        }

        // Classify intent based on keywords and patterns
        var (intent, endpoint) = ClassifyByKeywords(normalizedQuery, flightIds);

        // Determine confidence level
        var confidence = DetermineConfidence(intent, flightIds, normalizedQuery);

        return new IntentClassificationResult
        {
            Intent = intent,
            FlightIds = flightIds,
            TargetEndpoint = endpoint,
            Confidence = confidence
        };
    }

    private List<string> ExtractFlightIds(string query)
    {
        var matches = FlightIdPattern.Matches(query);
        var flightIds = new List<string>();

        foreach (Match match in matches)
        {
            // Normalize flight ID format (remove spaces, ensure hyphen)
            var rawFlightId = match.Groups[1].Value;
            var normalized = NormalizeFlightId(rawFlightId);
            if (!flightIds.Contains(normalized))
            {
                flightIds.Add(normalized);
            }
        }

        return flightIds;
    }

    private string NormalizeFlightId(string rawFlightId)
    {
        // Remove spaces and convert to uppercase
        var cleaned = rawFlightId.Replace(" ", "").ToUpperInvariant();
        
        // Ensure hyphen between airline code and number
        // Pattern: AA123 -> AA-123
        var match = Regex.Match(cleaned, @"^([A-Z]{2,3})(\d{2,4})$");
        if (match.Success)
        {
            return $"{match.Groups[1].Value}-{match.Groups[2].Value}";
        }
        
        return cleaned;
    }

    private string ExtractDateTimeContext(string query)
    {
        var matches = DateTimePattern.Matches(query);
        if (matches.Count > 0)
        {
            return string.Join(", ", matches.Select(m => m.Value));
        }
        return string.Empty;
    }

    private bool IsWhatIfScenario(string normalizedQuery)
    {
        string[] whatIfIndicators = 
        { 
            "what-if", "what if", "whatif", 
            "change aircraft", "substitute", "swap aircraft",
            "replace aircraft", "different aircraft"
        };
        
        return whatIfIndicators.Any(indicator => normalizedQuery.Contains(indicator));
    }

    private string DetermineConfidence(string intent, List<string> flightIds, string normalizedQuery)
    {
        // High confidence: Specific domain keyword + flight ID(s)
        if (intent != IntentTypes.Unknown && flightIds.Any())
        {
            return "High";
        }

        // High confidence: Broad query keywords without flight ID
        if (ContainsBroadQueryIndicators(normalizedQuery) && intent != IntentTypes.Unknown)
        {
            return "High";
        }

        // Medium confidence: Domain keyword but no flight ID
        if (intent != IntentTypes.Unknown && !flightIds.Any())
        {
            return "Medium";
        }

        // Low confidence: Unknown intent
        return "Low";
    }

    private bool ContainsBroadQueryIndicators(string normalizedQuery)
    {
        string[] broadIndicators = 
        { 
            "all", "any", "which", "show all", "list all", 
            "today", "blockers", "pending", "critical"
        };
        
        return broadIndicators.Any(indicator => normalizedQuery.Contains(indicator));
    }

    private (string Intent, string Endpoint) ClassifyByKeywords(string normalizedQuery, List<string> flightIds)
    {
        // Check for domain-specific keywords (prioritize longer phrases first)
        var sortedKeywords = KeywordMappings.OrderByDescending(kvp => kvp.Key.Length);
        
        foreach (var kvp in sortedKeywords)
        {
            if (normalizedQuery.Contains(kvp.Key))
            {
                _logger.LogInformation("Matched keyword '{Keyword}' -> Intent: {Intent}", 
                    kvp.Key, kvp.Value.Intent);
                return kvp.Value;
            }
        }

        // Check for broad query patterns without specific domain
        if (ContainsBroadQueryIndicators(normalizedQuery))
        {
            // "Show all readiness blockers" or "Which aircraft have pending..."
            if (normalizedQuery.Contains("blocker") || normalizedQuery.Contains("pending") || 
                normalizedQuery.Contains("critical") || normalizedQuery.Contains("which aircraft"))
            {
                _logger.LogInformation("Detected broad maintenance query");
                return (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness);
            }

            // "Readiness summary" or "summary for next X hours"
            if (normalizedQuery.Contains("summary"))
            {
                if (flightIds.Any())
                {
                    _logger.LogInformation("Detected specific flight summary - comprehensive readiness");
                    return (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness);
                }
                else
                {
                    // Broad summary - default to maintenance as it shows all issues
                    _logger.LogInformation("Detected broad summary query - maintenance readiness for all");
                    return (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness);
                }
            }
        }

        // Default classification based on query patterns
        if (ContainsReadinessQuery(normalizedQuery))
        {
            if (flightIds.Any())
            {
                // If asking about readiness with specific flight, use comprehensive
                if (ContainsComprehensiveIndicators(normalizedQuery))
                {
                    return (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness);
                }
                
                // Default to comprehensive for general readiness queries with flight ID
                return (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness);
            }
            else
            {
                // Broad readiness query without flight ID
                _logger.LogInformation("Broad readiness query detected - defaulting to maintenance");
                return (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness);
            }
        }

        // If specific flight IDs but no domain keywords, default to comprehensive
        if (flightIds.Any())
        {
            _logger.LogInformation("Flight IDs found without specific domain, defaulting to comprehensive readiness");
            return (IntentTypes.ComprehensiveReadiness, FunctionEndpoints.ComprehensiveReadiness);
        }

        // No flight ID and no specific keywords - default to maintenance readiness to show all aircraft
        _logger.LogInformation("No flight ID detected and no specific domain keywords - defaulting to maintenance readiness");
        return (IntentTypes.MaintenanceReadiness, FunctionEndpoints.MaintenanceReadiness);
    }

    private bool ContainsReadinessQuery(string normalizedQuery)
    {
        string[] readinessKeywords = { "ready", "readiness", "status", "check", "is", "are" };
        return readinessKeywords.Any(keyword => normalizedQuery.Contains(keyword));
    }

    private bool ContainsComprehensiveIndicators(string normalizedQuery)
    {
        string[] comprehensiveIndicators = 
        { 
            "overall", "complete", "full", "comprehensive", "all", 
            "entire", "total", "dispatch", "departure" 
        };
        return comprehensiveIndicators.Any(indicator => normalizedQuery.Contains(indicator));
    }
}
