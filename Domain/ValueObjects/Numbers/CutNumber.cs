using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Numbers;

public class CutNumber : ValueObject
{
    public int Value { get; }

    private CutNumber(int value)
    {
        Value = value;
    }

    public static ErrorOr<CutNumber> Create(int value)
    {
        if (value < 1 || value > 3)
        {
            return Errors.Cut.CutNumberInvalid;
        }

        return new CutNumber(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}