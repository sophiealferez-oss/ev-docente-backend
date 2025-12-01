using Domain.Common.Querying;

namespace Application.UseCase.Programs.Queries.GetAll;

public record GetAllProgramsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<ProgramResponse>>;

public record ProgramResponse(
    Guid Id,
    Guid ProgramTypeId,
    string Name,
    int TotalPeriods,
    bool IsDeleted
);
