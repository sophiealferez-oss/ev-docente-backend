using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Domain.Primitives;

namespace Infrastructure.Persistence.ValueConverters;

public class NullableStronglyTypedIdConverter<TStronglyTypedId> : ValueConverter<TStronglyTypedId?, Guid?>
    where TStronglyTypedId : StronglyTypedId
{
    public NullableStronglyTypedIdConverter(ConverterMappingHints? mappingHints = null)
        : base(
            id => id == null ? null : (Guid?)id.Value,
            value => value == null ? null : (TStronglyTypedId)Activator.CreateInstance(typeof(TStronglyTypedId), value)!,
            mappingHints)
    {
    }
}
