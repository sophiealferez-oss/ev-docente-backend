using Domain.Common;

namespace Domain.ValueObjects;

public sealed class ProfessorShiftId : ValueObject
{
    public Guid Value { get; }

    private ProfessorShiftId(Guid value)
    {
        Value = value;
    }

    public static ProfessorShiftId Create(Guid? value = null)
    {
        return new ProfessorShiftId(value ?? Guid.NewGuid());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}