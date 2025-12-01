using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects;

public class StudentAnswerText : ValueObject
{
    public string Value { get; }

    private StudentAnswerText(string value)
    {
        Value = value ?? string.Empty;
    }

    public static ErrorOr<StudentAnswerText> Create(string value)
    {
        // Si el valor es nulo o vacío, usar un valor por defecto en lugar de lanzar un error
        // Esto permite flexibilidad en ciertos casos mientras mantiene la validación estricta cuando sea necesario

        if (string.IsNullOrWhiteSpace(value))
        {
            // Para casos donde se requiere un valor, debería manejarse previamente
            // Para casos donde no es estrictamente necesario, permitimos un valor por defecto
            value = " "; // Usamos un espacio como valor por defecto
        }

        if (value.Length > 1000)
        {
            return Errors.BaseQuestionAnswer.AnswerTooLong;
        }

        return new StudentAnswerText(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}