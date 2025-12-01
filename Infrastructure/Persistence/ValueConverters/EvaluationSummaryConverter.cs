using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects;

namespace Infrastructure.Persistence.ValueConverters;

public class EvaluationSummaryConverter : ValueConverter<EvaluationSummary?, string?>
{
    public EvaluationSummaryConverter() : this(null) { }

    public EvaluationSummaryConverter(ConverterMappingHints? mappingHints = null)
        : base(
            summary => summary == null ? null : summary.Value,
            value => string.IsNullOrEmpty(value) ? null : CreateEvaluationSummary(value),
            mappingHints)
    {
    }

    private static EvaluationSummary? CreateEvaluationSummary(string value)
    {
        var result = EvaluationSummary.Create(value);
        return result.IsError ? null : result.Value;
    }
}