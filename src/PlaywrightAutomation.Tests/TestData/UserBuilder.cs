using Bogus;
using PlaywrightAutomation.API.Models;

namespace PlaywrightAutomation.Tests.TestData;

/// <summary>
/// Builder for generating test user data using Bogus.
/// Supports both random and deterministic data generation.
/// </summary>
public class UserBuilder
{
    private readonly Faker<CreateUserRequest> _faker;
    private int? _seed;

    public UserBuilder()
    {
        _faker = new Faker<CreateUserRequest>()
            .RuleFor(u => u.Username, f => f.Internet.UserName())
            .RuleFor(u => u.Email, f => f.Internet.Email())
            .RuleFor(u => u.Password, f => f.Internet.Password(12, false, "", "!@#$%"))
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.Phone, f => f.Phone.PhoneNumber());
    }

    /// <summary>
    /// Sets a seed for deterministic data generation.
    /// Useful for reproducible tests.
    /// </summary>
    /// <param name="seed">The random seed.</param>
    /// <returns>The builder for chaining.</returns>
    public UserBuilder WithSeed(int seed)
    {
        _seed = seed;
        return this;
    }

    /// <summary>
    /// Sets a specific username.
    /// </summary>
    public UserBuilder WithUsername(string username)
    {
        _faker.RuleFor(u => u.Username, username);
        return this;
    }

    /// <summary>
    /// Sets a specific email.
    /// </summary>
    public UserBuilder WithEmail(string email)
    {
        _faker.RuleFor(u => u.Email, email);
        return this;
    }

    /// <summary>
    /// Sets a specific password.
    /// </summary>
    public UserBuilder WithPassword(string password)
    {
        _faker.RuleFor(u => u.Password, password);
        return this;
    }

    /// <summary>
    /// Sets a specific first name.
    /// </summary>
    public UserBuilder WithFirstName(string firstName)
    {
        _faker.RuleFor(u => u.FirstName, firstName);
        return this;
    }

    /// <summary>
    /// Sets a specific last name.
    /// </summary>
    public UserBuilder WithLastName(string lastName)
    {
        _faker.RuleFor(u => u.LastName, lastName);
        return this;
    }

    /// <summary>
    /// Builds a single user request.
    /// </summary>
    public CreateUserRequest Build()
    {
        if (_seed.HasValue)
        {
            _faker.UseSeed(_seed.Value);
        }
        return _faker.Generate();
    }

    /// <summary>
    /// Builds multiple user requests.
    /// </summary>
    /// <param name="count">The number of users to generate.</param>
    public IReadOnlyList<CreateUserRequest> Build(int count)
    {
        if (_seed.HasValue)
        {
            _faker.UseSeed(_seed.Value);
        }
        return _faker.Generate(count);
    }

    /// <summary>
    /// Creates a new builder instance for fluent configuration.
    /// </summary>
    public static UserBuilder Create() => new();
}

/// <summary>
/// Builder for generating test credentials.
/// </summary>
public class CredentialsBuilder
{
    private readonly Faker _faker = new();

    public string Username { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;

    /// <summary>
    /// Generates a valid set of credentials.
    /// </summary>
    public CredentialsBuilder Valid()
    {
        Username = _faker.Internet.UserName();
        Password = _faker.Internet.Password(12, false, "", "!@#$%");
        Email = _faker.Internet.Email();
        return this;
    }

    /// <summary>
    /// Generates credentials with an invalid email format.
    /// </summary>
    public CredentialsBuilder WithInvalidEmail()
    {
        Email = "invalid-email-format";
        return this;
    }

    /// <summary>
    /// Generates credentials with a weak password.
    /// </summary>
    public CredentialsBuilder WithWeakPassword()
    {
        Password = "123";
        return this;
    }

    /// <summary>
    /// Sets a specific username.
    /// </summary>
    public CredentialsBuilder WithUsername(string username)
    {
        Username = username;
        return this;
    }

    /// <summary>
    /// Sets a specific password.
    /// </summary>
    public CredentialsBuilder WithPassword(string password)
    {
        Password = password;
        return this;
    }

    public static CredentialsBuilder Create() => new();
}
