using Domain.Entities.ProgramTypes;
using Domain.Primitives;

namespace Domain.DomainEvents.ProgramType;

public sealed record ProgramTypeUpdatedDomainEvent(
    ProgramTypeId ProgramTypeId,
    string Code
) : DomainEvent;