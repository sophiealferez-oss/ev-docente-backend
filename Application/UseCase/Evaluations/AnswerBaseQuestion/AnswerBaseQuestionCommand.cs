
using Application.Abstractions.Messaging;
using Domain.Entities.EvaluationSessions;

namespace Application.UseCase.Evaluations.AnswerBaseQuestion;

public sealed record AnswerBaseQuestionCommand(
    Guid EvaluationSessionId,
    Guid BaseQuestionId,
    int? Score,
    string? StudentAnswer) : ICommand<Guid>;
