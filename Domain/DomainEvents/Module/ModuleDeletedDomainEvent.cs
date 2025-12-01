
using Domain.Entities.Modules;
using Domain.Primitives;

namespace Domain.DomainEvents.Module;

public sealed record ModuleDeletedDomainEvent(
    ModuleId ModuleId
) : DomainEvent;
