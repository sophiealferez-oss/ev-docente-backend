
using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.OpenAI;
using ErrorOr;
using System.Threading;
using System.Threading.Tasks;

namespace Application.UseCase.ChatGPT.EvaluateAnswer
{
    public class EvaluateAnswerCommandHandler : ICommandHandler<EvaluateAnswerCommand, EvaluationResult>
    {
        private readonly IOpenAIService _openAIService;

        public EvaluateAnswerCommandHandler(IOpenAIService openAIService)
        {
            _openAIService = openAIService;
        }

        public async Task<ErrorOr<EvaluationResult>> Handle(EvaluateAnswerCommand request, CancellationToken cancellationToken)
        {
            return await _openAIService.EvaluateAnswerAsync(request.Answer, cancellationToken);
        }
    }
}
