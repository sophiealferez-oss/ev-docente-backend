using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Texts;

public class ProgramName : ValueObject
{
    public string Value { get; }

    private ProgramName(string value)
    {
        Value = value;
    }

    public static ErrorOr<ProgramName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Program.NameCannotBeEmpty;
        }

        if (value.Length > 100)
        {
            return Errors.Program.NameTooLong;
        }

        return new ProgramName(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}