
using Domain.Entities.CustomQuestions;
using Domain.Primitives;

namespace Domain.DomainEvents.CustomQuestion;

public sealed record CustomQuestionUpdatedDomainEvent(
    CustomQuestionId CustomQuestionId,
    string StatementCustom
) : DomainEvent;
