using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Texts;

public class CustomQuestionText : ValueObject
{
    public string Value { get; }

    private CustomQuestionText(string value)
    {
        Value = value;
    }

    public static ErrorOr<CustomQuestionText> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.CustomQuestion.StatementCannotBeEmpty;
        }

        if (value.Length > 500)
        {
            return Errors.CustomQuestion.StatementTooLong;
        }

        return new CustomQuestionText(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}