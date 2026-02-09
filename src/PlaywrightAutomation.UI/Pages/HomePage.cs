using Microsoft.Playwright;
using PlaywrightAutomation.Core.Logging;

namespace PlaywrightAutomation.UI.Pages;

/// <summary>
/// Page object for the Home/Dashboard page.
/// </summary>
public class HomePage : BasePage
{
    protected override string PagePath => "/";

    // Navigation elements
    private ILocator NavigationMenu => GetByTestId("navigation-menu");
    private ILocator UserProfileDropdown => GetByTestId("user-profile-dropdown");
    private ILocator LogoutButton => GetByTestId("logout-button");
    private ILocator SearchInput => GetByTestId("search-input");
    private ILocator NotificationBell => GetByTestId("notification-bell");

    // Page content elements
    private ILocator WelcomeMessage => GetByTestId("welcome-message");
    private ILocator DashboardCards => Locator("[data-testid^='dashboard-card-']");

    public HomePage(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Gets the welcome message text.
    /// </summary>
    public async Task<string?> GetWelcomeMessageAsync()
    {
        return await WelcomeMessage.TextContentAsync();
    }

    /// <summary>
    /// Searches for content using the search input.
    /// </summary>
    /// <param name="searchText">The search query.</param>
    public async Task SearchAsync(string searchText)
    {
        Logger.Info("Searching for: {SearchText}", searchText);
        await FillAsync(SearchInput, searchText);
        await SearchInput.PressAsync("Enter");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Opens the user profile dropdown.
    /// </summary>
    public async Task OpenUserProfileAsync()
    {
        await UserProfileDropdown.ClickAsync();
    }

    /// <summary>
    /// Logs out the current user.
    /// </summary>
    public async Task LogoutAsync()
    {
        Logger.Info("Logging out user");
        await OpenUserProfileAsync();
        await LogoutButton.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Gets the count of dashboard cards displayed.
    /// </summary>
    public async Task<int> GetDashboardCardCountAsync()
    {
        return await DashboardCards.CountAsync();
    }

    /// <summary>
    /// Opens the notifications panel.
    /// </summary>
    public async Task OpenNotificationsAsync()
    {
        await NotificationBell.ClickAsync();
    }

    /// <summary>
    /// Navigates to a section via the navigation menu.
    /// </summary>
    /// <param name="sectionName">The menu item name to click.</param>
    public async Task NavigateToSectionAsync(string sectionName)
    {
        Logger.Info("Navigating to section: {Section}", sectionName);
        var menuItem = NavigationMenu.GetByText(sectionName);
        await menuItem.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Checks if the user is logged in (welcome message is visible).
    /// </summary>
    public async Task<bool> IsLoggedInAsync()
    {
        return await WelcomeMessage.IsVisibleAsync();
    }

    /// <summary>
    /// Waits for the home page to be fully loaded.
    /// </summary>
    public override async Task WaitForPageLoadAsync()
    {
        await base.WaitForPageLoadAsync();
        await WaitForElementAsync(NavigationMenu);
    }
}
