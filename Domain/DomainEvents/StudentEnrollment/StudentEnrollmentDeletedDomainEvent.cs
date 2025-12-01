
using Domain.Entities.StudentEnrollments;
using Domain.Primitives;

namespace Domain.DomainEvents.StudentEnrollment;

public sealed record StudentEnrollmentDeletedDomainEvent(
    StudentEnrollmentId StudentEnrollmentId,
    Guid StudentId
) : DomainEvent;
