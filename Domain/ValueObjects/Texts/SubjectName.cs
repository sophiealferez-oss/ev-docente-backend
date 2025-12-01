using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Texts;

public class SubjectName : ValueObject
{
    public string Value { get; }

    private SubjectName(string value)
    {
        Value = value;
    }

    public static ErrorOr<SubjectName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Subject.NameCannotBeEmpty;
        }

        if (value.Length > 100)
        {
            return Errors.Subject.NameTooLong;
        }

        return new SubjectName(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}