

namespace Application.UseCase.CustomQuestionAnswers.Commands.Delete;

public record DeleteCustomQuestionAnswerCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
