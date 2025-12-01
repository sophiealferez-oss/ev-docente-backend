using Domain.Entities.Programs;
using Domain.Primitives;

namespace Domain.DomainEvents.Program;

public sealed record ProgramUpdatedDomainEvent(
    ProgramId ProgramId,
    string Name
) : DomainEvent;