using Domain.Primitives;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.CustomQuestions;

namespace Domain.Entities.OpenAI;

public sealed record AiUsageLogId(Guid Value) : StronglyTypedId(Value)
{
    public static AiUsageLogId CreateUnique() => new(Guid.NewGuid());
}

public sealed class AiUsageLog : AggregateRoot<AiUsageLogId>
{
    public EvaluationSessionId? EvaluationSessionId { get; private set; }
    public CustomQuestionId? CustomQuestionId { get; private set; } // Nullable if not directly tied to a custom question
    public DateTime Timestamp { get; private set; }
    public string TaskType { get; private set; } = null!;
    public string ModelUsed { get; private set; } = null!;
    public int InputTokens { get; private set; }
    public int OutputTokens { get; private set; }
    public int CacheReadTokens { get; private set; }
    public int CacheWriteTokens { get; private set; }
    public int TotalTokens { get; private set; }

    // Navigation properties
    public EvaluationSession? EvaluationSession { get; private set; } = null!;
    public CustomQuestion? CustomQuestion { get; private set; }

    private AiUsageLog() { }

    public AiUsageLog(AiUsageLogId id, EvaluationSessionId? evaluationSessionId, CustomQuestionId? customQuestionId, string taskType, string modelUsed, int inputTokens, int outputTokens, int cacheReadTokens, int cacheWriteTokens)
        : base(id)
    {
        EvaluationSessionId = evaluationSessionId;
        CustomQuestionId = customQuestionId;
        Timestamp = DateTime.UtcNow;
        TaskType = taskType;
        ModelUsed = modelUsed;
        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        CacheReadTokens = cacheReadTokens;
        CacheWriteTokens = cacheWriteTokens;
        TotalTokens = inputTokens + outputTokens + cacheReadTokens + cacheWriteTokens;
    }
}
