
namespace Domain.Entities.Periods;

public sealed record PeriodId(Guid Value) : StronglyTypedId(Value);
