
namespace Application.UseCase.Evaluations.GetNextEvaluationStep;

public record EvaluationStepResponse(
    string EvaluationStatus,
    string? QuestionType,
    Guid? QuestionId,
    string? Statement,
    Guid? BaseQuestionId,
    string? InputType = null,
    string? Summary = null
);
