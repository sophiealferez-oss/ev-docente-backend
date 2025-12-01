using Domain.Common.Querying;

namespace Application.UseCase.Students.Queries.GetAll;

public record GetAllStudentsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<StudentResponse>>;

public record StudentResponse(
    Guid Id,
    Guid? ShiftId,
    string? Document,
    string? PhoneNumber,
    string? FullName,
    bool IsDeleted
);
