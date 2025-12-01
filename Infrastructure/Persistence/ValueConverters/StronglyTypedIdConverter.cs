using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.Primitives;

namespace Infrastructure.Persistence.ValueConverters;

public class StronglyTypedIdConverter<TStronglyTypedId> : ValueConverter<TStronglyTypedId, Guid>
    where TStronglyTypedId : StronglyTypedId
{
    public StronglyTypedIdConverter(ConverterMappingHints? mappingHints = null)
        : base(
            id => id.Value,
            value => (TStronglyTypedId)Activator.CreateInstance(typeof(TStronglyTypedId), value)!,
            mappingHints)
    {
    }
}
