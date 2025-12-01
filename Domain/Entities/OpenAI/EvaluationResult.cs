
namespace Domain.Entities.OpenAI
{
    public sealed record EvaluationResult(string Content, int PromptTokens, int ResponseTokens);
}
