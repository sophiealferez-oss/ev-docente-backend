
using Domain.Entities.EvaluationSessions;
using Domain.Primitives;

namespace Domain.DomainEvents.EvaluationSession;

public sealed record EvaluationSessionDeletedDomainEvent(
    EvaluationSessionId EvaluationSessionId,
    Guid StudentId,
    Guid ProfessorId
) : DomainEvent;
