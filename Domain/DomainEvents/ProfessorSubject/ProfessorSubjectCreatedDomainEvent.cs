
using Domain.Entities.ProfessorSubjects;
using Domain.Primitives;

namespace Domain.DomainEvents.ProfessorSubject;

public sealed record ProfessorSubjectCreatedDomainEvent(
    ProfessorSubjectId ProfessorSubjectId,
    Guid ProfessorId,
    Guid SubjectId
) : DomainEvent;
