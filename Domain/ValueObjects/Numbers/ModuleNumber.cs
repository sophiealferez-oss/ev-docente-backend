using Domain.DomainErrors;
using ErrorOr;

namespace Domain.ValueObjects.Numbers;

public class ModuleNumber : ValueObject
{
    public int Value { get; }

    private ModuleNumber(int value)
    {
        Value = value;
    }

    public static ErrorOr<ModuleNumber> Create(int value)
    {
        if (value < 1 || value > 3)
        {
            return Errors.Module.ModuleNumberInvalid;
        }

        return new ModuleNumber(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}