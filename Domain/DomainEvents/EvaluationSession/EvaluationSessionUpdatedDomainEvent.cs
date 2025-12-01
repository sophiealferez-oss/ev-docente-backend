
using Domain.Entities.EvaluationSessions;
using Domain.Primitives;

namespace Domain.DomainEvents.EvaluationSession;

public sealed record EvaluationSessionUpdatedDomainEvent(
    EvaluationSessionId EvaluationSessionId,
    int Status
) : DomainEvent;
