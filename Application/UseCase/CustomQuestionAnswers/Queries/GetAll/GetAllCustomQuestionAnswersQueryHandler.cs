using Domain.Common.Querying;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Specifications;

namespace Application.UseCase.CustomQuestionAnswers.Queries.GetAll;

public class GetAllCustomQuestionAnswersQueryHandler : IRequestHandler<GetAllCustomQuestionAnswersQuery, PaginatedList<CustomQuestionAnswerResponse>>
{
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;

    public GetAllCustomQuestionAnswersQueryHandler(ICustomQuestionAnswerRepository customQuestionAnswerRepository)
    {
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
    }

    public async Task<PaginatedList<CustomQuestionAnswerResponse>> Handle(GetAllCustomQuestionAnswersQuery request, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<CustomQuestionAnswer>(cqa => true);

        var totalCount = await _customQuestionAnswerRepository.CountAsync(spec);

        spec.ApplyPaging((request.Pagination.Page - 1) * request.Pagination.PageSize, request.Pagination.PageSize);

        var customQuestionAnswers = await _customQuestionAnswerRepository.FindAsync(spec);

        var customQuestionAnswerResponses = customQuestionAnswers.Select(cqa => new CustomQuestionAnswerResponse(
            cqa.Id.Value,
            cqa.EvaluationSessionId.Value,
            cqa.CustomQuestionId.Value,
            cqa.StudentAnswer?.Value,
            cqa.IsDeleted // Added
        )).ToList();

        return new PaginatedList<CustomQuestionAnswerResponse>(
            customQuestionAnswerResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
