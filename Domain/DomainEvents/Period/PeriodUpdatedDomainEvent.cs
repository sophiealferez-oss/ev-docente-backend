
using Domain.Entities.Periods;
using Domain.Primitives;

namespace Domain.DomainEvents.Period;

public sealed record PeriodUpdatedDomainEvent(
    PeriodId PeriodId,
    int PeriodNumber
) : DomainEvent;
