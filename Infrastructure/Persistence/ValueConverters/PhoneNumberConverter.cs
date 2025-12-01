using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Identity;

namespace Infrastructure.Persistence.ValueConverters;

public class PhoneNumberConverter : ValueConverter<PhoneNumber, string>
{
    public PhoneNumberConverter() : this(null) { }

    public PhoneNumberConverter(ConverterMappingHints? mappingHints = null)
        : base(
            phone => phone == null ? string.Empty : phone.Value,
            value => PhoneNumber.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}