using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects;

public class EvaluationSummary : ValueObject
{
    public string Value { get; }

    private EvaluationSummary(string value)
    {
        Value = value;
    }

    public static ErrorOr<EvaluationSummary> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.EvaluationSession.SummaryIsRequired;
        }

        // La base de datos tiene un límite de 800 caracteres para toda la columna
        // Esta validación es una medida de seguridad adicional
        if (value.Length > 800)
        {
            return Errors.EvaluationSession.SummaryTooLong;
        }

        return new EvaluationSummary(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
