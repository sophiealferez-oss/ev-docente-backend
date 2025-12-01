
using Domain.Entities.CustomQuestionAnswers;
using Domain.Primitives;

namespace Domain.DomainEvents.CustomQuestionAnswer;

public sealed record CustomQuestionAnswerUpdatedDomainEvent(
    CustomQuestionAnswerId CustomQuestionAnswerId,
    string StudentAnswer
) : DomainEvent;
