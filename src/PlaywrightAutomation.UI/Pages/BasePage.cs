using Microsoft.Playwright;
using PlaywrightAutomation.Core.Config;
using PlaywrightAutomation.Core.Logging;

namespace PlaywrightAutomation.UI.Pages;

/// <summary>
/// Base class for all page objects.
/// Provides common functionality for page interactions, waits, and screenshots.
/// </summary>
public abstract class BasePage
{
    protected readonly IPage Page;
    protected readonly TestSettings Settings;

    /// <summary>
    /// Gets the page URL path relative to the base URL.
    /// Override in derived classes to specify the page path.
    /// </summary>
    protected virtual string PagePath => "/";

    /// <summary>
    /// Gets the full URL of the page.
    /// </summary>
    public string FullUrl => $"{Settings.BaseUrl.TrimEnd('/')}{PagePath}";

    protected BasePage(IPage page)
    {
        Page = page;
        Settings = ConfigurationProvider.Instance.TestSettings;
    }

    /// <summary>
    /// Navigates to the page.
    /// </summary>
    /// <param name="waitUntil">The navigation wait condition.</param>
    public virtual async Task NavigateAsync(WaitUntilState waitUntil = WaitUntilState.NetworkIdle)
    {
        Logger.Info("Navigating to {Url}", FullUrl);
        await Page.GotoAsync(FullUrl, new PageGotoOptions 
        { 
            WaitUntil = waitUntil,
            Timeout = Settings.Timeout
        });
    }

    /// <summary>
    /// Waits for the page to be fully loaded.
    /// Override this method to specify custom wait conditions for specific pages.
    /// </summary>
    public virtual async Task WaitForPageLoadAsync()
    {
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Gets a locator for an element by test ID (data-testid attribute).
    /// This is the recommended locator strategy for stability.
    /// </summary>
    /// <param name="testId">The test ID value.</param>
    /// <returns>The locator.</returns>
    protected ILocator GetByTestId(string testId) => Page.GetByTestId(testId);

    /// <summary>
    /// Gets a locator for an element by ARIA role.
    /// </summary>
    /// <param name="role">The ARIA role.</param>
    /// <param name="options">Optional locator options.</param>
    /// <returns>The locator.</returns>
    protected ILocator GetByRole(AriaRole role, PageGetByRoleOptions? options = null) 
        => Page.GetByRole(role, options);

    /// <summary>
    /// Gets a locator for an element by label text.
    /// </summary>
    /// <param name="text">The label text.</param>
    /// <returns>The locator.</returns>
    protected ILocator GetByLabel(string text) => Page.GetByLabel(text);

    /// <summary>
    /// Gets a locator for an element by placeholder text.
    /// </summary>
    /// <param name="text">The placeholder text.</param>
    /// <returns>The locator.</returns>
    protected ILocator GetByPlaceholder(string text) => Page.GetByPlaceholder(text);

    /// <summary>
    /// Gets a locator for an element by text content.
    /// </summary>
    /// <param name="text">The text content.</param>
    /// <returns>The locator.</returns>
    protected ILocator GetByText(string text) => Page.GetByText(text);

    /// <summary>
    /// Gets a locator for an element by CSS selector.
    /// Use this as a last resort when semantic locators are not available.
    /// </summary>
    /// <param name="selector">The CSS selector.</param>
    /// <returns>The locator.</returns>
    protected ILocator Locator(string selector) => Page.Locator(selector);

    /// <summary>
    /// Takes a screenshot of the current page state.
    /// </summary>
    /// <param name="name">The screenshot file name (without extension).</param>
    /// <param name="fullPage">Whether to capture the full scrollable page.</param>
    /// <returns>The screenshot bytes.</returns>
    public async Task<byte[]> TakeScreenshotAsync(string name, bool fullPage = false)
    {
        var screenshotDir = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, 
            "screenshots");
        Directory.CreateDirectory(screenshotDir);

        var filePath = Path.Combine(screenshotDir, $"{name}-{DateTime.Now:yyyyMMdd-HHmmss}.png");
        
        await Page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = filePath,
            FullPage = fullPage
        });

        Logger.Info("Screenshot saved to {Path}", filePath);
        return await File.ReadAllBytesAsync(filePath);
    }

    /// <summary>
    /// Clicks an element and waits for navigation to complete.
    /// </summary>
    /// <param name="locator">The element locator.</param>
    protected async Task ClickAndWaitForNavigationAsync(ILocator locator)
    {
        await Task.WhenAll(
            Page.WaitForNavigationAsync(),
            locator.ClickAsync()
        );
    }

    /// <summary>
    /// Waits for an element to be visible.
    /// </summary>
    /// <param name="locator">The element locator.</param>
    /// <param name="timeout">Optional custom timeout.</param>
    protected async Task WaitForElementAsync(ILocator locator, int? timeout = null)
    {
        await locator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = timeout ?? Settings.Timeout
        });
    }

    /// <summary>
    /// Checks if the current URL matches the expected page URL.
    /// </summary>
    /// <returns>True if on the expected page.</returns>
    public bool IsOnPage()
    {
        var currentUrl = Page.Url;
        return currentUrl.Contains(PagePath, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets the current page title.
    /// </summary>
    public async Task<string> GetTitleAsync() => await Page.TitleAsync();

    /// <summary>
    /// Scrolls to an element.
    /// </summary>
    /// <param name="locator">The element locator.</param>
    protected async Task ScrollToElementAsync(ILocator locator)
    {
        await locator.ScrollIntoViewIfNeededAsync();
    }

    /// <summary>
    /// Hovers over an element.
    /// </summary>
    /// <param name="locator">The element locator.</param>
    protected async Task HoverAsync(ILocator locator)
    {
        await locator.HoverAsync();
    }

    /// <summary>
    /// Fills a form field and clears any existing content.
    /// </summary>
    /// <param name="locator">The input locator.</param>
    /// <param name="value">The value to fill.</param>
    protected async Task FillAsync(ILocator locator, string value)
    {
        await locator.ClearAsync();
        await locator.FillAsync(value);
    }

    /// <summary>
    /// Selects an option from a dropdown by value.
    /// </summary>
    /// <param name="locator">The select locator.</param>
    /// <param name="value">The value to select.</param>
    protected async Task SelectOptionAsync(ILocator locator, string value)
    {
        await locator.SelectOptionAsync(value);
    }

    /// <summary>
    /// Checks or unchecks a checkbox.
    /// </summary>
    /// <param name="locator">The checkbox locator.</param>
    /// <param name="check">True to check, false to uncheck.</param>
    protected async Task SetCheckedAsync(ILocator locator, bool check)
    {
        await locator.SetCheckedAsync(check);
    }
}
