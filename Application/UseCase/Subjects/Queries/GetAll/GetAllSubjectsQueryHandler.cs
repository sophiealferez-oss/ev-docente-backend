using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.Subjects.Queries.GetAll;

public class GetAllSubjectsQueryHandler : IRequestHandler<GetAllSubjectsQuery, PaginatedList<SubjectResponse>>
{
    private readonly ISubjectRepository _subjectRepository;

    public GetAllSubjectsQueryHandler(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task<PaginatedList<SubjectResponse>> Handle(GetAllSubjectsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<Subject, bool>> predicate = s => true;

        predicate = predicate.ApplyStateFilter(filters.State, s => s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(s =>
                (s.Name != null && s.Name.ToLower().Contains(searchTerm)) ||
                s.SubjectNumber.ToString().Contains(searchTerm));
        }

        if (filters.ModuleId.HasValue)
        {
            var moduleId = new ModuleId(filters.ModuleId.Value);
            predicate = predicate.And(s => s.ModuleId == moduleId);
        }


        var countSpec = new BaseSpecification<Subject>(predicate);
        var totalCount = await _subjectRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<Subject>(predicate);
        dataSpec.AddOrderBy(s => s.Name ?? s.SubjectNumber.ToString());
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var subjects = await _subjectRepository.FindAsync(dataSpec);

        var subjectResponses = subjects.Select(s => new SubjectResponse(
            s.Id.Value,
            s.ModuleId.Value,
            s.SubjectNumber,
            s.Name,
            s.IsDeleted // Added
        )).ToList();

        return new PaginatedList<SubjectResponse>(
            subjectResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
