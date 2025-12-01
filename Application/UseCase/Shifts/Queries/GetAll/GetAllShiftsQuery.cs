using Domain.Common.Querying;

namespace Application.UseCase.Shifts.Queries.GetAll;

public record GetAllShiftsQuery(PaginationParameters Pagination) : IRequest<PaginatedList<ShiftResponse>>;

public record ShiftResponse(
    Guid Id,
    string Name,
    bool IsDeleted
);
