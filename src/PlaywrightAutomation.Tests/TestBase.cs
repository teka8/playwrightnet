using Allure.NUnit;
using Allure.NUnit.Attributes;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using PlaywrightAutomation.Core.Config;
using PlaywrightAutomation.Core.Logging;
using PlaywrightAutomation.UI.Fixtures;

namespace PlaywrightAutomation.Tests;

/// <summary>
/// Base class for all UI tests.
/// Provides browser initialization, cleanup, and failure handling.
/// </summary>
[AllureNUnit]
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public abstract class UITestBase
{
    protected BrowserFixture Browser { get; private set; } = null!;
    protected TestSettings Settings => ConfigurationProvider.Instance.TestSettings;

    /// <summary>
    /// Sets up the browser before each test.
    /// </summary>
    [SetUp]
    public async Task SetUpAsync()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        Logger.SetTestContext(testName);
        Logger.Info("Starting test: {TestName}", testName);

        Browser = new BrowserFixture();
        await Browser.InitializeAsync();
    }

    /// <summary>
    /// Cleans up after each test, capturing artifacts on failure.
    /// </summary>
    [TearDown]
    public async Task TearDownAsync()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;

        try
        {
            // Capture screenshot and trace on failure
            if (outcome == TestStatus.Failed)
            {
                Logger.Error("Test failed: {TestName}", testName);

                if (Settings.ScreenshotOnFailure)
                {
                    var screenshotPath = await Browser.TakeScreenshotAsync($"failure-{testName}");
                    TestContext.AddTestAttachment(screenshotPath, "Failure Screenshot");
                }

                if (Settings.EnableTracing)
                {
                    var tracePath = await Browser.SaveTraceAsync($"trace-{testName}");
                    if (!string.IsNullOrEmpty(tracePath))
                    {
                        TestContext.AddTestAttachment(tracePath, "Playwright Trace");
                    }
                }
            }
            else
            {
                Logger.Info("Test passed: {TestName}", testName);
            }
        }
        finally
        {
            await Browser.DisposeAsync();
            Logger.ClearTestContext();
        }
    }

    /// <summary>
    /// Creates a page object instance.
    /// </summary>
    /// <typeparam name="T">The page object type.</typeparam>
    /// <returns>The page object instance.</returns>
    protected T CreatePage<T>() where T : class
    {
        return (T)Activator.CreateInstance(typeof(T), Browser.Page)!;
    }
}

/// <summary>
/// Base class for all API tests.
/// Provides API client initialization and cleanup.
/// </summary>
[AllureNUnit]
[TestFixture]
[Parallelizable(ParallelScope.Self)]
public abstract class APITestBase
{
    protected PlaywrightAutomation.API.Clients.ApiClient ApiClient { get; private set; } = null!;
    protected TestSettings Settings => ConfigurationProvider.Instance.TestSettings;

    /// <summary>
    /// Sets up the API client before each test.
    /// </summary>
    [SetUp]
    public async Task SetUpAsync()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        Logger.SetTestContext(testName);
        Logger.Info("Starting API test: {TestName}", testName);

        ApiClient = await PlaywrightAutomation.API.Clients.ApiClient.CreateAsync();
    }

    /// <summary>
    /// Cleans up after each test.
    /// </summary>
    [TearDown]
    public async Task TearDownAsync()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;

        if (outcome == TestStatus.Failed)
        {
            Logger.Error("API test failed: {TestName}", testName);
        }
        else
        {
            Logger.Info("API test passed: {TestName}", testName);
        }

        await ApiClient.DisposeAsync();
        Logger.ClearTestContext();
    }
}
