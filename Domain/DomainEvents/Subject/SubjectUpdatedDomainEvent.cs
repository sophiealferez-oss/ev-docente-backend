
using Domain.Entities.Subjects;
using Domain.Primitives;

namespace Domain.DomainEvents.Subject;

public sealed record SubjectUpdatedDomainEvent(
    SubjectId SubjectId,
    string Name
) : DomainEvent;
