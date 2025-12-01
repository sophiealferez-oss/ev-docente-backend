
using Domain.Entities.Students;
using Domain.Primitives;

namespace Domain.DomainEvents.Student;

public sealed record StudentCreatedDomainEvent(
    StudentId StudentId,
    string Document,
    string PhoneNumber
) : DomainEvent;
