
namespace Domain.Entities.Professors;

public sealed record ProfessorId(Guid Value) : StronglyTypedId(Value);
