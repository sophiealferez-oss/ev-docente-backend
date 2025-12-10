using Domain.Common.Querying;

namespace Application.UseCase.ProfessorSubjects.Queries.GetAll;

public record GetAllProfessorSubjectsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<ProfessorSubjectResponse>>;

public record ProfessorSubjectResponse(
    Guid Id,
    Guid ProfessorId,
    Guid ModuleSubjectId,
    bool IsDeleted
);
