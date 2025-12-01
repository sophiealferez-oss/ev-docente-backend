
using Domain.Entities.BaseQuestions;
using Domain.Primitives;

namespace Domain.DomainEvents.BaseQuestion;

public sealed record BaseQuestionDeletedDomainEvent(BaseQuestionId BaseQuestionId) : DomainEvent;
