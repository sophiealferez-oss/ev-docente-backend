namespace Application.UseCase.CustomQuestionAnswers.Commands.Create;

public record CreateCustomQuestionAnswerCommand(
    Guid EvaluationSessionId,
    Guid CustomQuestionId,
    string? StudentAnswer
) : IRequest<ErrorOr<Guid>>;
