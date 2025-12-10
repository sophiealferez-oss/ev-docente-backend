using Domain.Entities.Professors;
using Domain.Entities.ModuleSubjects;
using Domain.Primitives;

namespace Domain.Entities.ProfessorSubjects;

public sealed class ProfessorSubject : AggregateRoot<ProfessorSubjectId>
{
    public ProfessorId ProfessorId { get; private set; }
    public ModuleSubjectId ModuleSubjectId { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Professor Professor { get; private set; } = null!;
    public ModuleSubject ModuleSubject { get; private set; } = null!;

    private ProfessorSubject() {
        ProfessorId = default!;
        ModuleSubjectId = default!;
    }

    public ProfessorSubject(ProfessorSubjectId id, ProfessorId professorId, ModuleSubjectId moduleSubjectId)
    : base(id)
    {
        ProfessorId = professorId;
        ModuleSubjectId = moduleSubjectId;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}