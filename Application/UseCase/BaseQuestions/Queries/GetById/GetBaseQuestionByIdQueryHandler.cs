using Domain.DomainErrors;
using Domain.Entities.BaseQuestions;

namespace Application.UseCase.BaseQuestions.Queries.GetById;

public class GetBaseQuestionByIdQueryHandler : IRequestHandler<GetBaseQuestionByIdQuery, ErrorOr<BaseQuestionResponse>>
{
    private readonly IBaseQuestionRepository _baseQuestionRepository;

    public GetBaseQuestionByIdQueryHandler(IBaseQuestionRepository baseQuestionRepository)
    {
        _baseQuestionRepository = baseQuestionRepository;
    }

    public async Task<ErrorOr<BaseQuestionResponse>> Handle(GetBaseQuestionByIdQuery request, CancellationToken cancellationToken)
    {
        var question = await _baseQuestionRepository.GetById(new BaseQuestionId(request.Id));

        if (question is null)
        {
            return Errors.BaseQuestion.NotFound;
        }

        return new BaseQuestionResponse(
            question.Id.Value,
            question.Statement.Value,
            question.IsDeleted // Added
        );
    }
}
