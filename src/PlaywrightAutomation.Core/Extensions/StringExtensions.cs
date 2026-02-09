using System.Text.RegularExpressions;

namespace PlaywrightAutomation.Core.Extensions;

/// <summary>
/// Extension methods for string manipulation.
/// </summary>
public static partial class StringExtensions
{
    /// <summary>
    /// Converts a string to a URL-safe slug.
    /// </summary>
    public static string ToSlug(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        // Convert to lowercase
        var slug = value.ToLowerInvariant();
        
        // Remove invalid characters
        slug = InvalidCharsRegex().Replace(slug, "");
        
        // Replace multiple spaces with single dash
        slug = MultipleSpacesRegex().Replace(slug, " ").Trim();
        slug = slug.Replace(" ", "-");
        
        // Remove multiple dashes
        slug = MultipleDashesRegex().Replace(slug, "-");

        return slug;
    }

    /// <summary>
    /// Truncates a string to a maximum length.
    /// </summary>
    public static string Truncate(this string value, int maxLength, string suffix = "...")
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value;

        return value[..(maxLength - suffix.Length)] + suffix;
    }

    /// <summary>
    /// Masks a string for logging (e.g., API keys, passwords).
    /// </summary>
    public static string Mask(this string value, int visibleChars = 4)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        if (value.Length <= visibleChars)
            return new string('*', value.Length);

        return value[..visibleChars] + new string('*', value.Length - visibleChars);
    }

    /// <summary>
    /// Converts a string to title case.
    /// </summary>
    public static string ToTitleCase(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value.ToLower());
    }

    /// <summary>
    /// Checks if a string is a valid email address.
    /// </summary>
    public static bool IsValidEmail(this string value)
    {
        if (string.IsNullOrEmpty(value))
            return false;

        return EmailRegex().IsMatch(value);
    }

    [GeneratedRegex("[^a-z0-9\\s-]")]
    private static partial Regex InvalidCharsRegex();

    [GeneratedRegex("\\s+")]
    private static partial Regex MultipleSpacesRegex();

    [GeneratedRegex("-+")]
    private static partial Regex MultipleDashesRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
