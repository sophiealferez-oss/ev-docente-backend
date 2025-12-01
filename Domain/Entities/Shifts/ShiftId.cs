
namespace Domain.Entities.Shifts;

public sealed record ShiftId(Guid Value) : StronglyTypedId(Value);
