using Microsoft.Playwright;
using System.Net.Http;
using PlaywrightAutomation.API.Models;
using PlaywrightAutomation.Core.Config;
using PlaywrightAutomation.Core.Logging;
using System.Text.Json;

namespace PlaywrightAutomation.API.Auth;

/// <summary>
/// Handles authentication for API requests.
/// Supports Bearer token, OAuth2, and API key authentication.
/// </summary>
public class AuthHandler : IAsyncDisposable
{
    private readonly AuthSettings _settings;
    private readonly IAPIRequestContext _requestContext;
    private AuthResponse? _cachedAuth;
    private DateTime _tokenExpiry = DateTime.MinValue;

    public AuthHandler(IAPIRequestContext requestContext)
    {
        _requestContext = requestContext;
        _settings = ConfigurationProvider.Instance.AuthSettings;
    }

    /// <summary>
    /// Gets a valid access token, refreshing if necessary.
    /// </summary>
    /// <returns>The access token.</returns>
    public async Task<string> GetAccessTokenAsync()
    {
        // Return cached token if still valid
        if (_cachedAuth != null && DateTime.UtcNow < _tokenExpiry.AddMinutes(-5))
        {
            return _cachedAuth.AccessToken;
        }

        // If using API key, return it directly
        if (!string.IsNullOrEmpty(_settings.ApiKey))
        {
            return _settings.ApiKey;
        }

        // Authenticate using OAuth2 client credentials
        if (!string.IsNullOrEmpty(_settings.TokenEndpoint))
        {
            await AuthenticateWithOAuth2Async();
            return _cachedAuth!.AccessToken;
        }

        // Authenticate using username/password
        if (!string.IsNullOrEmpty(_settings.Username))
        {
            await AuthenticateWithCredentialsAsync();
            return _cachedAuth!.AccessToken;
        }

        throw new InvalidOperationException("No authentication method configured");
    }

    /// <summary>
    /// Gets the authorization header value.
    /// </summary>
    /// <returns>The header value (e.g., "Bearer xxx").</returns>
    public async Task<string> GetAuthorizationHeaderAsync()
    {
        var token = await GetAccessTokenAsync();
        
        // If using API key, it may have a different format
        if (!string.IsNullOrEmpty(_settings.ApiKey))
        {
            return $"ApiKey {token}";
        }

        return $"Bearer {token}";
    }

    /// <summary>
    /// Creates headers with authorization included.
    /// </summary>
    /// <param name="additionalHeaders">Optional additional headers.</param>
    /// <returns>Headers dictionary.</returns>
    public async Task<Dictionary<string, string>> GetAuthenticatedHeadersAsync(
        Dictionary<string, string>? additionalHeaders = null)
    {
        var headers = new Dictionary<string, string>
        {
            ["Authorization"] = await GetAuthorizationHeaderAsync(),
            ["Accept"] = "application/json"
        };

        if (additionalHeaders != null)
        {
            foreach (var header in additionalHeaders)
            {
                headers[header.Key] = header.Value;
            }
        }

        return headers;
    }



    private async Task AuthenticateWithOAuth2Async()
    {
        Logger.Info("Authenticating with OAuth2 client credentials");

        var formData = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _settings.ClientId,
            ["client_secret"] = _settings.ClientSecret
        };

        using var content = new FormUrlEncodedContent(formData);
        var formString = await content.ReadAsStringAsync();

        var response = await _requestContext.PostAsync(_settings.TokenEndpoint, new()
        {
            DataObject = formString,
            Headers = new Dictionary<string, string>
            {
                ["Content-Type"] = "application/x-www-form-urlencoded"
            }
        });


        if (!response.Ok)
        {
            var errorBody = await response.TextAsync();
            Logger.Error("OAuth2 authentication failed: {Error}", errorBody);
            throw new AuthenticationException($"OAuth2 authentication failed: {response.Status}");
        }

        var json = await response.JsonAsync();
        _cachedAuth = JsonSerializer.Deserialize<AuthResponse>(json.ToString()!, 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        _tokenExpiry = DateTime.UtcNow.AddSeconds(_cachedAuth!.ExpiresIn);
        Logger.Info("OAuth2 authentication successful, token expires at {Expiry}", _tokenExpiry);
    }

    /// <summary>
    /// Authenticates using username and password.
    /// </summary>
    private async Task AuthenticateWithCredentialsAsync()
    {
        Logger.Info("Authenticating with credentials for user: {Username}", _settings.Username);

        var baseUrl = ConfigurationProvider.Instance.TestSettings.ApiBaseUrl;
        var response = await _requestContext.PostAsync($"{baseUrl}/auth/login", new()
        {
            DataObject = new
            {
                username = _settings.Username,
                password = _settings.Password
            }
        });

        if (!response.Ok)
        {
            var errorBody = await response.TextAsync();
            Logger.Error("Credential authentication failed: {Error}", errorBody);
            throw new AuthenticationException($"Credential authentication failed: {response.Status}");
        }

        var json = await response.JsonAsync();
        _cachedAuth = JsonSerializer.Deserialize<AuthResponse>(json.ToString()!,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        _tokenExpiry = DateTime.UtcNow.AddSeconds(_cachedAuth!.ExpiresIn);
        Logger.Info("Credential authentication successful");
    }

    /// <summary>
    /// Clears the cached authentication token.
    /// </summary>
    public void ClearCache()
    {
        _cachedAuth = null;
        _tokenExpiry = DateTime.MinValue;
        Logger.Debug("Auth cache cleared");
    }

    public ValueTask DisposeAsync()
    {
        ClearCache();
        return ValueTask.CompletedTask;
    }
}

/// <summary>
/// Exception thrown when authentication fails.
/// </summary>
public class AuthenticationException : Exception
{
    public AuthenticationException(string message) : base(message) { }
    public AuthenticationException(string message, Exception innerException) 
        : base(message, innerException) { }
}
