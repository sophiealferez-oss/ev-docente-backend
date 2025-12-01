using Domain.Entities.Professors;
using Domain.Entities.Subjects;
using Domain.Primitives;

namespace Domain.Entities.ProfessorSubjects;

public sealed class ProfessorSubject : AggregateRoot<ProfessorSubjectId>
{
    public ProfessorId ProfessorId { get; private set; }
    public SubjectId SubjectId { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Professor Professor { get; private set; } = null!;
    public Subject Subject { get; private set; } = null!;

    private ProfessorSubject() {
        ProfessorId = default!;
        SubjectId = default!;
    }

    public ProfessorSubject(ProfessorSubjectId id, ProfessorId professorId, SubjectId subjectId)
    : base(id)
    {
        ProfessorId = professorId;
        SubjectId = subjectId;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}