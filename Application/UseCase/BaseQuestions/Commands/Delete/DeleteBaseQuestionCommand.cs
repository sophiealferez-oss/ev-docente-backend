namespace Application.UseCase.BaseQuestions.Commands.Delete;

public record DeleteBaseQuestionCommand(Guid Id) : IRequest<ErrorOr<Unit>>;
