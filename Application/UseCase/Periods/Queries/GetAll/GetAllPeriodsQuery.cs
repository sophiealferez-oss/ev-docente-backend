using Domain.Common.Querying;

namespace Application.UseCase.Periods.Queries.GetAll;

public record GetAllPeriodsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<PeriodResponse>>;

public record PeriodResponse(
    Guid Id,
    Guid ProgramId,
    int PeriodNumber,
    bool IsDeleted
);
