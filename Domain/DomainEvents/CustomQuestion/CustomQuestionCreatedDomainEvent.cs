
using Domain.Entities.CustomQuestions;
using Domain.Primitives;

namespace Domain.DomainEvents.CustomQuestion;

public sealed record CustomQuestionCreatedDomainEvent(
    CustomQuestionId CustomQuestionId,
    Guid EvaluationSessionId,
    Guid ProfessorId,
    string StatementCustom
) : DomainEvent;
