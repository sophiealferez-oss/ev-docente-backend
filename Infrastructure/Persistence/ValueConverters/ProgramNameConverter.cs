using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Texts;

namespace Infrastructure.Persistence.ValueConverters;

public class ProgramNameConverter : ValueConverter<ProgramName, string>
{
    public ProgramNameConverter() : this(null) { }

    public ProgramNameConverter(ConverterMappingHints? mappingHints = null)
        : base(
            name => name == null ? string.Empty : name.Value,
            value => ProgramName.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}