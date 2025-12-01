
using Domain.Entities.CustomQuestionAnswers;
using Domain.Primitives;

namespace Domain.DomainEvents.CustomQuestionAnswer;

public sealed record CustomQuestionAnswerCreatedDomainEvent(
    CustomQuestionAnswerId CustomQuestionAnswerId,
    Guid CustomQuestionId,
    Guid EvaluationSessionId
) : DomainEvent;
