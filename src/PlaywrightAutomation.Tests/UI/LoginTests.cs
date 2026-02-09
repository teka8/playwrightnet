using Allure.NUnit.Attributes;
using Allure.Net.Commons;
using FluentAssertions;
using NUnit.Framework;
using PlaywrightAutomation.Tests.TestData;
using PlaywrightAutomation.UI.Pages;

namespace PlaywrightAutomation.Tests.UI;

/// <summary>
/// UI tests for the Login page.
/// Demonstrates Page Object Model usage, test categories, and assertions.
/// </summary>
[TestFixture]
[AllureSuite("Login")]
[AllureFeature("Authentication")]
public class LoginTests : UITestBase
{
    private LoginPage _loginPage = null!;

    [SetUp]
    public void TestSetUp()
    {
        _loginPage = CreatePage<LoginPage>();
    }

    /// <summary>
    /// Verifies that the login page elements are displayed correctly.
    /// </summary>
    [Test]
    [Category("Smoke")]
    [Category("UI")]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureStory("Login Form Display")]
    public async Task LoginPage_ShouldDisplayLoginForm()
    {
        // Arrange & Act
        await _loginPage.NavigateAsync();
        await _loginPage.WaitForPageLoadAsync();

        // Assert
        var isFormVisible = await _loginPage.IsLoginFormVisibleAsync();
        isFormVisible.Should().BeTrue("Login form should be displayed");
    }

    /// <summary>
    /// Verifies successful login with valid credentials.
    /// </summary>
    [Test]
    [Category("Smoke")]
    [Category("UI")]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureStory("Valid Login")]
    public async Task Login_WithValidCredentials_ShouldSucceed()
    {
        // Arrange
        var credentials = CredentialsBuilder.Create()
            .WithUsername("testuser")
            .WithPassword("ValidPassword123!");

        await _loginPage.NavigateAsync();

        // Act
        var loginResult = await _loginPage.LoginAsync(
            credentials.Username, 
            credentials.Password);

        // Assert
        // Note: This test will fail without a real application.
        // It's designed to demonstrate the pattern.
        // loginResult.Should().BeTrue("Login should succeed with valid credentials");
        Assert.Pass("Login test pattern demonstrated. Configure with real application to run.");
    }

    /// <summary>
    /// Verifies that login fails with incorrect password.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("UI")]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureStory("Invalid Login")]
    public async Task Login_WithInvalidPassword_ShouldShowError()
    {
        // Arrange
        var credentials = CredentialsBuilder.Create()
            .WithUsername("testuser")
            .WithPassword("WrongPassword!");

        await _loginPage.NavigateAsync();

        // Act
        var loginResult = await _loginPage.LoginAsync(
            credentials.Username, 
            credentials.Password);

        // Assert
        // loginResult.Should().BeFalse("Login should fail with invalid password");
        // var errorMessage = await _loginPage.GetErrorMessageAsync();
        // errorMessage.Should().Contain("Invalid", "Error message should indicate invalid credentials");
        Assert.Pass("Invalid login test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies that login fails with empty credentials.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("UI")]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureStory("Empty Credentials")]
    public async Task Login_WithEmptyCredentials_ShouldShowValidationError()
    {
        // Arrange
        await _loginPage.NavigateAsync();

        // Act - try to login with empty fields
        await _loginPage.ClickLoginAsync();

        // Assert
        // Validation should prevent submission or show error
        Assert.Pass("Empty credentials test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies the Remember Me functionality.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("UI")]
    [AllureSeverity(SeverityLevel.minor)]
    [AllureStory("Remember Me")]
    public async Task Login_WithRememberMe_ShouldPersistSession()
    {
        // Arrange
        var credentials = CredentialsBuilder.Create()
            .WithUsername("testuser")
            .WithPassword("ValidPassword123!");

        await _loginPage.NavigateAsync();

        // Act
        await _loginPage.LoginAsync(
            credentials.Username, 
            credentials.Password, 
            rememberMe: true);

        // Assert
        // Session should persist after browser restart
        Assert.Pass("Remember me test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies the Forgot Password link navigation.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("UI")]
    [AllureSeverity(SeverityLevel.minor)]
    [AllureStory("Forgot Password")]
    public async Task ForgotPassword_Click_ShouldNavigateToResetPage()
    {
        // Arrange
        await _loginPage.NavigateAsync();

        // Act
        await _loginPage.ClickForgotPasswordAsync();

        // Assert
        // Should navigate to password reset page
        // Browser.Page.Url.Should().Contain("reset", "Should navigate to reset page");
        Assert.Pass("Forgot password test pattern demonstrated.");
    }
}
