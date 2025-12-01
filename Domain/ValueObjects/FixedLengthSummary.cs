using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects;

public class FixedLengthSummary : ValueObject
{
    public string Value { get; }

    private FixedLengthSummary(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a summary with exactly 800 characters.
    /// If the input is shorter than 800 characters, it will be padded with spaces.
    /// If the input is longer than 800 characters, it will be truncated to 800.
    /// </summary>
    /// <param name="value">The input string to process</param>
    /// <returns>A FixedLengthSummary with exactly 800 characters</returns>
    public static FixedLengthSummary Create(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            // If the input is null or empty, create a string of 800 spaces
            return new FixedLengthSummary(new string(' ', 800));
        }

        // Ensure the string is exactly 800 characters
        string processedValue;
        if (value.Length > 800)
        {
            // Truncate to exactly 800 characters
            processedValue = value.Substring(0, 800);
        }
        else
        {
            // Pad with spaces to reach exactly 800 characters
            processedValue = value.PadRight(800);
        }

        return new FixedLengthSummary(processedValue);
    }

    /// <summary>
    /// Ensures the summary content is exactly 800 characters
    /// </summary>
    /// <param name="content">The content to ensure length for</param>
    /// <returns>Content with exactly 800 characters</returns>
    public static string EnsureFixedLength(string content)
    {
        if (string.IsNullOrEmpty(content))
        {
            return new string(' ', 800);
        }

        if (content.Length > 800)
        {
            return content.Substring(0, 800);
        }

        return content.PadRight(800);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}