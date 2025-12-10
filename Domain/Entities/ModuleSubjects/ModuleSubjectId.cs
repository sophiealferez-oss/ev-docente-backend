using Domain.Primitives;

namespace Domain.Entities.ModuleSubjects;

public sealed record ModuleSubjectId(Guid Value) : StronglyTypedId(Value);