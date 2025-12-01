using Domain.Common.Querying;

namespace Application.UseCase.ProgramTypes.Queries.GetAll;

public record GetAllProgramTypesQuery(PaginationParameters Pagination) : IRequest<PaginatedList<ProgramTypeResponse>>;

public record ProgramTypeResponse(
    Guid Id,
    string Code,
    bool IsDeleted
);
