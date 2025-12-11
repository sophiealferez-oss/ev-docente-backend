
using Domain.Entities.Cuts;
using Domain.Primitives;

namespace Domain.DomainEvents.Cut;

public sealed record CutCreatedDomainEvent(
    CutId CutId,
    Guid ModuleSubjectId,
    int CutNumber
) : DomainEvent;
