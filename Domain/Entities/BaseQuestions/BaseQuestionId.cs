
namespace Domain.Entities.BaseQuestions;

public sealed record BaseQuestionId(Guid Value) : StronglyTypedId(Value);
