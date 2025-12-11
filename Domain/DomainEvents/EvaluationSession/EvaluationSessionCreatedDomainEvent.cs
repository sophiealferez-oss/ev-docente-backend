
using Domain.Entities.EvaluationSessions;
using Domain.Primitives;

namespace Domain.DomainEvents.EvaluationSession;

public sealed record EvaluationSessionCreatedDomainEvent(
    EvaluationSessionId EvaluationSessionId,
    Guid StudentId,
    Guid ProfessorId,
    Guid ModuleSubjectId
) : DomainEvent;
