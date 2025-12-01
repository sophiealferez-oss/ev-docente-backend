
namespace Domain.Entities.Modules;

public sealed record ModuleId(Guid Value) : StronglyTypedId(Value);
