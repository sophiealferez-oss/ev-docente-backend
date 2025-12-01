namespace Application.UseCase.BaseQuestions.Commands.Update;

public record UpdateBaseQuestionCommand(
    Guid Id,
    string Statement
) : IRequest<ErrorOr<Unit>>;
