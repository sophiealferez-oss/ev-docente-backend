using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects;

public class CutSummaryValue : ValueObject
{
    public string Value { get; }

    private CutSummaryValue(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a cut summary value.
    /// The summary will be stored as provided without padding or truncation.
    /// </summary>
    /// <param name="value">The input string to process</param>
    /// <returns>A CutSummaryValue</returns>
    public static CutSummaryValue Create(string value)
    {
        return new CutSummaryValue(value ?? string.Empty);
    }

    public static ErrorOr<CutSummaryValue> CreateWithValidation(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.CutSummary.SummaryCannotBeEmpty;
        }

        // Validar que no exceda el límite máximo de 1500 caracteres
        if (value.Length > 1500)
        {
            return Errors.CutSummary.SummaryTooLong;
        }

        return new CutSummaryValue(value.Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}