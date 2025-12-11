
using Domain.Entities.Cuts;
using Domain.Primitives;

namespace Domain.DomainEvents.Cut;

public sealed record CutUpdatedDomainEvent(
    CutId CutId,
    Guid ModuleSubjectId,
    int CutNumber
) : DomainEvent;
