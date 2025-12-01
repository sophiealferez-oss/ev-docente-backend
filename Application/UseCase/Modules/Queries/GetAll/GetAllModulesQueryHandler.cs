using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.Modules.Queries.GetAll;

public class GetAllModulesQueryHandler : IRequestHandler<GetAllModulesQuery, PaginatedList<ModuleResponse>>
{
    private readonly IModuleRepository _moduleRepository;

    public GetAllModulesQueryHandler(IModuleRepository moduleRepository)
    {
        _moduleRepository = moduleRepository;
    }

    public async Task<PaginatedList<ModuleResponse>> Handle(GetAllModulesQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<Module, bool>> predicate = m => true;

        predicate = predicate.ApplyStateFilter(filters.State, m => m.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim();
            predicate = predicate.And(m => m.ModuleNumber.ToString().Contains(searchTerm));
        }

        if (filters.PeriodId.HasValue)
        {
            var periodId = new PeriodId(filters.PeriodId.Value);
            predicate = predicate.And(m => m.PeriodId == periodId);
        }


        var countSpec = new BaseSpecification<Module>(predicate);
        var totalCount = await _moduleRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<Module>(predicate);
        dataSpec.AddOrderBy(m => m.ModuleNumber);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var modules = await _moduleRepository.FindAsync(dataSpec);

        var moduleResponses = modules.Select(m => new ModuleResponse(
            m.Id.Value,
            m.PeriodId.Value,
            m.ModuleNumber,
            m.IsDeleted // Added
        )).ToList();

        return new PaginatedList<ModuleResponse>(
            moduleResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
