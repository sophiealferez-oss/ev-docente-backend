
using Domain.Entities.Modules;
using Domain.Primitives;

namespace Domain.DomainEvents.Module;

public sealed record ModuleCreatedDomainEvent(
    ModuleId ModuleId,
    int ModuleNumber,
    Guid PeriodId
) : DomainEvent;
