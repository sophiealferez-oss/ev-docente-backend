
namespace Domain.Entities.Students;

public sealed record StudentId(Guid Value) : StronglyTypedId(Value);
