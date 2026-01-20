using Domain.Entities;
using Domain.Primitives;
using Domain.ValueObjects;

namespace Domain.DomainEvents.StudentShift;

public sealed record StudentShiftUpdatedDomainEvent(
    StudentShiftId StudentShiftId,
    Guid StudentId,
    Guid ShiftId
) : DomainEvent;

