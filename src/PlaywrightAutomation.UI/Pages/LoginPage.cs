using Microsoft.Playwright;
using PlaywrightAutomation.Core.Logging;

namespace PlaywrightAutomation.UI.Pages;

/// <summary>
/// Page object for the Login page.
/// Demonstrates the Page Object Model pattern with stable locators.
/// </summary>
public class LoginPage : BasePage
{
    protected override string PagePath => "/login";

    // Use data-testid locators for stability (recommended)
    private ILocator UsernameInput => GetByTestId("username-input");
    private ILocator PasswordInput => GetByTestId("password-input");
    private ILocator LoginButton => GetByTestId("login-button");
    private ILocator ErrorMessage => GetByTestId("error-message");
    private ILocator RememberMeCheckbox => GetByTestId("remember-me-checkbox");
    private ILocator ForgotPasswordLink => GetByTestId("forgot-password-link");

    // Alternative locators using ARIA roles (fallback)
    private ILocator UsernameInputByRole => GetByRole(AriaRole.Textbox, new() { Name = "Username" });
    private ILocator PasswordInputByRole => GetByRole(AriaRole.Textbox, new() { Name = "Password" });
    private ILocator LoginButtonByRole => GetByRole(AriaRole.Button, new() { Name = "Log in" });

    public LoginPage(IPage page) : base(page)
    {
    }

    /// <summary>
    /// Logs in with the provided credentials.
    /// </summary>
    /// <param name="username">The username.</param>
    /// <param name="password">The password.</param>
    /// <param name="rememberMe">Whether to check the "Remember me" option.</param>
    /// <returns>True if login was successful (no error message displayed).</returns>
    public async Task<bool> LoginAsync(string username, string password, bool rememberMe = false)
    {
        Logger.Info("Attempting login with username: {Username}", username);

        await FillAsync(UsernameInput, username);
        await FillAsync(PasswordInput, password);

        if (rememberMe)
        {
            await SetCheckedAsync(RememberMeCheckbox, true);
        }

        await LoginButton.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Check for error message
        var hasError = await ErrorMessage.IsVisibleAsync();
        
        if (hasError)
        {
            var errorText = await ErrorMessage.TextContentAsync();
            Logger.Warn("Login failed with error: {Error}", errorText);
            return false;
        }

        Logger.Info("Login successful");
        return true;
    }

    /// <summary>
    /// Enters the username.
    /// </summary>
    /// <param name="username">The username.</param>
    public async Task EnterUsernameAsync(string username)
    {
        await FillAsync(UsernameInput, username);
    }

    /// <summary>
    /// Enters the password.
    /// </summary>
    /// <param name="password">The password.</param>
    public async Task EnterPasswordAsync(string password)
    {
        await FillAsync(PasswordInput, password);
    }

    /// <summary>
    /// Clicks the login button.
    /// </summary>
    public async Task ClickLoginAsync()
    {
        await LoginButton.ClickAsync();
    }

    /// <summary>
    /// Gets the error message text, if displayed.
    /// </summary>
    /// <returns>The error message, or null if not displayed.</returns>
    public async Task<string?> GetErrorMessageAsync()
    {
        if (await ErrorMessage.IsVisibleAsync())
        {
            return await ErrorMessage.TextContentAsync();
        }
        return null;
    }

    /// <summary>
    /// Clicks the "Forgot Password" link.
    /// </summary>
    public async Task ClickForgotPasswordAsync()
    {
        await ForgotPasswordLink.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    /// <summary>
    /// Checks if the login form is displayed.
    /// </summary>
    /// <returns>True if the form is visible.</returns>
    public async Task<bool> IsLoginFormVisibleAsync()
    {
        return await UsernameInput.IsVisibleAsync() &&
               await PasswordInput.IsVisibleAsync() &&
               await LoginButton.IsVisibleAsync();
    }

    /// <summary>
    /// Waits for the login page to be fully loaded.
    /// </summary>
    public override async Task WaitForPageLoadAsync()
    {
        await base.WaitForPageLoadAsync();
        await WaitForElementAsync(UsernameInput);
    }
}
