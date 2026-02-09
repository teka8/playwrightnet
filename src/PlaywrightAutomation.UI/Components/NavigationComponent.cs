using Microsoft.Playwright;
using PlaywrightAutomation.Core.Logging;

namespace PlaywrightAutomation.UI.Components;

/// <summary>
/// Reusable component for navigation menus.
/// Components represent reusable UI sections that appear on multiple pages.
/// </summary>
public class NavigationComponent
{
    private readonly IPage _page;

    private ILocator MainNav => _page.GetByTestId("main-navigation");
    private ILocator Logo => _page.GetByTestId("site-logo");
    private ILocator MenuItems => _page.Locator("[data-testid='main-navigation'] a");

    public NavigationComponent(IPage page)
    {
        _page = page;
    }

    /// <summary>
    /// Clicks the site logo to navigate to the home page.
    /// </summary>
    public async Task ClickLogoAsync()
    {
        await Logo.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Navigates to a menu item by its text.
    /// </summary>
    /// <param name="menuItemText">The menu item text.</param>
    public async Task NavigateToAsync(string menuItemText)
    {
        Logger.Info("Navigating to menu item: {MenuItem}", menuItemText);
        var menuItem = MainNav.GetByText(menuItemText);
        await menuItem.ClickAsync();
        await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Gets all menu item texts.
    /// </summary>
    public async Task<IReadOnlyList<string>> GetMenuItemsAsync()
    {
        var items = await MenuItems.AllTextContentsAsync();
        return items;
    }

    /// <summary>
    /// Checks if the navigation is visible.
    /// </summary>
    public async Task<bool> IsVisibleAsync()
    {
        return await MainNav.IsVisibleAsync();
    }

    /// <summary>
    /// Checks if a specific menu item is active/selected.
    /// </summary>
    /// <param name="menuItemText">The menu item text.</param>
    public async Task<bool> IsMenuItemActiveAsync(string menuItemText)
    {
        var menuItem = MainNav.GetByText(menuItemText);
        var classAttribute = await menuItem.GetAttributeAsync("class") ?? "";
        return classAttribute.Contains("active", StringComparison.OrdinalIgnoreCase);
    }
}
