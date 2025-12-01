
using Domain.Entities.Modules;
using Domain.Primitives;

namespace Domain.DomainEvents.Module;

public sealed record ModuleUpdatedDomainEvent(
    ModuleId ModuleId,
    int ModuleNumber
) : DomainEvent;
