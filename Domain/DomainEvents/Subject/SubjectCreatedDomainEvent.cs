
using Domain.Entities.Subjects;
using Domain.Primitives;

namespace Domain.DomainEvents.Subject;

public sealed record SubjectCreatedDomainEvent(
    SubjectId SubjectId,
    string Name,
    int SubjectNumber,
    Guid ModuleId
) : DomainEvent;
