
using Domain.Entities.BaseQuestions;
using Domain.Primitives;

namespace Domain.DomainEvents.BaseQuestion;

public sealed record BaseQuestionUpdatedDomainEvent(
    BaseQuestionId BaseQuestionId,
    string Statement
) : DomainEvent;
