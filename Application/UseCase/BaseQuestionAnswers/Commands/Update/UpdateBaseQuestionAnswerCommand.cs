using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.BaseQuestions;
using Application.UseCase.BaseQuestionAnswers.Queries.GetAll;

namespace Application.UseCase.BaseQuestionAnswers.Commands.Update;

public sealed record UpdateBaseQuestionAnswerCommand(
    Guid Id,
    Guid EvaluationSessionId,
    Guid BaseQuestionId,
    int? Score,
    string? StudentAnswer
) : ICommand<Unit>;
