namespace Application.UseCase.EvaluationSessions.GetNextStep;

public record EvaluationStepResponse(
    EvaluationStepType StepType,
    Guid? QuestionId,
    string? QuestionText,
    string? Message,
    bool IsEvaluationComplete
);

public enum EvaluationStepType
{
    BaseQuestion,
    CustomQuestion,
    EvaluationComplete
}
