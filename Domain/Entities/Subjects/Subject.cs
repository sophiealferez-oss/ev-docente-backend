using Domain.Entities.Modules;
using Domain.Entities.ProfessorSubjects;
using Domain.Primitives;
using Domain.DomainEvents.Subject;

namespace Domain.Entities.Subjects;

public sealed class Subject : AggregateRoot<SubjectId>
{
    public ModuleId ModuleId { get; private set; }
    public string? Name { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Module Module { get; private set; } = null!;
    public ICollection<ProfessorSubjects.ProfessorSubject> ProfessorSubjects { get; private set; } = new List<ProfessorSubjects.ProfessorSubject>();

    private Subject() {
        ModuleId = default!;
    }

    public Subject(SubjectId id, ModuleId moduleId, string? name)
    : base(id)
    {
        ModuleId = moduleId;
        Name = name;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;

        AddDomainEvent(new SubjectCreatedDomainEvent(
            id,
            name,
            moduleId.Value));
    }

    public void Update(string? name)
    {
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}