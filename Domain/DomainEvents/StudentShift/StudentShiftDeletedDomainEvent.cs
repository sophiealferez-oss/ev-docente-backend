using Domain.Entities;
using Domain.Primitives;
using Domain.ValueObjects;

namespace Domain.DomainEvents.StudentShift;

public sealed record StudentShiftDeletedDomainEvent(
    StudentShiftId StudentShiftId
) : DomainEvent;

