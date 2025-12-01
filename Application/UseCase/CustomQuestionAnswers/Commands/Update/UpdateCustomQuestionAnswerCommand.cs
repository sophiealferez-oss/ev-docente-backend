namespace Application.UseCase.CustomQuestionAnswers.Commands.Update;

public record UpdateCustomQuestionAnswerCommand(
    Guid Id,
    string? StudentAnswer
) : IRequest<ErrorOr<Unit>>;
