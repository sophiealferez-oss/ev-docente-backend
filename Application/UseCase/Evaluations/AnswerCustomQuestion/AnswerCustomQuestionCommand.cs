
using Application.Abstractions.Messaging;

namespace Application.UseCase.Evaluations.AnswerCustomQuestion;

public sealed record AnswerCustomQuestionCommand(
    Guid EvaluationSessionId,
    Guid CustomQuestionId,
    string? StudentAnswer) : ICommand<Guid>;
