namespace PlaywrightAutomation.Core.Config;

/// <summary>
/// Strongly-typed configuration model for test settings.
/// Loaded from appsettings.json and environment-specific overrides.
/// </summary>
public class TestSettings
{
    /// <summary>
    /// Base URL for UI tests.
    /// </summary>
    public string BaseUrl { get; set; } = "https://localhost:5001";

    /// <summary>
    /// Base URL for API tests.
    /// </summary>
    public string ApiBaseUrl { get; set; } = "https://api.localhost:5001";

    /// <summary>
    /// Browser to use for UI tests: Chromium, Firefox, or Webkit.
    /// </summary>
    public string Browser { get; set; } = "Chromium";

    /// <summary>
    /// Run browser in headless mode.
    /// </summary>
    public bool Headless { get; set; } = true;

    /// <summary>
    /// Default timeout in milliseconds for Playwright operations.
    /// </summary>
    public int Timeout { get; set; } = 30000;

    /// <summary>
    /// Number of retry attempts for flaky tests.
    /// </summary>
    public int RetryCount { get; set; } = 2;

    /// <summary>
    /// Enable video recording for tests.
    /// </summary>
    public bool RecordVideo { get; set; } = true;

    /// <summary>
    /// Enable screenshot capture on failure.
    /// </summary>
    public bool ScreenshotOnFailure { get; set; } = true;

    /// <summary>
    /// Enable tracing for detailed debugging.
    /// </summary>
    public bool EnableTracing { get; set; } = true;

    /// <summary>
    /// Slow motion delay in milliseconds (useful for debugging).
    /// </summary>
    public int SlowMo { get; set; } = 0;

    /// <summary>
    /// Viewport width for browser.
    /// </summary>
    public int ViewportWidth { get; set; } = 1920;

    /// <summary>
    /// Viewport height for browser.
    /// </summary>
    public int ViewportHeight { get; set; } = 1080;
}

/// <summary>
/// Authentication settings for API tests.
/// </summary>
public class AuthSettings
{
    /// <summary>
    /// OAuth2/OpenID Connect token endpoint URL.
    /// </summary>
    public string TokenEndpoint { get; set; } = string.Empty;

    /// <summary>
    /// Client ID for OAuth2 authentication.
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Client secret (should be loaded from environment variable in production).
    /// </summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// API key for simple token-based authentication.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// Username for basic/form authentication.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Password (should be loaded from environment variable in production).
    /// </summary>
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Root configuration object containing all settings.
/// </summary>
public class AppSettings
{
    public TestSettings TestSettings { get; set; } = new();
    public AuthSettings AuthSettings { get; set; } = new();
}
