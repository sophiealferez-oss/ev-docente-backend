using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Texts;

namespace Infrastructure.Persistence.ValueConverters;

public class CustomQuestionTextConverter : ValueConverter<CustomQuestionText, string>
{
    public CustomQuestionTextConverter() : this(null) { }

    public CustomQuestionTextConverter(ConverterMappingHints? mappingHints = null)
        : base(
            text => text == null ? string.Empty : text.Value,
            value => CustomQuestionText.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}