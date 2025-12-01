using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Codes;

namespace Infrastructure.Persistence.ValueConverters;

public class ProgramTypeCodeConverter : ValueConverter<ProgramTypeCode, string>
{
    public ProgramTypeCodeConverter() : this(null) { }

    public ProgramTypeCodeConverter(ConverterMappingHints? mappingHints = null)
        : base(
            code => code == null ? string.Empty : code.Value,
            value => ProgramTypeCode.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}