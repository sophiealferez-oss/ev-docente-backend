using Domain.Common.Querying;

namespace Application.UseCase.Professors.Queries.GetAll;

public record GetAllProfessorsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<ProfessorResponse>>;

public record ProfessorResponse(
    Guid Id,
    Guid? ShiftId,
    string? FullName,
    string? Document,
    string? Email,
    bool IsDeleted
);
