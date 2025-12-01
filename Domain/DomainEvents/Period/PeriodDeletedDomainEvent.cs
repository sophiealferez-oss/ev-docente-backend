
using Domain.Entities.Periods;
using Domain.Primitives;

namespace Domain.DomainEvents.Period;

public sealed record PeriodDeletedDomainEvent(
    PeriodId PeriodId,
    int PeriodNumber
) : DomainEvent;
