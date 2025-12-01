
using Domain.Common.Querying;

namespace Application.UseCase.Modules.Queries.GetAll;

public record GetAllModulesQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<ModuleResponse>>;

public record ModuleResponse(
    Guid Id,
    Guid PeriodId,
    int ModuleNumber,
    bool IsDeleted
);
