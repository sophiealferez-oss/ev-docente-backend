using Domain.Common.Querying;

namespace Application.UseCase.Cuts.Queries.GetAll;

public record GetAllCutsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<CutResponse>>;

public record CutResponse(
    Guid Id,
    Guid SubjectId,
    int CutNumber,
    bool IsDeleted
);
