
using Domain.Entities.ProfessorSubjects;
using Domain.Primitives;

namespace Domain.DomainEvents.ProfessorSubject;

public sealed record ProfessorSubjectDeletedDomainEvent(
    ProfessorSubjectId ProfessorSubjectId,
    Guid ProfessorId,
    Guid SubjectId
) : DomainEvent;
