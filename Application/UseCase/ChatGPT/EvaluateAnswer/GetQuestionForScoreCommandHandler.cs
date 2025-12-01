
using Application.Abstractions.Messaging;
using Domain.Abstractions;
using Domain.Entities.OpenAI;
using ErrorOr;
using System.Threading;
using System.Threading.Tasks;

namespace Application.UseCase.ChatGPT.EvaluateAnswer
{
    public class GetQuestionForScoreCommandHandler : ICommandHandler<GetQuestionForScoreCommand, EvaluationResult>
    {
        private readonly IOpenAIService _openAIService;

        public GetQuestionForScoreCommandHandler(IOpenAIService openAIService)
        {
            _openAIService = openAIService;
        }

        public async Task<ErrorOr<EvaluationResult>> Handle(GetQuestionForScoreCommand request, CancellationToken cancellationToken)
        {
            return await _openAIService.GetQuestionForScoreAsync(request.Score, cancellationToken);
        }
    }
}
