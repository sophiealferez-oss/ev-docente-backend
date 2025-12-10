using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Identity;

public class PhoneNumber : ValueObject
{
    public string Value { get; }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public static ErrorOr<PhoneNumber> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Errors.Student.PhoneNumberCannotBeEmpty;
        }

        if (value.Length != 10) // Ajustar según sea necesario
        {
            return Errors.Student.PhoneNumberInvalidLength;
        }

        if (!IsNumeric(value))
        {
            return Errors.Student.PhoneNumberMustContainOnlyNumbers;
        }

        // Validar que el número de teléfono comience con "3" (operador móvil colombiano)
        if (!value.StartsWith("3"))
        {
            return Errors.Student.PhoneNumberInvalidFormat;
        }

        return new PhoneNumber(value);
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