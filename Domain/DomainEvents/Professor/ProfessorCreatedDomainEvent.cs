
using Domain.Entities.Professors;
using Domain.Primitives;

namespace Domain.DomainEvents.Professor;

public sealed record ProfessorCreatedDomainEvent(
    ProfessorId ProfessorId,
    string FullName,
    string Document
) : DomainEvent;
