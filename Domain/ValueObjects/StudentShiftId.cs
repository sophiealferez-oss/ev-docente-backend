using Domain.Primitives;

namespace Domain.ValueObjects;

public sealed record StudentShiftId(Guid Value) : StronglyTypedId(Value)
{
    public static StudentShiftId Create() => new(Guid.NewGuid());
    public static StudentShiftId Create(Guid value) => new(value);
}