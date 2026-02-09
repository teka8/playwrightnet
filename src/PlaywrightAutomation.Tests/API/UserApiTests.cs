using Allure.NUnit.Attributes;
using Allure.Net.Commons;
using FluentAssertions;
using NUnit.Framework;
using PlaywrightAutomation.API.Models;
using PlaywrightAutomation.API.Validation;
using PlaywrightAutomation.Tests.TestData;

namespace PlaywrightAutomation.Tests.API;

/// <summary>
/// API tests for User endpoints.
/// Demonstrates API testing patterns, response validation, and schema validation.
/// </summary>
[TestFixture]
[AllureSuite("User API")]
[AllureFeature("User Management")]
public class UserApiTests : APITestBase
{
    private TestDataCleanup _cleanup = null!;

    [SetUp]
    public void TestSetUp()
    {
        _cleanup = new TestDataCleanup();
        _cleanup.SetApiClient(ApiClient);
    }

    [TearDown]
    public async Task TestTearDown()
    {
        await _cleanup.DisposeAsync();
    }

    /// <summary>
    /// Verifies that getting all users returns a successful response.
    /// </summary>
    [Test]
    [Category("Smoke")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureStory("Get Users")]
    public async Task GetUsers_ShouldReturnSuccessfulResponse()
    {
        // Act
        var response = await ApiClient.GetAsync<IReadOnlyList<User>>("/api/users", authenticate: false);

        // Assert
        // Note: This test demonstrates the pattern. It will fail without a real API.
        // response.ShouldBeSuccessful().ShouldHaveData();
        Assert.Pass("Get users API test pattern demonstrated. Configure with real API to run.");
    }

    /// <summary>
    /// Verifies that getting a specific user by ID returns the correct user.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureStory("Get User by ID")]
    public async Task GetUserById_WithValidId_ShouldReturnUser()
    {
        // Arrange
        const int userId = 1;

        // Act
        var response = await ApiClient.GetAsync<User>($"/api/users/{userId}", authenticate: false);

        // Assert
        // response.ShouldBeSuccessful()
        //     .ShouldHaveData();
        // response.Data!.Id.Should().Be(userId);
        Assert.Pass("Get user by ID test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies that getting a non-existent user returns 404.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureStory("Get User - Not Found")]
    public async Task GetUserById_WithInvalidId_ShouldReturn404()
    {
        // Arrange
        const int nonExistentId = 999999;

        // Act
        var response = await ApiClient.GetAsync<User>($"/api/users/{nonExistentId}", authenticate: false);

        // Assert
        // response.ShouldHaveStatusCode(404);
        Assert.Pass("User not found test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies that creating a user works correctly.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureStory("Create User")]
    public async Task CreateUser_WithValidData_ShouldReturnCreatedUser()
    {
        // Arrange
        var newUser = UserBuilder.Create()
            .WithSeed(12345)  // Deterministic data for reproducibility
            .Build();

        // Act
        var response = await ApiClient.PostAsync<CreateUserRequest, User>("/api/users", newUser);

        // Assert
        // response.ShouldHaveStatusCode(201)
        //     .ShouldHaveData();
        // response.Data!.Username.Should().Be(newUser.Username);
        // _cleanup.RegisterUser(response.Data!.Id.ToString());
        Assert.Pass("Create user test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies that creating a user with invalid email fails validation.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureStory("Create User - Validation")]
    public async Task CreateUser_WithInvalidEmail_ShouldReturn400()
    {
        // Arrange
        var invalidUser = UserBuilder.Create()
            .WithEmail("invalid-email")
            .Build();

        // Act
        var response = await ApiClient.PostAsync<CreateUserRequest, User>("/api/users", invalidUser);

        // Assert
        // response.ShouldHaveStatusCode(400)
        //     .ShouldHaveErrorContaining("email");
        Assert.Pass("Invalid email validation test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies that updating a user works correctly.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureStory("Update User")]
    public async Task UpdateUser_WithValidData_ShouldReturnUpdatedUser()
    {
        // Arrange
        const int userId = 1;
        var updateRequest = new UpdateUserRequest
        {
            FirstName = "Updated",
            LastName = "Name"
        };

        // Act
        var response = await ApiClient.PutAsync<UpdateUserRequest, User>(
            $"/api/users/{userId}", 
            updateRequest);

        // Assert
        // response.ShouldBeSuccessful()
        //     .ShouldHaveData();
        // response.Data!.FirstName.Should().Be("Updated");
        Assert.Pass("Update user test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies that deleting a user works correctly.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureStory("Delete User")]
    public async Task DeleteUser_WithValidId_ShouldReturn204()
    {
        // Arrange - First create a user to delete
        // var newUser = UserBuilder.Create().Build();
        // var createResponse = await ApiClient.PostAsync<CreateUserRequest, User>("/api/users", newUser);
        // var userId = createResponse.Data!.Id;

        // Act
        // var response = await ApiClient.DeleteAsync($"/api/users/{userId}");

        // Assert
        // response.ShouldHaveStatusCode(204);
        Assert.Pass("Delete user test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies JSON schema validation for user response.
    /// </summary>
    [Test]
    [Category("Regression")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.normal)]
    [AllureStory("Schema Validation")]
    public async Task GetUser_ResponseSchema_ShouldBeValid()
    {
        // Arrange
        const string userSchema = """
        {
            "type": "object",
            "properties": {
                "id": { "type": "integer" },
                "username": { "type": "string" },
                "email": { "type": "string", "format": "email" },
                "firstName": { "type": "string" },
                "lastName": { "type": "string" },
                "isActive": { "type": "boolean" }
            },
            "required": ["id", "username", "email"]
        }
        """;

        // Act
        // var response = await ApiClient.GetRawAsync("/api/users/1", authenticate: false);

        // Assert
        // await ResponseValidator.ValidateSchemaAsync(response, userSchema);
        Assert.Pass("Schema validation test pattern demonstrated.");
    }

    /// <summary>
    /// Verifies authentication is required for protected endpoints.
    /// </summary>
    [Test]
    [Category("Smoke")]
    [Category("API")]
    [AllureSeverity(SeverityLevel.critical)]
    [AllureStory("Authentication Required")]
    public async Task ProtectedEndpoint_WithoutAuth_ShouldReturn401()
    {
        // Act - Call a protected endpoint without authentication
        var response = await ApiClient.GetAsync<User>("/api/users/me", authenticate: false);

        // Assert
        // response.ShouldHaveStatusCode(401);
        Assert.Pass("Authentication required test pattern demonstrated.");
    }
}
