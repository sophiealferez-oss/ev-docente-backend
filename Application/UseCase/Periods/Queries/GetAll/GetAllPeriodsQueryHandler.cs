using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Periods;
using Domain.Entities.Programs;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.Periods.Queries.GetAll;

public class GetAllPeriodsQueryHandler : IRequestHandler<GetAllPeriodsQuery, PaginatedList<PeriodResponse>>
{
    private readonly IPeriodRepository _periodRepository;

    public GetAllPeriodsQueryHandler(IPeriodRepository periodRepository)
    {
        _periodRepository = periodRepository;
    }

    public async Task<PaginatedList<PeriodResponse>> Handle(GetAllPeriodsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<Period, bool>> predicate = p => true;

        predicate = predicate.ApplyStateFilter(filters.State, p => p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim();
            predicate = predicate.And(p => p.PeriodNumber.ToString().Contains(searchTerm));
        }

        if (filters.ProgramId.HasValue)
        {
            var programId = new ProgramId(filters.ProgramId.Value);
            predicate = predicate.And(p => p.ProgramId == programId);
        }


        var countSpec = new BaseSpecification<Period>(predicate);
        var totalCount = await _periodRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<Period>(predicate);
        dataSpec.AddOrderBy(p => p.CreatedAt);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var periods = await _periodRepository.FindAsync(dataSpec);

        var periodResponses = periods.Select(p => new PeriodResponse(
            p.Id.Value,
            p.ProgramId.Value,
            p.PeriodNumber,
            p.IsDeleted // Added
        )).ToList();

        return new PaginatedList<PeriodResponse>(
            periodResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
