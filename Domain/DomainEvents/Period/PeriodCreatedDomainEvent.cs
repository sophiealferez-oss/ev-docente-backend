
using Domain.Entities.Periods;
using Domain.Primitives;

namespace Domain.DomainEvents.Period;

public sealed record PeriodCreatedDomainEvent(
    PeriodId PeriodId,
    int PeriodNumber,
    Guid ProgramId
) : DomainEvent;
