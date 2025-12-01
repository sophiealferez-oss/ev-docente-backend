using Domain.Entities.ProgramTypes;
using Domain.Primitives;

namespace Domain.DomainEvents.ProgramType;

public sealed record ProgramTypeCreatedDomainEvent(
    ProgramTypeId ProgramTypeId,
    string Code
) : DomainEvent;