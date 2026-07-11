using FlightReadinessEngine.BFF.Models.Agent;
using System.Text.RegularExpressions;

namespace FlightReadinessEngine.BFF.Services.Agent;

/// <summary>
/// Enhanced dynamic intent classifier for agent-based routing
/// </summary>
public interface IAgentIntentClassifier
{
    AgentIntent ClassifyIntent(string userQuery);
}

public class AgentIntentClassifier : IAgentIntentClassifier
{
    private readonly ILogger<AgentIntentClassifier> _logger;

    // Entity extraction patterns
    private static readonly Regex FlightIdPattern = new(@"\b([A-Z]{2,3}[-\s]?\d{2,4})\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex AircraftIdPattern = new(@"\b(aircraft|plane|tail)\s+([A-Z0-9-]+)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex TimePattern = new(@"\b(tomorrow|today|tonight|next\s+\d+\s+hours?|in\s+\d+\s+hours?|\d{1,2}:\d{2}\s*(?:AM|PM)?)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex StatusPattern = new(@"\b(ready|not\s+ready|grounded|delayed|critical|blocked?)\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // Dynamic agent keyword mappings with confidence scores
    private static readonly Dictionary<string, (string Agent, double Weight)> AgentKeywords = new()
    {
        // Maintenance Agent Keywords (highest specificity first)
        ["critical maintenance"] = (AgentTypes.MaintenanceAgent, 1.0),
        ["pending maintenance"] = (AgentTypes.MaintenanceAgent, 1.0),
        ["maintenance status"] = (AgentTypes.MaintenanceAgent, 0.95),
        ["out of service"] = (AgentTypes.MaintenanceAgent, 1.0),
        ["grounded"] = (AgentTypes.GroundedAircraftAgent, 0.95),
        ["maintenance"] = (AgentTypes.MaintenanceAgent, 0.85),
        ["engine"] = (AgentTypes.MaintenanceAgent, 0.8),
        ["tire"] = (AgentTypes.MaintenanceAgent, 0.8),
        ["repair"] = (AgentTypes.MaintenanceAgent, 0.85),
        ["inspection"] = (AgentTypes.MaintenanceAgent, 0.8),
        ["apu over"] = (AgentTypes.GroundAgent, 0.9),
        ["apu overrun"] = (AgentTypes.GroundAgent, 0.95),

        // Parts Agent Keywords
        ["parts"] = (AgentTypes.PartsAgent, 0.9),
        ["spare parts"] = (AgentTypes.PartsAgent, 1.0),
        ["inventory"] = (AgentTypes.PartsAgent, 0.85),
        ["part number"] = (AgentTypes.PartsAgent, 0.95),
        ["missing parts"] = (AgentTypes.PartsAgent, 1.0),
        ["parts availability"] = (AgentTypes.PartsAgent, 1.0),

        // Flight Plan Agent Keywords
        ["flight plan"] = (AgentTypes.FlightPlanAgent, 1.0),
        ["flight planning"] = (AgentTypes.FlightPlanAgent, 1.0),
        ["not filed"] = (AgentTypes.FlightPlanAgent, 0.95),
        ["weather"] = (AgentTypes.FlightPlanAgent, 0.85),
        ["route"] = (AgentTypes.FlightPlanAgent, 0.8),
        ["atc"] = (AgentTypes.FlightPlanAgent, 0.85),
        ["clearance"] = (AgentTypes.FlightPlanAgent, 0.75),
        ["flight path"] = (AgentTypes.FlightPlanAgent, 0.9),

        // Crew Agent Keywords
        ["crew"] = (AgentTypes.CrewAgent, 0.9),
        ["pilot"] = (AgentTypes.CrewAgent, 0.85),
        ["captain"] = (AgentTypes.CrewAgent, 0.85),
        ["purser"] = (AgentTypes.CrewAgent, 0.85),
        ["assigned crew"] = (AgentTypes.CrewAgent, 0.95),
        ["crew not assigned"] = (AgentTypes.CrewAgent, 1.0),
        ["crew unavailable"] = (AgentTypes.CrewAgent, 1.0),
        ["rest hours"] = (AgentTypes.CrewAgent, 0.95),
        ["fatigue"] = (AgentTypes.CrewAgent, 0.9),
        ["compliant"] = (AgentTypes.CrewAgent, 0.85),
        ["compliance"] = (AgentTypes.CrewAgent, 0.85),

        // Ground Operations Agent Keywords
        ["ground"] = (AgentTypes.GroundAgent, 0.85),
        ["ground operations"] = (AgentTypes.GroundAgent, 0.95),
        ["ground power"] = (AgentTypes.GroundAgent, 0.95),
        ["baggage"] = (AgentTypes.GroundAgent, 0.9),
        ["gate"] = (AgentTypes.GroundAgent, 0.8),
        ["boarding"] = (AgentTypes.GroundAgent, 0.85),
        ["pushback"] = (AgentTypes.GroundAgent, 0.9),
        ["turnaround"] = (AgentTypes.GroundAgent, 0.85),
        ["checkpoint"] = (AgentTypes.GroundAgent, 0.8),

        // Fuel Keywords (can map to Flight Plan Agent)
        ["fuel"] = (AgentTypes.FlightPlanAgent, 0.85),
        ["fuel ticket"] = (AgentTypes.FlightPlanAgent, 0.95),
        ["fuel planning"] = (AgentTypes.FlightPlanAgent, 0.9),
        ["refuel"] = (AgentTypes.FlightPlanAgent, 0.85),
        ["uplift"] = (AgentTypes.FlightPlanAgent, 0.85),

        // Grounded Aircraft Agent Keywords
        ["grounded aircraft"] = (AgentTypes.GroundedAircraftAgent, 1.0),
        ["aircraft grounded"] = (AgentTypes.GroundedAircraftAgent, 1.0),
        ["clearance required"] = (AgentTypes.GroundedAircraftAgent, 0.9),

        // Comprehensive/General Keywords
        ["readiness"] = (AgentTypes.ComprehensiveAgent, 0.7),
        ["ready"] = (AgentTypes.ComprehensiveAgent, 0.65),
        ["comprehensive"] = (AgentTypes.ComprehensiveAgent, 1.0),
        ["overall"] = (AgentTypes.ComprehensiveAgent, 0.8),
        ["all systems"] = (AgentTypes.ComprehensiveAgent, 0.9),
    };

    // Query intent patterns for classification
    private static readonly Dictionary<string, string> IntentPatterns = new()
    {
        ["why|cause|reason|root"] = "root_cause_analysis",
        ["explain|explainability|details"] = "explainability",
        ["what should|recommend|suggest|action"] = "next_best_action",
        ["score|rating|assessment"] = "readiness_score",
        ["delay|late|behind"] = "delay_prediction",
        ["impact|affect|consequence"] = "cascading_impact",
        ["which|show|list|all"] = "broad_query",
        ["is|are|can|will"] = "specific_query",
        ["what-?if|change|substitute|swap"] = "what_if_scenario",
    };

    public AgentIntentClassifier(ILogger<AgentIntentClassifier> logger)
    {
        _logger = logger;
    }

    public AgentIntent ClassifyIntent(string userQuery)
    {
        if (string.IsNullOrWhiteSpace(userQuery))
        {
            return new AgentIntent
            {
                AgentType = AgentTypes.UnknownAgent,
                IntentCategory = "unknown",
                Confidence = "Low"
            };
        }

        var normalizedQuery = userQuery.ToLowerInvariant();
        
        // Extract entities
        var entities = ExtractEntities(userQuery);
        
        // Classify query type
        var queryType = ClassifyQueryType(normalizedQuery);
        
        // Determine intent category
        var intentCategory = DetermineIntentCategory(normalizedQuery);
        
        // Calculate agent scores using weighted keyword matching
        var agentScores = CalculateAgentScores(normalizedQuery);
        
        // Select best agent
        var bestAgent = SelectBestAgent(agentScores, entities, queryType);
        
        // Determine confidence
        var confidence = DetermineConfidence(agentScores, bestAgent, entities);

        _logger.LogInformation(
            "Classified query: '{Query}' -> Agent: {Agent}, Intent: {Intent}, Confidence: {Confidence}, Entities: {EntityCount}",
            userQuery, bestAgent, intentCategory, confidence, entities.Count);

        return new AgentIntent
        {
            AgentType = bestAgent,
            IntentCategory = intentCategory,
            Entities = entities,
            QueryType = queryType,
            Confidence = confidence,
            AgentScores = agentScores
        };
    }

    private List<ExtractedEntity> ExtractEntities(string query)
    {
        var entities = new List<ExtractedEntity>();

        // Extract flight IDs
        var flightMatches = FlightIdPattern.Matches(query);
        foreach (Match match in flightMatches)
        {
            entities.Add(new ExtractedEntity
            {
                Type = "flight_id",
                Value = NormalizeFlightId(match.Groups[1].Value),
                Confidence = 0.95
            });
        }

        // Extract aircraft IDs
        var aircraftMatches = AircraftIdPattern.Matches(query);
        foreach (Match match in aircraftMatches)
        {
            entities.Add(new ExtractedEntity
            {
                Type = "aircraft_id",
                Value = match.Groups[2].Value.ToUpperInvariant(),
                Confidence = 0.9
            });
        }

        // Extract time references
        var timeMatches = TimePattern.Matches(query);
        foreach (Match match in timeMatches)
        {
            entities.Add(new ExtractedEntity
            {
                Type = "time",
                Value = match.Value,
                Confidence = 0.85
            });
        }

        // Extract status references
        var statusMatches = StatusPattern.Matches(query);
        foreach (Match match in statusMatches)
        {
            entities.Add(new ExtractedEntity
            {
                Type = "status",
                Value = match.Value.ToLowerInvariant(),
                Confidence = 0.8
            });
        }

        return entities;
    }

    private Dictionary<string, double> CalculateAgentScores(string normalizedQuery)
    {
        var scores = new Dictionary<string, double>
        {
            [AgentTypes.MaintenanceAgent] = 0.0,
            [AgentTypes.PartsAgent] = 0.0,
            [AgentTypes.FlightPlanAgent] = 0.0,
            [AgentTypes.CrewAgent] = 0.0,
            [AgentTypes.GroundAgent] = 0.0,
            [AgentTypes.GroundedAircraftAgent] = 0.0,
            [AgentTypes.ComprehensiveAgent] = 0.0
        };

        // Sort keywords by length (longer phrases first for more specific matching)
        var sortedKeywords = AgentKeywords.OrderByDescending(kv => kv.Key.Length);

        foreach (var (keyword, (agent, weight)) in sortedKeywords)
        {
            if (normalizedQuery.Contains(keyword))
            {
                scores[agent] += weight;
                _logger.LogDebug("Matched keyword '{Keyword}' for agent {Agent} with weight {Weight}", 
                    keyword, agent, weight);
            }
        }

        return scores;
    }

    private string SelectBestAgent(Dictionary<string, double> scores, List<ExtractedEntity> entities, string queryType)
    {
        // Get max score
        var maxScore = scores.Values.Max();
        
        // If no keywords matched, use context-based selection
        if (maxScore == 0.0)
        {
            return SelectAgentByContext(entities, queryType);
        }

        // Return agent with highest score
        var bestAgent = scores.First(kvp => kvp.Value == maxScore).Key;

        // Handle ties by checking entity context
        var tiedAgents = scores.Where(kvp => kvp.Value == maxScore).Select(kvp => kvp.Key).ToList();
        if (tiedAgents.Count > 1)
        {
            return ResolveAgentTie(tiedAgents, entities, queryType);
        }

        return bestAgent;
    }

    private string SelectAgentByContext(List<ExtractedEntity> entities, string queryType)
    {
        // If flight/aircraft ID exists, default to comprehensive
        if (entities.Any(e => e.Type == "flight_id" || e.Type == "aircraft_id"))
        {
            return AgentTypes.ComprehensiveAgent;
        }

        // For broad queries, default to maintenance (shows most issues)
        if (queryType == "broad_query")
        {
            return AgentTypes.MaintenanceAgent;
        }

        return AgentTypes.UnknownAgent;
    }

    private string ResolveAgentTie(List<string> tiedAgents, List<ExtractedEntity> entities, string queryType)
    {
        // Grounded aircraft takes precedence
        if (tiedAgents.Contains(AgentTypes.GroundedAircraftAgent))
            return AgentTypes.GroundedAircraftAgent;

        // Maintenance for "grounded" without "aircraft"
        if (tiedAgents.Contains(AgentTypes.MaintenanceAgent))
            return AgentTypes.MaintenanceAgent;

        // Default to first tied agent
        return tiedAgents.First();
    }

    private string ClassifyQueryType(string normalizedQuery)
    {
        foreach (var (pattern, type) in IntentPatterns)
        {
            if (Regex.IsMatch(normalizedQuery, pattern, RegexOptions.IgnoreCase))
            {
                return type;
            }
        }

        return "general_query";
    }

    private string DetermineIntentCategory(string normalizedQuery)
    {
        foreach (var (pattern, category) in IntentPatterns)
        {
            if (Regex.IsMatch(normalizedQuery, pattern, RegexOptions.IgnoreCase))
            {
                return category;
            }
        }

        return "readiness_check";
    }

    private string DetermineConfidence(Dictionary<string, double> scores, string selectedAgent, List<ExtractedEntity> entities)
    {
        var maxScore = scores[selectedAgent];

        // High confidence: strong keyword match + entities
        if (maxScore >= 0.9 && entities.Any())
            return "High";

        // High confidence: very strong keyword match
        if (maxScore >= 1.0)
            return "High";

        // Medium-High confidence: good keyword match
        if (maxScore >= 0.8)
            return "Medium-High";

        // Medium confidence: some keyword match
        if (maxScore >= 0.5)
            return "Medium";

        // Low confidence: weak or no match
        return "Low";
    }

    private string NormalizeFlightId(string rawFlightId)
    {
        var cleaned = rawFlightId.Replace(" ", "").ToUpperInvariant();
        var match = Regex.Match(cleaned, @"^([A-Z]{2,3})(\d{2,4})$");
        
        if (match.Success)
        {
            return $"{match.Groups[1].Value}-{match.Groups[2].Value}";
        }
        
        return cleaned;
    }
}
