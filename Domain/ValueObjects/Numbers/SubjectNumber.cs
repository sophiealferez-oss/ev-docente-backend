using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Numbers;

public class SubjectNumber : ValueObject
{
    public int Value { get; }

    private SubjectNumber(int value)
    {
        Value = value;
    }

    public static ErrorOr<SubjectNumber> Create(int value)
    {
        if (value < 1 || value > 2)
        {
            return Errors.Subject.SubjectNumberInvalid;
        }

        return new SubjectNumber(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}