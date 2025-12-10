using Domain.Abstractions;
using Domain.Entities.Professors;
using Domain.Entities.Shifts;
using Domain.Primitives;
using Domain.ValueObjects;

namespace Domain.Entities;

public sealed class ProfessorShift : AggregateRoot<ProfessorShiftId>
{
    public ProfessorId ProfessorId { get; private set; }
    public ShiftId ShiftId { get; private set; }

    // Relaciones
    public Professor Professor { get; private set; } = null!;
    public Shift Shift { get; private set; } = null!;

    private ProfessorShift()
    {
        ProfessorId = default!;
        ShiftId = default!;
    }

    private ProfessorShift(
        ProfessorShiftId id,
        ProfessorId professorId,
        ShiftId shiftId
    ) : base(id)
    {
        ProfessorId = professorId;
        ShiftId = shiftId;
    }

    public static ProfessorShift Create(
        ProfessorId professorId,
        ShiftId shiftId
    )
    {
        var professorShift = new ProfessorShift(
            ProfessorShiftId.Create(),
            professorId,
            shiftId
        );

        return professorShift;
    }
}