using Domain.Entities.EvaluationSessions;
using Domain.Entities.BaseQuestions;
using Application.UseCase.BaseQuestionAnswers.Queries.GetAll;
using Domain.ValueObjects;

namespace Application.UseCase.BaseQuestionAnswers.Commands.Create;

public sealed record CreateBaseQuestionAnswerCommand(
    Guid EvaluationSessionId,
    Guid BaseQuestionId,
    int Score,
    string? StudentAnswer
) : ICommand<Guid>;
