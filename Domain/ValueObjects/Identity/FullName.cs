using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Identity;

public class FullName : ValueObject
{
    public string Value { get; }

    private FullName(string value)
    {
        Value = value;
    }

    public static ErrorOr<FullName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Professor.FullNameCannotBeEmpty;
        }

        if (value.Length > 100)
        {
            return Errors.Professor.FullNameTooLong;
        }

        return new FullName(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}