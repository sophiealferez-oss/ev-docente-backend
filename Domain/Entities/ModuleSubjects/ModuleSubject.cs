using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Domain.Primitives;

namespace Domain.Entities.ModuleSubjects;

public sealed class ModuleSubject : AggregateRoot<ModuleSubjectId>
{
    public SubjectId SubjectId { get; private set; }
    public ModuleId ModuleId { get; private set; }
    public int SubjectNumber { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Subject Subject { get; private set; } = null!;
    public Module Module { get; private set; } = null!;

    private ModuleSubject()
    {
        SubjectId = default!;
        ModuleId = default!;
    }

    public ModuleSubject(ModuleSubjectId id, SubjectId subjectId, ModuleId moduleId, int subjectNumber)
        : base(id)
    {
        SubjectId = subjectId;
        ModuleId = moduleId;
        SubjectNumber = subjectNumber;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(int subjectNumber)
    {
        SubjectNumber = subjectNumber;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}