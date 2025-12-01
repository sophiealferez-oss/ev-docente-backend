using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Codes;

public class ProgramTypeCode : ValueObject
{
    public string Value { get; }

    private ProgramTypeCode(string value)
    {
        Value = value;
    }

    public static ErrorOr<ProgramTypeCode> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.ProgramType.CodeCannotBeEmpty;
        }

        if (value.Length > 100)
        {
            return Errors.ProgramType.CodeTooLong;
        }

        var validCodes = new[] { "profesional", "posgrado", "tecnico" };
        if (!validCodes.Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            return Errors.ProgramType.InvalidCode;
        }

        return new ProgramTypeCode(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}