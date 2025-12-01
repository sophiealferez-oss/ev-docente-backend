using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Texts;

namespace Infrastructure.Persistence.ValueConverters;

public class ShiftNameConverter : ValueConverter<ShiftName, string>
{
    public ShiftNameConverter() : this(null) { }

    public ShiftNameConverter(ConverterMappingHints? mappingHints = null)
        : base(
            name => name == null ? string.Empty : name.Value,
            value => ShiftName.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}