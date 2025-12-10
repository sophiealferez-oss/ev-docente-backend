using Domain.Common.Querying;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.Cuts.Queries.GetAll;

public record GetAllCutsQuery(
    PaginationParameters Pagination,
    CutFilterParameters? Filters = null) : IRequest<PaginatedList<CutResponse>>;

public record CutFilterParameters(
    Guid? ModuleSubjectId = null,
    string? Search = null,
    string? State = null
);

public record CutResponse(
    Guid Id,
    Guid ModuleSubjectId,
    int CutNumber,
    bool IsDeleted
);
