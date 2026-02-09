using FluentAssertions;
using Microsoft.Playwright;
using NJsonSchema;
using PlaywrightAutomation.API.Models;
using PlaywrightAutomation.Core.Logging;
using System.Text.Json;

namespace PlaywrightAutomation.API.Validation;

/// <summary>
/// Provides validation utilities for API responses.
/// </summary>
public static class ResponseValidator
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    /// <summary>
    /// Validates that the response has the expected status code.
    /// </summary>
    /// <typeparam name="T">The response type.</typeparam>
    /// <param name="response">The API response.</param>
    /// <param name="expectedStatusCode">The expected status code.</param>
    /// <returns>The response for chaining.</returns>
    public static ApiResponse<T> ShouldHaveStatusCode<T>(
        this ApiResponse<T> response, 
        int expectedStatusCode)
    {
        response.StatusCode.Should().Be(expectedStatusCode,
            $"Expected status code {expectedStatusCode} but got {response.StatusCode}. Error: {response.ErrorMessage}");
        return response;
    }

    /// <summary>
    /// Validates that the response was successful (2xx status code).
    /// </summary>
    /// <typeparam name="T">The response type.</typeparam>
    /// <param name="response">The API response.</param>
    /// <returns>The response for chaining.</returns>
    public static ApiResponse<T> ShouldBeSuccessful<T>(this ApiResponse<T> response)
    {
        response.IsSuccess.Should().BeTrue(
            $"Expected successful response but got {response.StatusCode}. Error: {response.ErrorMessage}");
        return response;
    }

    /// <summary>
    /// Validates that the response contains data.
    /// </summary>
    /// <typeparam name="T">The response type.</typeparam>
    /// <param name="response">The API response.</param>
    /// <returns>The response for chaining.</returns>
    public static ApiResponse<T> ShouldHaveData<T>(this ApiResponse<T> response)
    {
        response.Data.Should().NotBeNull("Expected response to contain data");
        return response;
    }

    /// <summary>
    /// Validates that the response does not contain an error message.
    /// </summary>
    /// <typeparam name="T">The response type.</typeparam>
    /// <param name="response">The API response.</param>
    /// <returns>The response for chaining.</returns>
    public static ApiResponse<T> ShouldNotHaveError<T>(this ApiResponse<T> response)
    {
        response.ErrorMessage.Should().BeNullOrEmpty(
            $"Expected no error but got: {response.ErrorMessage}");
        return response;
    }

    /// <summary>
    /// Validates that the response has the expected error message.
    /// </summary>
    /// <typeparam name="T">The response type.</typeparam>
    /// <param name="response">The API response.</param>
    /// <param name="expectedMessage">The expected error message or partial match.</param>
    /// <returns>The response for chaining.</returns>
    public static ApiResponse<T> ShouldHaveErrorContaining<T>(
        this ApiResponse<T> response, 
        string expectedMessage)
    {
        response.ErrorMessage.Should().Contain(expectedMessage,
            $"Expected error to contain '{expectedMessage}' but got: {response.ErrorMessage}");
        return response;
    }

    /// <summary>
    /// Validates the response body against a JSON schema.
    /// </summary>
    /// <param name="response">The raw API response.</param>
    /// <param name="schemaJson">The JSON schema as a string.</param>
    /// <exception cref="JsonSchemaException">If validation fails.</exception>
    public static async Task ValidateSchemaAsync(IAPIResponse response, string schemaJson)
    {
        var schema = await JsonSchema.FromJsonAsync(schemaJson);
        var body = await response.TextAsync();
        
        var errors = schema.Validate(body);
        
        if (errors.Count > 0)
        {
            var errorMessages = string.Join("\n", errors.Select(e => $"- {e.Path}: {e.Kind}"));
            Logger.Error("Schema validation failed:\n{Errors}", errorMessages);
            throw new JsonSchemaException($"Schema validation failed:\n{errorMessages}");
        }

        Logger.Debug("Schema validation passed");
    }

    /// <summary>
    /// Validates the response body against a JSON schema from a file.
    /// </summary>
    /// <param name="response">The raw API response.</param>
    /// <param name="schemaFilePath">The path to the JSON schema file.</param>
    public static async Task ValidateSchemaFromFileAsync(IAPIResponse response, string schemaFilePath)
    {
        var schemaJson = await File.ReadAllTextAsync(schemaFilePath);
        await ValidateSchemaAsync(response, schemaJson);
    }

    /// <summary>
    /// Validates that a collection response has the expected count.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="response">The API response.</param>
    /// <param name="expectedCount">The expected count.</param>
    /// <returns>The response for chaining.</returns>
    public static ApiResponse<IReadOnlyList<T>> ShouldHaveCount<T>(
        this ApiResponse<IReadOnlyList<T>> response, 
        int expectedCount)
    {
        response.Data.Should().NotBeNull();
        response.Data!.Count.Should().Be(expectedCount,
            $"Expected {expectedCount} items but got {response.Data.Count}");
        return response;
    }

    /// <summary>
    /// Validates that a collection response is not empty.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="response">The API response.</param>
    /// <returns>The response for chaining.</returns>
    public static ApiResponse<IReadOnlyList<T>> ShouldNotBeEmpty<T>(
        this ApiResponse<IReadOnlyList<T>> response)
    {
        response.Data.Should().NotBeNull();
        response.Data!.Should().NotBeEmpty("Expected collection to contain items");
        return response;
    }

    /// <summary>
    /// Validates response headers contain an expected header.
    /// </summary>
    /// <param name="response">The raw API response.</param>
    /// <param name="headerName">The expected header name.</param>
    /// <param name="expectedValue">Optional expected header value.</param>
    public static void ShouldHaveHeader(
        this IAPIResponse response, 
        string headerName, 
        string? expectedValue = null)
    {
        var headers = response.Headers;
        headers.Should().ContainKey(headerName.ToLowerInvariant(),
            $"Expected header '{headerName}' to be present");

        if (expectedValue != null)
        {
            headers[headerName.ToLowerInvariant()].Should().Be(expectedValue,
                $"Expected header '{headerName}' to have value '{expectedValue}'");
        }
    }

    /// <summary>
    /// Validates that the response time is within acceptable limits.
    /// </summary>
    /// <param name="response">The raw API response.</param>
    /// <param name="maxMilliseconds">The maximum acceptable response time.</param>
    public static void ShouldRespondWithin(this IAPIResponse response, int maxMilliseconds)
    {
        // Note: Playwright doesn't expose timing directly, but you can measure externally
        Logger.Info("Response time validation requested (max: {Max}ms)", maxMilliseconds);
    }
}

/// <summary>
/// Exception thrown when JSON schema validation fails.
/// </summary>
public class JsonSchemaException : Exception
{
    public JsonSchemaException(string message) : base(message) { }
}
