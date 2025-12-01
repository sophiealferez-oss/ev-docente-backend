using Domain.Entities.Modules;
using Domain.Entities.Cuts;
using Domain.Entities.ProfessorSubjects;
using Domain.Primitives;

namespace Domain.Entities.Subjects;

public sealed class Subject : AggregateRoot<SubjectId>
{
    public ModuleId ModuleId { get; private set; }
    public int SubjectNumber { get; private set; }
    public string? Name { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Module Module { get; private set; } = null!;
    public ICollection<Cut> Cuts { get; private set; } = new List<Cut>();
    public ICollection<ProfessorSubject> ProfessorSubjects { get; private set; } = new List<ProfessorSubject>();

    private Subject() {
        ModuleId = default!;
    }

    public Subject(SubjectId id, ModuleId moduleId, int subjectNumber, string? name)
    : base(id)
    {
        ModuleId = moduleId;
        SubjectNumber = subjectNumber;
        Name = name;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(int subjectNumber, string? name)
    {
        SubjectNumber = subjectNumber;
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}