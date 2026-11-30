using SpeedCubeTimerAPI.Domain.Exceptions;

namespace SpeedCubeTimerAPI.Domain.ValueObjects;

/// <summary>
/// Text rules validation, length and not nul character which postgre cannot store in text columns
/// </summary>
public static class TextRules
{
    public static bool ContainsNul(string? text) => text is not null && text.Contains('\0');

    public static string? Require(
        string? text,
        string field,
        int min,
        int max,
        Func<string, string, DomainException> error,
        bool allowNull = true,
        bool allowBlank = true)
    {
        if (text is null)
            return allowNull ? null : throw error($"{field} is required!", field);
        
        if (text.Length < min || text.Length > max || (!allowBlank && string.IsNullOrWhiteSpace(text)))
            throw error(allowNull ? 
                $"{field} must be null or be between {min} and {max} characters" :
                $"{field} must be between {min} and {max} characters", field);

        if (ContainsNul(text))
            throw error($"{field} illegal character \\u0000", field);

        return text;
    }
}