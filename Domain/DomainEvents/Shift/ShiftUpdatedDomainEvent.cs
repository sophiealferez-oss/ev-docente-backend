
using Domain.Entities.Shifts;
using Domain.Primitives;

namespace Domain.DomainEvents.Shift;

public sealed record ShiftUpdatedDomainEvent(
    ShiftId ShiftId,
    string Name
) : DomainEvent;
