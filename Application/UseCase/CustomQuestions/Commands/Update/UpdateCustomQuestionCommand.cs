namespace Application.UseCase.CustomQuestions.Commands.Update;

public record UpdateCustomQuestionCommand(
    Guid Id,
    string StatementCustom
) : IRequest<ErrorOr<Unit>>;
