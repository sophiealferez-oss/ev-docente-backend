using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Numbers;

public class TotalPeriods : ValueObject
{
    public int Value { get; }

    private TotalPeriods(int value)
    {
        Value = value;
    }

    public static ErrorOr<TotalPeriods> Create(int value)
    {
        if (value <= 0)
        {
            return Errors.Program.TotalPeriodsInvalid;
        }

        return new TotalPeriods(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}