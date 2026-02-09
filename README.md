# Playwright .NET Test Automation Framework

A production-ready test automation framework for UI and API testing using Microsoft Playwright for .NET with NUnit.

## 🚀 Features

- **UI Testing** - Page Object Model with stable locators
- **API Testing** - REST client with authentication and schema validation
- **Cross-Browser** - Chromium, Firefox, WebKit support
- **Parallel Execution** - NUnit parallel test execution
- **CI/CD Ready** - GitHub Actions and Azure DevOps pipelines
- **Rich Reporting** - Allure reports with screenshots and videos
- **Multi-Environment** - Dev, Staging, Production configurations

## 📁 Project Structure

```
PlaywrightAutomation/
├── src/
│   ├── PlaywrightAutomation.Core/      # Configuration, logging, utilities
│   │   ├── Config/
│   │   ├── Logging/
│   │   └── Extensions/
│   │
│   ├── PlaywrightAutomation.UI/        # UI automation layer
│   │   ├── Pages/                      # Page objects
│   │   ├── Components/                 # Reusable components
│   │   └── Fixtures/                   # Browser fixtures
│   │
│   ├── PlaywrightAutomation.API/       # API automation layer
│   │   ├── Clients/                    # API clients
│   │   ├── Auth/                       # Authentication
│   │   ├── Models/                     # Request/response models
│   │   └── Validation/                 # Response validators
│   │
│   └── PlaywrightAutomation.Tests/     # Test classes
│       ├── UI/                         # UI tests
│       ├── API/                        # API tests
│       └── TestData/                   # Test data builders
│
├── .github/workflows/                   # GitHub Actions
├── azure-pipelines.yml                  # Azure DevOps
└── README.md
```

## 🛠️ Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PowerShell](https://docs.microsoft.com/powershell/) (for Playwright CLI)

## ⚡ Quick Start

### 1. Clone and Restore

```bash
git clone <repository-url>
cd playwrightnet
dotnet restore
```

### 2. Build

```bash
dotnet build
```

### 3. Install Playwright Browsers

```bash
pwsh src/PlaywrightAutomation.Tests/bin/Debug/net8.0/playwright.ps1 install
```

### 4. Run Tests

```bash
# Run all tests
dotnet test

# Run smoke tests only
dotnet test --filter "Category=Smoke"

# Run with specific browser
dotnet test -- Playwright.BrowserName=firefox

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"
```

## ⚙️ Configuration

### Environment Variables

| Variable | Description |
|----------|-------------|
| `DOTNET_ENVIRONMENT` | Environment name (Dev, Staging, Production) |
| `PLAYWRIGHT_AUTH_PASSWORD` | Test user password |
| `PLAYWRIGHT_AUTH_API_KEY` | API key for authentication |
| `PLAYWRIGHT_AUTH_CLIENT_SECRET` | OAuth2 client secret |

### appsettings.json

Edit `src/PlaywrightAutomation.Tests/appsettings.json` for default settings:

```json
{
  "TestSettings": {
    "BaseUrl": "https://your-app.com",
    "ApiBaseUrl": "https://api.your-app.com",
    "Browser": "Chromium",
    "Headless": true,
    "Timeout": 30000
  }
}
```

Environment-specific overrides:
- `appsettings.Dev.json`
- `appsettings.Staging.json`
- `appsettings.Production.json`

## 📝 Writing Tests

### UI Test Example

```csharp
[TestFixture]
public class LoginTests : UITestBase
{
    [Test]
    [Category("Smoke")]
    public async Task Login_WithValidCredentials_ShouldSucceed()
    {
        var loginPage = CreatePage<LoginPage>();
        await loginPage.NavigateAsync();
        
        var result = await loginPage.LoginAsync("user", "password");
        
        result.Should().BeTrue();
    }
}
```

### API Test Example

```csharp
[TestFixture]
public class UserApiTests : APITestBase
{
    [Test]
    [Category("Smoke")]
    public async Task GetUsers_ShouldReturnSuccessfulResponse()
    {
        var response = await ApiClient.GetAsync<List<User>>("/api/users");
        
        response.ShouldBeSuccessful()
            .ShouldHaveData();
    }
}
```

### Creating Page Objects

```csharp
public class MyPage : BasePage
{
    protected override string PagePath => "/my-page";
    
    private ILocator SubmitButton => GetByTestId("submit-btn");
    private ILocator EmailInput => GetByLabel("Email");
    
    public MyPage(IPage page) : base(page) { }
    
    public async Task SubmitFormAsync(string email)
    {
        await FillAsync(EmailInput, email);
        await SubmitButton.ClickAsync();
    }
}
```

## 🏷️ Test Categories

| Category | Description |
|----------|-------------|
| `Smoke` | Critical path tests, run on every build |
| `Regression` | Full regression suite |
| `UI` | Browser-based UI tests |
| `API` | REST API tests |

## 📊 Reporting

### Allure Reports

Tests automatically generate Allure results. To view:

```bash
# Install Allure CLI
scoop install allure  # Windows
brew install allure   # macOS

# Generate and open report
allure serve src/PlaywrightAutomation.Tests/bin/Debug/net8.0/allure-results
```

### Test Artifacts

On test failure, the framework captures:
- Screenshots (`test-artifacts/screenshots/`)
- Videos (`test-artifacts/videos/`)
- Playwright traces (`test-artifacts/traces/`)

## 🔄 CI/CD

### GitHub Actions

Workflows run automatically on push/PR. Manual runs available with:
- Environment selection (Dev/Staging/Production)
- Browser selection (Chromium/Firefox/WebKit/All)

### Azure DevOps

Configure pipeline variables:
- `TestPassword` - Test user password (secret)
- `ApiKey` - API authentication key (secret)

## 📚 Best Practices

1. **Locators**: Use `data-testid` > ARIA roles > CSS selectors
2. **Async/Await**: All page interactions are async
3. **POM Pattern**: One page object per page/feature
4. **Test Data**: Use builders for randomized, reproducible data
5. **Cleanup**: Register resources for automatic cleanup

## 🤝 Contributing

1. Create a feature branch
2. Write tests for new features
3. Ensure all tests pass
4. Submit a pull request

## 📄 License

MIT
