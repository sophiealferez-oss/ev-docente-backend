
using Domain.Entities.ProfessorSubjects;
using Domain.Primitives;
using Domain.Entities;

namespace Domain.Entities.Professors;

public sealed class Professor : AggregateRoot<ProfessorId>
{
    public string? FullName { get; private set; }
    public string Document { get; private set; } = null!;
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public ICollection<ProfessorSubject> ProfessorSubjects { get; private set; } = new List<ProfessorSubject>();
    public ICollection<ProfessorShift> ProfessorShifts { get; private set; } = new List<ProfessorShift>();

    private Professor() { }

    public Professor(ProfessorId id, string? fullName, string document)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(document))
        {
            throw new ArgumentException("Document cannot be null or empty.", nameof(document));
        }

        FullName = fullName;
        Document = document.Trim();
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string? fullName, string document)
    {
        if (string.IsNullOrWhiteSpace(document))
        {
            throw new ArgumentException("Document cannot be null or empty.", nameof(document));
        }

        FullName = fullName;
        Document = document.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}
