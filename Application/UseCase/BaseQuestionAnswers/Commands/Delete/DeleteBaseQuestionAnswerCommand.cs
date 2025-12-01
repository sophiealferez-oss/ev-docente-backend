

namespace Application.UseCase.BaseQuestionAnswers.Commands.Delete;

public record DeleteBaseQuestionAnswerCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;
