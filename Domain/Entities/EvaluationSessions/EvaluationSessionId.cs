
namespace Domain.Entities.EvaluationSessions;

public sealed record EvaluationSessionId(Guid Value) : StronglyTypedId(Value);
