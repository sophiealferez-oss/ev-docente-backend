using ErrorOr;

namespace Domain.Common.Results;

public record SummaryGenerationResult(
    string Content,
    int TotalTokens)
{
    public static ErrorOr<SummaryGenerationResult> Create(string content, int totalTokens = 0)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return Error.Validation("SummaryGenerationResult.ContentEmpty", "The summary content cannot be empty.");
        }

        if (totalTokens < 0)
        {
            return Error.Validation("SummaryGenerationResult.NegativeTokens", "Token count cannot be negative.");
        }

        return new SummaryGenerationResult(content, totalTokens);
    }
}