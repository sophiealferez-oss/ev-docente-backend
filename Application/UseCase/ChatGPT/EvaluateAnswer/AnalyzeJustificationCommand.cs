using Application.Abstractions.Messaging;
using Domain.Entities.OpenAI;
using ErrorOr;

namespace Application.UseCase.ChatGPT.EvaluateAnswer;

public record AnalyzeJustificationCommand(string Justification) : ICommand<EvaluationResult>;
