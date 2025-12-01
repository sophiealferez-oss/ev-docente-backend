using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects;

namespace Infrastructure.Persistence.ValueConverters;

public class CutSummaryValueConverter : ValueConverter<CutSummaryValue?, string?>
{
    public CutSummaryValueConverter() : this(null) { }

    public CutSummaryValueConverter(ConverterMappingHints? mappingHints = null)
        : base(
            summary => summary == null ? null : summary.Value,
            value => string.IsNullOrEmpty(value) ? null : CutSummaryValue.Create(value),
            mappingHints)
    {
    }
}