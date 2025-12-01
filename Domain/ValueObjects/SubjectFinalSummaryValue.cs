using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects;

public class SubjectFinalSummaryValue : ValueObject
{
    public string Value { get; }

    private SubjectFinalSummaryValue(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Creates a subject final summary value.
    /// The summary will be stored as provided without padding or truncation.
    /// </summary>
    /// <param name="value">The input string to process</param>
    /// <returns>A SubjectFinalSummaryValue</returns>
    public static SubjectFinalSummaryValue Create(string value)
    {
        return new SubjectFinalSummaryValue(value ?? string.Empty);
    }

    public static ErrorOr<SubjectFinalSummaryValue> CreateWithValidation(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.SubjectSummary.SummaryCannotBeEmpty;
        }

        // Validar que no exceda el límite máximo de 1500 caracteres
        if (value.Length > 1500)
        {
            return Errors.SubjectSummary.SummaryTooLong;
        }

        return new SubjectFinalSummaryValue(value.Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}