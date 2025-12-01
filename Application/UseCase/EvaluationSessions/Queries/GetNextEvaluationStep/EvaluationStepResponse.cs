namespace Application.UseCase.EvaluationSessions.Queries.GetNextEvaluationStep;

public record EvaluationStepResponse(
    string StepType, // "BaseQuestion", "CustomQuestion", "Completed"
    Guid? QuestionId,
    string? QuestionText,
    Guid EvaluationSessionId
);