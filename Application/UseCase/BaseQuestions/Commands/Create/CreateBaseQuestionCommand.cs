using Domain.Entities.BaseQuestions;
using Domain.ValueObjects.Texts;

namespace Application.UseCase.BaseQuestions.Commands.Create;

public record CreateBaseQuestionCommand(
    string Statement,
    int Order,
    QuestionType QuestionType,
    int CutNumber
) : IRequest<ErrorOr<Guid>>;
