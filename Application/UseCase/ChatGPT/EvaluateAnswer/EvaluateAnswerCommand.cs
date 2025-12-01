
using Application.Abstractions.Messaging;
using Domain.Entities.OpenAI;
using ErrorOr;

namespace Application.UseCase.ChatGPT.EvaluateAnswer
{
    public sealed record EvaluateAnswerCommand(decimal Answer) : ICommand<EvaluationResult>;
}
