using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects;

public class Score : ValueObject
{
    public int Value { get; }
    public bool HasValue => this != null;

    private Score(int value)
    {
        Value = value;
    }

    public static ErrorOr<Score> Create(int value)
    {
        if (value < 1 || value > 5)
        {
            return Errors.BaseQuestionAnswer.InvalidScore;
        }

        return new Score(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}