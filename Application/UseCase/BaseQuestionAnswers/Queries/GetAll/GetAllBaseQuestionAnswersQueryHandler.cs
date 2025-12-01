using Domain.Common.Querying;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.BaseQuestionAnswers.Queries.GetAll;

public class GetAllBaseQuestionAnswersQueryHandler : IRequestHandler<GetAllBaseQuestionAnswersQuery, PaginatedList<BaseQuestionAnswerResponse>>
{
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;

    public GetAllBaseQuestionAnswersQueryHandler(IBaseQuestionAnswerRepository baseQuestionAnswerRepository)
    {
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
    }

    public async Task<PaginatedList<BaseQuestionAnswerResponse>> Handle(GetAllBaseQuestionAnswersQuery request, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<BaseQuestionAnswer>(bqa => true);
        // Using the strongly-typed ID property directly for ordering
        Expression<Func<BaseQuestionAnswer, object>> orderByExpression = bqa => bqa.Id;

        var totalCount = await _baseQuestionAnswerRepository.CountAsync(spec);

        spec.ApplyPaging((request.Pagination.Page - 1) * request.Pagination.PageSize, request.Pagination.PageSize);

        // Proyección directa en la consulta para mejorar el rendimiento
        Expression<Func<BaseQuestionAnswer, BaseQuestionAnswerResponse>> selector = bqa => new BaseQuestionAnswerResponse(
            bqa.Id.Value,
            bqa.EvaluationSessionId.Value,
            bqa.BaseQuestionId.Value,
            bqa.Score != null ? bqa.Score.Value : (int?)null,
            bqa.StudentAnswer != null ? bqa.StudentAnswer.Value : null,
            bqa.IsDeleted
        );

        return await _baseQuestionAnswerRepository.GetProjectedFilteredPaginatedAsync(
            spec.Criteria,
            orderByExpression,
            true, // isAscending
            spec.Skip,
            spec.Take,
            selector,
            cancellationToken);
    }
}
