using Microsoft.Playwright;
using PlaywrightAutomation.API.Auth;
using PlaywrightAutomation.API.Models;
using PlaywrightAutomation.Core.Config;
using PlaywrightAutomation.Core.Logging;
using System.Text.Json;

namespace PlaywrightAutomation.API.Clients;

/// <summary>
/// Base API client providing common HTTP operations using Playwright's APIRequestContext.
/// </summary>
public class ApiClient : IAsyncDisposable
{
    private readonly IPlaywright _playwright;
    private readonly IAPIRequestContext _requestContext;
    private readonly TestSettings _settings;
    private readonly AuthHandler _authHandler;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>
    /// Gets the base URL for API requests.
    /// </summary>
    public string BaseUrl => _settings.ApiBaseUrl;

    private ApiClient(
        IPlaywright playwright,
        IAPIRequestContext requestContext,
        TestSettings settings,
        AuthHandler authHandler)
    {
        _playwright = playwright;
        _requestContext = requestContext;
        _settings = settings;
        _authHandler = authHandler;
    }

    /// <summary>
    /// Creates a new API client instance.
    /// </summary>
    /// <param name="authenticate">Whether to include authentication headers.</param>
    public static async Task<ApiClient> CreateAsync(bool authenticate = true)
    {
        var settings = ConfigurationProvider.Instance.TestSettings;
        var playwright = await Playwright.CreateAsync();
        
        var requestContext = await playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = settings.ApiBaseUrl,
            ExtraHTTPHeaders = new Dictionary<string, string>
            {
                ["Accept"] = "application/json",
                ["Content-Type"] = "application/json"
            },
            IgnoreHTTPSErrors = true
        });

        var authHandler = new AuthHandler(requestContext);
        
        return new ApiClient(playwright, requestContext, settings, authHandler);
    }

    /// <summary>
    /// Sends a GET request.
    /// </summary>
    public async Task<ApiResponse<T>> GetAsync<T>(string endpoint, bool authenticate = true)
    {
        Logger.Info("GET {Endpoint}", endpoint);
        
        var headers = authenticate 
            ? await _authHandler.GetAuthenticatedHeadersAsync()
            : new Dictionary<string, string>();

        var response = await _requestContext.GetAsync(endpoint, new() { Headers = headers });
        return await ProcessResponseAsync<T>(response);
    }

    /// <summary>
    /// Sends a POST request.
    /// </summary>
    public async Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(
        string endpoint, 
        TRequest data, 
        bool authenticate = true)
    {
        Logger.Info("POST {Endpoint}", endpoint);
        
        var headers = authenticate 
            ? await _authHandler.GetAuthenticatedHeadersAsync()
            : new Dictionary<string, string>();

        var response = await _requestContext.PostAsync(endpoint, new() 
        { 
            DataObject = data,
            Headers = headers 
        });
        return await ProcessResponseAsync<TResponse>(response);
    }

    /// <summary>
    /// Sends a PUT request.
    /// </summary>
    public async Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(
        string endpoint, 
        TRequest data, 
        bool authenticate = true)
    {
        Logger.Info("PUT {Endpoint}", endpoint);
        
        var headers = authenticate 
            ? await _authHandler.GetAuthenticatedHeadersAsync()
            : new Dictionary<string, string>();

        var response = await _requestContext.PutAsync(endpoint, new() 
        { 
            DataObject = data,
            Headers = headers 
        });
        return await ProcessResponseAsync<TResponse>(response);
    }

    /// <summary>
    /// Sends a PATCH request.
    /// </summary>
    public async Task<ApiResponse<TResponse>> PatchAsync<TRequest, TResponse>(
        string endpoint, 
        TRequest data, 
        bool authenticate = true)
    {
        Logger.Info("PATCH {Endpoint}", endpoint);
        
        var headers = authenticate 
            ? await _authHandler.GetAuthenticatedHeadersAsync()
            : new Dictionary<string, string>();

        var response = await _requestContext.PatchAsync(endpoint, new() 
        { 
            DataObject = data,
            Headers = headers 
        });
        return await ProcessResponseAsync<TResponse>(response);
    }

    /// <summary>
    /// Sends a DELETE request.
    /// </summary>
    public async Task<ApiResponse<object>> DeleteAsync(string endpoint, bool authenticate = true)
    {
        Logger.Info("DELETE {Endpoint}", endpoint);
        
        var headers = authenticate 
            ? await _authHandler.GetAuthenticatedHeadersAsync()
            : new Dictionary<string, string>();

        var response = await _requestContext.DeleteAsync(endpoint, new() { Headers = headers });
        return await ProcessResponseAsync<object>(response);
    }

    /// <summary>
    /// Processes the API response and deserializes the body.
    /// </summary>
    private async Task<ApiResponse<T>> ProcessResponseAsync<T>(IAPIResponse response)
    {
        var result = new ApiResponse<T>
        {
            StatusCode = response.Status
        };

        var body = await response.TextAsync();
        Logger.Debug("Response: {StatusCode} - {Body}", response.Status, body.Truncate(500));

        if (response.Ok && !string.IsNullOrEmpty(body))
        {
            try
            {
                result.Data = JsonSerializer.Deserialize<T>(body, JsonOptions);
            }
            catch (JsonException ex)
            {
                Logger.Warn("Failed to deserialize response: {Error}", ex.Message);
            }
        }
        else if (!response.Ok)
        {
            result.ErrorMessage = body;
        }

        return result;
    }

    /// <summary>
    /// Gets the raw response without deserialization.
    /// </summary>
    public async Task<IAPIResponse> GetRawAsync(string endpoint, bool authenticate = true)
    {
        var headers = authenticate 
            ? await _authHandler.GetAuthenticatedHeadersAsync()
            : new Dictionary<string, string>();

        return await _requestContext.GetAsync(endpoint, new() { Headers = headers });
    }

    public async ValueTask DisposeAsync()
    {
        await _authHandler.DisposeAsync();
        await _requestContext.DisposeAsync();
        _playwright.Dispose();
    }
}

// Extension method for string truncation
internal static class StringExtensions
{
    public static string Truncate(this string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value;
        return value[..maxLength] + "...";
    }
}
