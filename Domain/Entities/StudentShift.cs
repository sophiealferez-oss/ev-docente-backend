using Domain.Abstractions;
using Domain.Entities.Students;
using Domain.Entities.Shifts;
using Domain.Primitives;
using Domain.ValueObjects;

namespace Domain.Entities;

public sealed class StudentShift : AggregateRoot<StudentShiftId>
{
    public StudentId StudentId { get; private set; }
    public ShiftId ShiftId { get; private set; }

    // Relaciones
    public Student Student { get; private set; } = null!;
    public Shift Shift { get; private set; } = null!;

    private StudentShift()
    {
        StudentId = default!;
        ShiftId = default!;
    }

    private StudentShift(
        StudentShiftId id,
        StudentId studentId,
        ShiftId shiftId
    ) : base(id)
    {
        StudentId = studentId;
        ShiftId = shiftId;
    }

    public static StudentShift Create(
        StudentId studentId,
        ShiftId shiftId
    )
    {
        var studentShift = new StudentShift(
            StudentShiftId.Create(),
            studentId,
            shiftId
        );

        return studentShift;
    }

    public void Update(StudentId studentId, ShiftId shiftId)
    {
        StudentId = studentId;
        ShiftId = shiftId;
    }
}