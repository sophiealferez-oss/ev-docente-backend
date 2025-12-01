using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects;

namespace Infrastructure.Persistence.ValueConverters;

public class StudentAnswerTextConverter : ValueConverter<StudentAnswerText?, string?>
{
    public StudentAnswerTextConverter() : this(null) { }

    public StudentAnswerTextConverter(ConverterMappingHints? mappingHints = null)
        : base(
            text => text == null ? null : text.Value,
            value => string.IsNullOrEmpty(value) ? null : StudentAnswerText.Create(value).Value,
            mappingHints)
    {
    }
}