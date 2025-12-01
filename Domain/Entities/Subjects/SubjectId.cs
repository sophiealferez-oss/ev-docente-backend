
namespace Domain.Entities.Subjects;

public sealed record SubjectId(Guid Value) : StronglyTypedId(Value);
