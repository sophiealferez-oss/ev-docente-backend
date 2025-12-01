
using Domain.Common.Querying;

namespace Application.UseCase.Subjects.Queries.GetAll;

public record GetAllSubjectsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<SubjectResponse>>;

public record SubjectResponse(
    Guid Id,
    Guid ModuleId,
    int SubjectNumber,
    string? Name,
    bool IsDeleted
);
