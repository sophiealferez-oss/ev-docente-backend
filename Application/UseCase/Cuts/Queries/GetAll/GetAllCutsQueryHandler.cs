using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Cuts;
using Domain.Entities.Subjects;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.Cuts.Queries.GetAll;

public class GetAllCutsQueryHandler : IRequestHandler<GetAllCutsQuery, PaginatedList<CutResponse>>
{
    private readonly ICutRepository _cutRepository;

    public GetAllCutsQueryHandler(ICutRepository cutRepository)
    {
        _cutRepository = cutRepository;
    }

    public async Task<PaginatedList<CutResponse>> Handle(GetAllCutsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new CutFilterParameters();
        Expression<Func<Cut, bool>> predicate = c => true;

        predicate = predicate.ApplyStateFilter(filters.State, c => c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim();
            predicate = predicate.And(c => c.CutNumber.ToString().Contains(searchTerm));
        }

        if (filters.ModuleSubjectId.HasValue)
        {
            var moduleSubjectId = new ModuleSubjectId(filters.ModuleSubjectId.Value);
            predicate = predicate.And(c => c.ModuleSubjectId == moduleSubjectId);
        }


        var countSpec = new BaseSpecification<Cut>(predicate);
        var totalCount = await _cutRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<Cut>(predicate);
        dataSpec.AddOrderBy(c => c.CutNumber);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var cuts = await _cutRepository.FindAsync(dataSpec);

        var cutResponses = cuts.Select(c => new CutResponse(
            c.Id.Value,
            c.ModuleSubjectId.Value,
            c.CutNumber,
            c.IsDeleted
        )).ToList();

        return new PaginatedList<CutResponse>(
            cutResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
