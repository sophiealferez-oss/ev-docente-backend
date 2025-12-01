using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.BaseQuestions;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.BaseQuestions.Queries.GetAll;

public class GetAllBaseQuestionsQueryHandler : IRequestHandler<GetAllBaseQuestionsQuery, PaginatedList<BaseQuestionResponse>>
{
    private readonly IBaseQuestionRepository _baseQuestionRepository;

    public GetAllBaseQuestionsQueryHandler(IBaseQuestionRepository baseQuestionRepository)
    {
        _baseQuestionRepository = baseQuestionRepository;
    }

    public async Task<PaginatedList<BaseQuestionResponse>> Handle(GetAllBaseQuestionsQuery request, CancellationToken cancellationToken)
    {
        // Filter out deleted questions and handle default pagination
        var page = request.Pagination.Page <= 0 ? 1 : request.Pagination.Page;
        var pageSize = request.Pagination.PageSize <= 0 ? 100 : request.Pagination.PageSize;
        var filters = request.Filters ?? new FilterParameters();

        Expression<Func<BaseQuestion, bool>> predicate = bq => true;

        predicate = predicate.ApplyStateFilter(filters.State, bq => bq.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(bq => bq.StatementValue.ToLower().Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(filters.Code) &&
            Enum.TryParse<QuestionType>(filters.Code, true, out var questionType))
        {
            predicate = predicate.And(bq => bq.QuestionType == questionType);
        }


        var countSpec = new BaseSpecification<BaseQuestion>(predicate);
        var totalCount = await _baseQuestionRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<BaseQuestion>(predicate);
        dataSpec.AddOrderBy(bq => bq.Order);
        dataSpec.ApplyPaging((page - 1) * pageSize, pageSize);

        var baseQuestions = await _baseQuestionRepository.FindAsync(dataSpec);

        var baseQuestionResponses = baseQuestions.Select(bq => new BaseQuestionResponse(
            bq.Id.Value,
            bq.Statement.Value,
            bq.IsDeleted // Added
        )).ToList();

        return new PaginatedList<BaseQuestionResponse>(
            baseQuestionResponses,
            totalCount,
            page,
            pageSize
        );
    }
}
