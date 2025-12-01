using Domain.Common.Querying;

namespace Application.UseCase.BaseQuestions.Queries.GetAll;

public record GetAllBaseQuestionsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<BaseQuestionResponse>>;

public record BaseQuestionResponse(
    Guid Id,
    string Statement,
    bool IsDeleted
);
