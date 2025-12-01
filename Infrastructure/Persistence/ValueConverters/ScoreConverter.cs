using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects;

namespace Infrastructure.Persistence.ValueConverters;

public class ScoreConverter : ValueConverter<Score?, int?>
{
    public ScoreConverter() : this(null) { }

    public ScoreConverter(ConverterMappingHints? mappingHints = null)
        : base(
            score => score == null ? null : (int?)score.Value,
            value => value == null ? null : Score.Create(value.Value).Value,
            mappingHints)
    {
    }
}