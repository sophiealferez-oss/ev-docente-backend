using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Identity;

public class Document : ValueObject
{
    public string Value { get; }

    private Document(string value)
    {
        Value = value;
    }

    public static ErrorOr<Document> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Student.DocumentCannotBeEmpty;
        }

        if (value.Length > 20)
        {
            return Errors.Student.DocumentTooLong;
        }

        if (value.Length < 6)
        {
            return Errors.Student.DocumentTooShort;
        }

        if (!IsNumeric(value))
        {
            return Errors.Student.DocumentMustContainOnlyNumbers;
        }

        return new Document(value);
    }

    private static bool IsNumeric(string value)
    {
        foreach (char c in value)
        {
            if (!char.IsDigit(c))
                return false;
        }
        return true;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}