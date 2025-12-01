using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Texts;

namespace Infrastructure.Persistence.ValueConverters;

public class SubjectNameConverter : ValueConverter<SubjectName, string>
{
    public SubjectNameConverter() : this(null) { }

    public SubjectNameConverter(ConverterMappingHints? mappingHints = null)
        : base(
            name => name == null ? string.Empty : name.Value,
            value => SubjectName.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}