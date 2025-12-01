using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Texts;

namespace Infrastructure.Persistence.ValueConverters;

public class BaseQuestionTextConverter : ValueConverter<BaseQuestionText, string>
{
    public BaseQuestionTextConverter() : this(null) { }

    public BaseQuestionTextConverter(ConverterMappingHints? mappingHints = null)
        : base(
            text => text == null ? string.Empty : text.Value,
            value => BaseQuestionText.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}