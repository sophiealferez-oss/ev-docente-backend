using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.OpenAI;
using ErrorOr;
using System.Threading;
using System.Threading.Tasks;

namespace Application.UseCase.ChatGPT.EvaluateAnswer;

public class AnalyzeJustificationCommandHandler : ICommandHandler<AnalyzeJustificationCommand, EvaluationResult>
{
    private readonly IOpenAIService _openAIService;

    public AnalyzeJustificationCommandHandler(IOpenAIService openAIService)
    {
        _openAIService = openAIService;
    }

    public async Task<ErrorOr<EvaluationResult>> Handle(AnalyzeJustificationCommand request, CancellationToken cancellationToken)
    {
        return await _openAIService.AnalyzeJustificationAsync(request.Justification, cancellationToken);
    }
}
