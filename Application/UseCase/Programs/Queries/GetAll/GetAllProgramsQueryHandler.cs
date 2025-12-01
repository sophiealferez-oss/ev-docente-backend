using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Programs;
using Domain.Entities.ProgramTypes;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.Programs.Queries.GetAll;

public class GetAllProgramsQueryHandler : IRequestHandler<GetAllProgramsQuery, PaginatedList<ProgramResponse>>
{
    private readonly IProgramRepository _programRepository;

    public GetAllProgramsQueryHandler(IProgramRepository programRepository)
    {
        _programRepository = programRepository;
    }

    public async Task<PaginatedList<ProgramResponse>> Handle(GetAllProgramsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<Program, bool>> predicate = c => true;

        predicate = predicate.ApplyStateFilter(filters.State, c => c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(c => c.Name.ToLower().Contains(searchTerm));
        }

        if (filters.ProgramTypeId.HasValue)
        {
            var programTypeId = new ProgramTypeId(filters.ProgramTypeId.Value);
            predicate = predicate.And(c => c.ProgramTypeId == programTypeId);
        }


        var countSpec = new BaseSpecification<Program>(predicate);
        var totalCount = await _programRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<Program>(predicate);
        dataSpec.AddOrderBy(c => c.Name);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var programs = await _programRepository.FindAsync(dataSpec);

        var programResponses = programs.Select(c => new ProgramResponse(
            c.Id.Value,
            c.ProgramTypeId.Value,
            c.Name,
            c.TotalPeriods,
            c.IsDeleted // Added
        )).ToList();

        return new PaginatedList<ProgramResponse>(
            programResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
