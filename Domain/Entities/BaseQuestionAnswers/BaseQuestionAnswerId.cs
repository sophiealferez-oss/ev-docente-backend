
namespace Domain.Entities.BaseQuestionAnswers;

public sealed record BaseQuestionAnswerId(Guid Value) : StronglyTypedId(Value)
{
    public static BaseQuestionAnswerId CreateUnique() => new(Guid.NewGuid());
}
