using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects;

namespace Infrastructure.Persistence.ValueConverters;

public class SubjectFinalSummaryValueConverter : ValueConverter<SubjectFinalSummaryValue?, string?>
{
    public SubjectFinalSummaryValueConverter() : this(null) { }

    public SubjectFinalSummaryValueConverter(ConverterMappingHints? mappingHints = null)
        : base(
            summary => summary == null ? null : summary.Value,
            value => string.IsNullOrEmpty(value) ? null : SubjectFinalSummaryValue.Create(value),
            mappingHints)
    {
    }
}