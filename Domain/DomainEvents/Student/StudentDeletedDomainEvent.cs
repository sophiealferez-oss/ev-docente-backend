
using Domain.Entities.Students;
using Domain.Primitives;

namespace Domain.DomainEvents.Student;

public sealed record StudentDeletedDomainEvent(
    StudentId StudentId
) : DomainEvent;
