
using Domain.Entities.StudentEnrollments;
using Domain.Primitives;

namespace Domain.DomainEvents.StudentEnrollment;

public sealed record StudentEnrollmentCreatedDomainEvent(
    StudentEnrollmentId StudentEnrollmentId,
    Guid StudentId,
    Guid SubjectId
) : DomainEvent;
