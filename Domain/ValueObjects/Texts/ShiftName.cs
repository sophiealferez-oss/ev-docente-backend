using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Texts;

public class ShiftName : ValueObject
{
    public string Value { get; }

    private ShiftName(string value)
    {
        Value = value;
    }

    public static ErrorOr<ShiftName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Shift.InvalidName;
        }

        var validShiftNames = new[] { "Diurna", "Nocturna", "Fines de semana" };
        if (!validShiftNames.Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            return Errors.Shift.InvalidName;
        }

        return new ShiftName(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}