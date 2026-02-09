using PlaywrightAutomation.API.Clients;
using PlaywrightAutomation.Core.Logging;

namespace PlaywrightAutomation.Tests.TestData;

/// <summary>
/// Handles cleanup of test data created during test execution.
/// </summary>
public class TestDataCleanup : IAsyncDisposable
{
    private readonly List<string> _createdUserIds = [];
    private readonly List<string> _createdResources = [];
    private ApiClient? _apiClient;

    /// <summary>
    /// Registers a user ID for cleanup.
    /// </summary>
    /// <param name="userId">The user ID to delete during cleanup.</param>
    public void RegisterUser(string userId)
    {
        _createdUserIds.Add(userId);
        Logger.Debug("Registered user for cleanup: {UserId}", userId);
    }

    /// <summary>
    /// Registers a generic resource for cleanup.
    /// </summary>
    /// <param name="endpoint">The delete endpoint for the resource.</param>
    public void RegisterResource(string endpoint)
    {
        _createdResources.Add(endpoint);
        Logger.Debug("Registered resource for cleanup: {Endpoint}", endpoint);
    }

    /// <summary>
    /// Sets the API client to use for cleanup operations.
    /// </summary>
    public void SetApiClient(ApiClient client)
    {
        _apiClient = client;
    }

    /// <summary>
    /// Performs the cleanup of all registered resources.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_apiClient == null)
        {
            Logger.Warn("No API client set for cleanup, skipping");
            return;
        }

        Logger.Info("Starting test data cleanup...");

        // Cleanup users
        foreach (var userId in _createdUserIds)
        {
            try
            {
                await _apiClient.DeleteAsync($"/api/users/{userId}");
                Logger.Debug("Deleted user: {UserId}", userId);
            }
            catch (Exception ex)
            {
                Logger.Warn("Failed to delete user {UserId}: {Error}", userId, ex.Message);
            }
        }

        // Cleanup other resources
        foreach (var endpoint in _createdResources)
        {
            try
            {
                await _apiClient.DeleteAsync(endpoint);
                Logger.Debug("Deleted resource: {Endpoint}", endpoint);
            }
            catch (Exception ex)
            {
                Logger.Warn("Failed to delete resource {Endpoint}: {Error}", endpoint, ex.Message);
            }
        }

        Logger.Info("Test data cleanup completed. Users: {Users}, Resources: {Resources}",
            _createdUserIds.Count, _createdResources.Count);

        _createdUserIds.Clear();
        _createdResources.Clear();
    }
}
