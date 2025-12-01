namespace Domain.Entities.Programs;

public sealed record ProgramId(Guid Value) : StronglyTypedId(Value);