
using Domain.Entities.BaseQuestionAnswers;
using Domain.Primitives;

namespace Domain.DomainEvents.BaseQuestionAnswer;

public sealed record BaseQuestionAnswerUpdatedDomainEvent(
    BaseQuestionAnswerId BaseQuestionAnswerId,
    Guid EvaluationSessionId,
    int? Score,
    string? StudentAnswer
) : DomainEvent;
