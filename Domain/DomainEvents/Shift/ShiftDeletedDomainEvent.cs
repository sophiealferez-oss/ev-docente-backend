
using Domain.Entities.Shifts;
using Domain.Primitives;

namespace Domain.DomainEvents.Shift;

public sealed record ShiftDeletedDomainEvent(
    ShiftId ShiftId,
    string Name
) : DomainEvent;
