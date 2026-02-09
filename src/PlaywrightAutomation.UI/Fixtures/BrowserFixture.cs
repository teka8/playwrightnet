using Microsoft.Playwright;
using PlaywrightAutomation.Core.Config;
using PlaywrightAutomation.Core.Logging;

namespace PlaywrightAutomation.UI.Fixtures;

/// <summary>
/// Provides browser instance management for UI tests.
/// Handles browser launch, context creation, and cleanup.
/// </summary>
public class BrowserFixture : IAsyncDisposable
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _context;
    private readonly TestSettings _settings;
    private readonly string _artifactsPath;

    /// <summary>
    /// Gets the current browser page.
    /// </summary>
    public IPage Page { get; private set; } = null!;

    public BrowserFixture()
    {
        _settings = ConfigurationProvider.Instance.TestSettings;
        _artifactsPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, 
            "test-artifacts",
            DateTime.Now.ToString("yyyy-MM-dd"));
        Directory.CreateDirectory(_artifactsPath);
    }

    /// <summary>
    /// Initializes the browser and creates a new page.
    /// </summary>
    /// <param name="browserType">The browser type to use (Chromium, Firefox, WebKit).</param>
    public async Task InitializeAsync(string? browserType = null)
    {
        var browser = browserType ?? _settings.Browser;
        Logger.Info("Initializing browser: {Browser}", browser);

        _playwright = await Playwright.CreateAsync();
        _browser = await LaunchBrowserAsync(browser);
        _context = await CreateContextAsync();
        Page = await _context.NewPageAsync();

        // Set default timeout
        Page.SetDefaultTimeout(_settings.Timeout);

        Logger.Info("Browser initialized successfully");
    }

    /// <summary>
    /// Creates a new browser context with video and tracing enabled.
    /// </summary>
    private async Task<IBrowserContext> CreateContextAsync()
    {
        var contextOptions = new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = _settings.ViewportWidth,
                Height = _settings.ViewportHeight
            },
            IgnoreHTTPSErrors = true
        };

        // Enable video recording if configured
        if (_settings.RecordVideo)
        {
            contextOptions.RecordVideoDir = Path.Combine(_artifactsPath, "videos");
            contextOptions.RecordVideoSize = new RecordVideoSize
            {
                Width = _settings.ViewportWidth,
                Height = _settings.ViewportHeight
            };
        }

        var context = await _browser!.NewContextAsync(contextOptions);

        // Enable tracing if configured
        if (_settings.EnableTracing)
        {
            await context.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
        }

        return context;
    }

    /// <summary>
    /// Launches the specified browser type.
    /// </summary>
    private async Task<IBrowser> LaunchBrowserAsync(string browserType)
    {
        var launchOptions = new BrowserTypeLaunchOptions
        {
            Headless = _settings.Headless,
            SlowMo = _settings.SlowMo
        };

        return browserType.ToLowerInvariant() switch
        {
            "firefox" => await _playwright!.Firefox.LaunchAsync(launchOptions),
            "webkit" => await _playwright!.Webkit.LaunchAsync(launchOptions),
            _ => await _playwright!.Chromium.LaunchAsync(launchOptions)
        };
    }

    /// <summary>
    /// Takes a screenshot and saves it to the artifacts directory.
    /// </summary>
    /// <param name="name">The screenshot name.</param>
    /// <returns>The path to the saved screenshot.</returns>
    public async Task<string> TakeScreenshotAsync(string name)
    {
        var screenshotPath = Path.Combine(_artifactsPath, "screenshots", $"{name}.png");
        Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);

        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = screenshotPath,
            FullPage = true
        });

        Logger.Info("Screenshot saved: {Path}", screenshotPath);
        return screenshotPath;
    }

    /// <summary>
    /// Saves the trace file for debugging.
    /// </summary>
    /// <param name="name">The trace file name.</param>
    /// <returns>The path to the saved trace file.</returns>
    public async Task<string> SaveTraceAsync(string name)
    {
        if (!_settings.EnableTracing || _context == null)
        {
            return string.Empty;
        }

        var tracePath = Path.Combine(_artifactsPath, "traces", $"{name}.zip");
        Directory.CreateDirectory(Path.GetDirectoryName(tracePath)!);

        await _context.Tracing.StopAsync(new TracingStopOptions
        {
            Path = tracePath
        });

        Logger.Info("Trace saved: {Path}", tracePath);
        return tracePath;
    }

    /// <summary>
    /// Creates a new page in the current context.
    /// </summary>
    public async Task<IPage> NewPageAsync()
    {
        return await _context!.NewPageAsync();
    }

    /// <summary>
    /// Closes the current page and creates a new one.
    /// </summary>
    public async Task ResetPageAsync()
    {
        await Page.CloseAsync();
        Page = await _context!.NewPageAsync();
    }

    /// <summary>
    /// Clears cookies and local storage for the current context.
    /// </summary>
    public async Task ClearSessionAsync()
    {
        await _context!.ClearCookiesAsync();
        await Page.EvaluateAsync("() => localStorage.clear()");
        await Page.EvaluateAsync("() => sessionStorage.clear()");
    }

    /// <summary>
    /// Disposes of all browser resources.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_context != null)
            {
                // Stop tracing if it was enabled
                if (_settings.EnableTracing)
                {
                    await _context.Tracing.StopAsync();
                }
                await _context.CloseAsync();
            }

            if (_browser != null)
            {
                await _browser.CloseAsync();
            }

            _playwright?.Dispose();

            Logger.Info("Browser resources disposed");
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "Error disposing browser resources");
        }
    }
}
