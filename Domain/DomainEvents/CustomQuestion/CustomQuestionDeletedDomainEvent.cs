
using Domain.Entities.CustomQuestions;
using Domain.Primitives;

namespace Domain.DomainEvents.CustomQuestion;

public sealed record CustomQuestionDeletedDomainEvent(CustomQuestionId CustomQuestionId) : DomainEvent;
