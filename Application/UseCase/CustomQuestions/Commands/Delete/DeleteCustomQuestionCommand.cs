namespace Application.UseCase.CustomQuestions.Commands.Delete;

public record DeleteCustomQuestionCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
