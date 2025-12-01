
using Domain.Entities.CustomQuestionAnswers;
using Domain.Primitives;

namespace Domain.DomainEvents.CustomQuestionAnswer;

public sealed record CustomQuestionAnswerDeletedDomainEvent(CustomQuestionAnswerId CustomQuestionAnswerId) : DomainEvent;
