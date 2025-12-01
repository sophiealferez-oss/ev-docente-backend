using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.ValueObjects.Identity;

namespace Infrastructure.Persistence.ValueConverters;

public class DocumentConverter : ValueConverter<Document, string>
{
    public DocumentConverter() : this(null) { }

    public DocumentConverter(ConverterMappingHints? mappingHints = null)
        : base(
            doc => doc == null ? string.Empty : doc.Value,
            value => Document.Create(value ?? string.Empty).Value,
            mappingHints)
    {
    }
}