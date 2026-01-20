using Domain.Entities.Shifts;
using Domain.Primitives;
using ErrorOr;

namespace Domain.Entities.Students;

public sealed class Student : AggregateRoot<StudentId>
{
    public string Document { get; private set; }
    public string PhoneNumber { get; private set; }
    public string? FullName { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public ICollection<StudentShift> StudentShifts { get; private set; } = new List<StudentShift>();

    /// <summary>
    /// Constructor privado para EF Core
    /// </summary>
    private Student() : base()
    {
        Document = string.Empty;
        PhoneNumber = string.Empty;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Constructor privado usado por el factory method
    /// </summary>
    private Student(StudentId id, string document, string phoneNumber, string? fullName = null)
        : base(id)
    {
        Document = document;
        PhoneNumber = phoneNumber;
        FullName = fullName;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Factory method para crear un estudiante con validaciones
    /// </summary>
    public static ErrorOr<Student> Create(StudentId id, string document, string phoneNumber, string? fullName = null)
    {
        if (string.IsNullOrWhiteSpace(document))
        {
            return Error.Validation("Student.DocumentRequired", "El documento es requerido.");
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return Error.Validation("Student.PhoneNumberRequired", "El número de teléfono es requerido.");
        }

        return new Student(id, document, phoneNumber, fullName);
    }

    public void Update(string document, string phoneNumber, string? fullName = null)
    {
        Document = document;
        PhoneNumber = phoneNumber;
        FullName = fullName;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}
