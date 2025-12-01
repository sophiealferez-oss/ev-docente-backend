using Domain.Common.Querying;

namespace Application.UseCase.SubjectSummaries.Queries.GetAllSubjectSummaries;

public record GetAllSubjectSummariesQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<SubjectSummaryResponse>>;