using Domain.Entities.BaseQuestionAnswers;
using Domain.DomainErrors;

namespace Application.UseCase.BaseQuestionAnswers.Queries.GetById;

public class GetBaseQuestionAnswerByIdQueryHandler : IRequestHandler<GetBaseQuestionAnswerByIdQuery, ErrorOr<BaseQuestionAnswerResponse>>
{
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;

    public GetBaseQuestionAnswerByIdQueryHandler(IBaseQuestionAnswerRepository baseQuestionAnswerRepository)
    {
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
    }

    public async Task<ErrorOr<BaseQuestionAnswerResponse>> Handle(GetBaseQuestionAnswerByIdQuery request, CancellationToken cancellationToken)
    {
        var baseQuestionAnswer = await _baseQuestionAnswerRepository.GetById(new BaseQuestionAnswerId(request.Id));

        if (baseQuestionAnswer is null)
        {
            return Errors.BaseQuestionAnswer.NotFound;
        }

            return new BaseQuestionAnswerResponse(
                baseQuestionAnswer.Id.Value,
                baseQuestionAnswer.EvaluationSessionId.Value,
                baseQuestionAnswer.BaseQuestionId.Value,
                baseQuestionAnswer.Score?.Value,
                baseQuestionAnswer.StudentAnswer?.Value,
                baseQuestionAnswer.IsDeleted
            );
    }
}
