
using Domain.Entities.BaseQuestions;
using Domain.Primitives;

namespace Domain.DomainEvents.BaseQuestion;

public sealed record BaseQuestionCreatedDomainEvent(
    BaseQuestionId BaseQuestionId,
    string Statement,
    int QuestionType,
    int CutNumber
) : DomainEvent;
