using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Numbers;

public class PeriodNumber : ValueObject
{
    public int Value { get; }

    private PeriodNumber(int value)
    {
        Value = value;
    }

    public static ErrorOr<PeriodNumber> Create(int value)
    {
        if (value <= 0)
        {
            return Errors.Period.PeriodNumberInvalid;
        }

        return new PeriodNumber(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}