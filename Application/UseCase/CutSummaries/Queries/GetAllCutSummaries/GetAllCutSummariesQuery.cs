using Domain.Common.Querying;

namespace Application.UseCase.CutSummaries.Queries.GetAllCutSummaries;

public record GetAllCutSummariesQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<CutSummaryResponse>>;