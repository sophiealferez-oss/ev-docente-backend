using Domain.Common.Querying;
using Domain.Entities.CustomQuestions;
using Domain.Specifications;

namespace Application.UseCase.CustomQuestions.Queries.GetAll;

public class GetAllCustomQuestionsQueryHandler : IRequestHandler<GetAllCustomQuestionsQuery, PaginatedList<CustomQuestionResponse>>
{
    private readonly ICustomQuestionRepository _customQuestionRepository;

    public GetAllCustomQuestionsQueryHandler(ICustomQuestionRepository customQuestionRepository)
    {
        _customQuestionRepository = customQuestionRepository;
    }

    public async Task<PaginatedList<CustomQuestionResponse>> Handle(GetAllCustomQuestionsQuery request, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<CustomQuestion>(cq => true);

        var totalCount = await _customQuestionRepository.CountAsync(spec);

        spec.ApplyPaging((request.Pagination.Page - 1) * request.Pagination.PageSize, request.Pagination.PageSize);

        var customQuestions = await _customQuestionRepository.FindAsync(spec);

        var customQuestionResponses = customQuestions.Select(cq => new CustomQuestionResponse(
            cq.Id.Value,
            cq.BaseQuestionAnswerId.Value,
            cq.ProfessorId == null ? null : cq.ProfessorId.Value,
            cq.StatementCustom.Value,
            cq.IsDeleted // Added
        )).ToList();

        return new PaginatedList<CustomQuestionResponse>(
            customQuestionResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
