
namespace Domain.Entities.Cuts;

public sealed record CutId(Guid Value) : StronglyTypedId(Value);
