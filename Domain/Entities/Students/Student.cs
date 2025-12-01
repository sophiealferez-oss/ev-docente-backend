using Domain.Entities.Shifts;
using Domain.Primitives;

namespace Domain.Entities.Students;

public sealed class Student : AggregateRoot<StudentId>
{
    public required ShiftId ShiftId { get; set; }
    public required string Document { get; set; }
    public required string PhoneNumber { get; set; }
    public string? FullName { get; set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Shift? Shift { get; private set; }

    public Student()
    {
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(ShiftId shiftId, string document, string phoneNumber, string? fullName = null)
    {
        ShiftId = shiftId;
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
