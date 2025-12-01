using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Texts;

public class BaseQuestionText : ValueObject
{
    public string Value { get; }

    private BaseQuestionText(string value)
    {
        Value = value;
    }

    public static ErrorOr<BaseQuestionText> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.BaseQuestion.StatementCannotBeEmpty;
        }

        if (value.Length > 500)
        {
            return Errors.BaseQuestion.StatementTooLong;
        }

        return new BaseQuestionText(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}