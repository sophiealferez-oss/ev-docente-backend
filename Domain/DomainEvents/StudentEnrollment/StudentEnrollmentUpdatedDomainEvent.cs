
using Domain.Entities.StudentEnrollments;
using Domain.Primitives;

namespace Domain.DomainEvents.StudentEnrollment;

public sealed record StudentEnrollmentUpdatedDomainEvent(
    StudentEnrollmentId StudentEnrollmentId,
    Guid StudentId,
    bool IsActive
) : DomainEvent;
