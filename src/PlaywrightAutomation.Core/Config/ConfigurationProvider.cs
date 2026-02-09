using Microsoft.Extensions.Configuration;

namespace PlaywrightAutomation.Core.Config;

/// <summary>
/// Singleton configuration provider for loading and accessing test settings.
/// Supports environment-specific overrides and environment variable substitution.
/// </summary>
public sealed class ConfigurationProvider
{
    private static readonly Lazy<ConfigurationProvider> _instance = 
        new(() => new ConfigurationProvider());

    private readonly IConfiguration _configuration;
    private readonly AppSettings _appSettings;

    /// <summary>
    /// Gets the singleton instance of the configuration provider.
    /// </summary>
    public static ConfigurationProvider Instance => _instance.Value;

    /// <summary>
    /// Gets the test settings.
    /// </summary>
    public TestSettings TestSettings => _appSettings.TestSettings;

    /// <summary>
    /// Gets the authentication settings.
    /// </summary>
    public AuthSettings AuthSettings => _appSettings.AuthSettings;

    /// <summary>
    /// Gets the current environment name (Development, Staging, Production, etc.).
    /// </summary>
    public string EnvironmentName { get; }

    private ConfigurationProvider()
    {
        // Determine the environment from DOTNET_ENVIRONMENT or ASPNETCORE_ENVIRONMENT
        EnvironmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Development";

        // Build configuration from multiple sources
        var basePath = GetConfigurationBasePath();

        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{EnvironmentName}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables("PLAYWRIGHT_"); // Prefix for environment variable overrides

        _configuration = builder.Build();

        // Bind to strongly-typed settings
        _appSettings = new AppSettings();
        _configuration.Bind(_appSettings);
        
        // Override secrets from environment variables
        LoadSecretsFromEnvironment();
    }

    /// <summary>
    /// Gets a configuration value by key.
    /// </summary>
    /// <param name="key">The configuration key (e.g., "TestSettings:BaseUrl").</param>
    /// <returns>The configuration value, or null if not found.</returns>
    public string? GetValue(string key) => _configuration[key];

    /// <summary>
    /// Gets a configuration section.
    /// </summary>
    /// <param name="sectionName">The section name.</param>
    /// <returns>The configuration section.</returns>
    public IConfigurationSection GetSection(string sectionName) 
        => _configuration.GetSection(sectionName);

    /// <summary>
    /// Binds a configuration section to a strongly-typed object.
    /// </summary>
    /// <typeparam name="T">The type to bind to.</typeparam>
    /// <param name="sectionName">The section name.</param>
    /// <returns>The bound object.</returns>
    public T? GetSettings<T>(string sectionName) where T : class, new()
    {
        var settings = new T();
        _configuration.GetSection(sectionName).Bind(settings);
        return settings;
    }

    private static string GetConfigurationBasePath()
    {
        // First try the current directory
        var currentDir = Directory.GetCurrentDirectory();
        if (File.Exists(Path.Combine(currentDir, "appsettings.json")))
        {
            return currentDir;
        }

        // Then try the base directory (for test runner scenarios)
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        if (File.Exists(Path.Combine(baseDir, "appsettings.json")))
        {
            return baseDir;
        }

        // Fall back to current directory
        return currentDir;
    }

    private void LoadSecretsFromEnvironment()
    {
        // Override sensitive values from environment variables
        // This follows the 12-factor app methodology for secrets management
        
        var clientSecret = Environment.GetEnvironmentVariable("PLAYWRIGHT_AUTH_CLIENT_SECRET");
        if (!string.IsNullOrEmpty(clientSecret))
        {
            _appSettings.AuthSettings.ClientSecret = clientSecret;
        }

        var apiKey = Environment.GetEnvironmentVariable("PLAYWRIGHT_AUTH_API_KEY");
        if (!string.IsNullOrEmpty(apiKey))
        {
            _appSettings.AuthSettings.ApiKey = apiKey;
        }

        var password = Environment.GetEnvironmentVariable("PLAYWRIGHT_AUTH_PASSWORD");
        if (!string.IsNullOrEmpty(password))
        {
            _appSettings.AuthSettings.Password = password;
        }
    }
}
