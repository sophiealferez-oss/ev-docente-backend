using Domain.Common.Querying;
using Application.UseCase.ModuleSubjects.Responses;

namespace Application.UseCase.ModuleSubjects.Queries.GetAll;

public record GetAllModuleSubjectsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<ModuleSubjectResponse>>;