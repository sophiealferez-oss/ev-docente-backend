
using Domain.Entities.BaseQuestionAnswers;
using Domain.Primitives;

namespace Domain.DomainEvents.BaseQuestionAnswer;

public sealed record BaseQuestionAnswerDeletedDomainEvent(
    BaseQuestionAnswerId BaseQuestionAnswerId,
    Guid EvaluationSessionId
) : DomainEvent;
