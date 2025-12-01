using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Identity;

namespace Infrastructure.Persistence.ValueConverters;

public class FullNameConverter : ValueConverter<FullName, string>
{
    public FullNameConverter() : this(null) { }

    public FullNameConverter(ConverterMappingHints? mappingHints = null)
        : base(
            name => name == null ? string.Empty : name.Value,
            value => FullName.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}