
using Domain.Entities.Professors;
using Domain.Primitives;

namespace Domain.DomainEvents.Professor;

public sealed record ProfessorDeletedDomainEvent(
    ProfessorId ProfessorId,
    string FullName
) : DomainEvent;
