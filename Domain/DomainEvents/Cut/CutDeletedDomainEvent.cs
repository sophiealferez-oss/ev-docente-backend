
using Domain.Entities.Cuts;
using Domain.Primitives;

namespace Domain.DomainEvents.Cut;

public sealed record CutDeletedDomainEvent(
    CutId CutId,
    Guid ModuleSubjectId
) : DomainEvent;
