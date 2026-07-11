using FlightReadinessEngine.BFF.Models;
using System.Text;
using System.Text.Json;

namespace FlightReadinessEngine.BFF.Services;

/// <summary>
/// HTTP client service for calling Function App endpoints
/// </summary>
public interface IFunctionAppClient
{
    Task<T?> CallFunctionAsync<T>(string endpoint, object? requestPayload = null) where T : class;
}

public class FunctionAppClient : IFunctionAppClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<FunctionAppClient> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public FunctionAppClient(HttpClient httpClient, ILogger<FunctionAppClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<T?> CallFunctionAsync<T>(string endpoint, object? requestPayload = null) where T : class
    {
        var startTime = DateTime.UtcNow;
        try
        {
            _logger.LogInformation("Calling Function App endpoint: {Endpoint}", endpoint);

            HttpResponseMessage response;

            if (requestPayload != null)
            {
                var jsonPayload = JsonSerializer.Serialize(requestPayload, JsonOptions);
                _logger.LogDebug("Request payload: {Payload}", jsonPayload);

                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                response = await _httpClient.PostAsync(endpoint, content);
            }
            else
            {
                // For endpoints that don't require payload (like crew sync agent)
                response = await _httpClient.PostAsync(endpoint, null);
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var duration = DateTime.UtcNow - startTime;
            
            _logger.LogInformation("Function App response received in {Duration}ms for {Endpoint}",
                duration.TotalMilliseconds, endpoint);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Function App returned error. Status: {StatusCode}, Response: {Response}",
                    response.StatusCode, responseContent);
                throw new HttpRequestException(
                    $"Function App returned {response.StatusCode}: {responseContent}");
            }

            _logger.LogDebug("Function App response: {Response}", responseContent);

            // For plain text responses (ReadinessOrchestrator)
            if (typeof(T) == typeof(string))
            {
                return responseContent as T;
            }

            // For JSON responses
            var result = JsonSerializer.Deserialize<T>(responseContent, JsonOptions);
            return result;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            var duration = DateTime.UtcNow - startTime;
            _logger.LogError(ex, "Timeout calling Function App endpoint: {Endpoint} after {Duration}ms",
                endpoint, duration.TotalMilliseconds);
            throw new HttpRequestException(
                $"Request to {endpoint} timed out after {duration.TotalSeconds:F1} seconds. " +
                $"The Function App may be processing a complex query or experiencing high load.", ex);
        }
        catch (TaskCanceledException ex)
        {
            var duration = DateTime.UtcNow - startTime;
            _logger.LogError(ex, "Request canceled for Function App endpoint: {Endpoint} after {Duration}ms",
                endpoint, duration.TotalMilliseconds);
            throw new HttpRequestException(
                $"Request to {endpoint} was canceled after {duration.TotalSeconds:F1} seconds.", ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error calling Function App endpoint: {Endpoint}", endpoint);
            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error for endpoint: {Endpoint}", endpoint);
            throw new HttpRequestException(
                $"Failed to parse response from {endpoint}. The Function App may have returned invalid JSON.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling Function App endpoint: {Endpoint}", endpoint);
            throw;
        }
    }
}
