using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;
using Application.UseCase.ModuleSubjects.Responses;

namespace Application.UseCase.ModuleSubjects.Queries.GetAll;

public class GetAllModuleSubjectsQueryHandler : IRequestHandler<GetAllModuleSubjectsQuery, PaginatedList<ModuleSubjectResponse>>
{
    private readonly IModuleSubjectRepository _moduleSubjectRepository;

    public GetAllModuleSubjectsQueryHandler(IModuleSubjectRepository moduleSubjectRepository)
    {
        _moduleSubjectRepository = moduleSubjectRepository;
    }

    public async Task<PaginatedList<ModuleSubjectResponse>> Handle(GetAllModuleSubjectsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<ModuleSubject, bool>> predicate = ms => true;

        predicate = predicate.ApplyStateFilter(filters.State, ms => ms.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(ms =>
                ms.SubjectId.Value.ToString().ToLower().Contains(searchTerm) ||
                (ms.Subject.Name ?? "").ToLower().Contains(searchTerm) ||
                ms.ModuleId.Value.ToString().ToLower().Contains(searchTerm) ||
                ms.SubjectNumber.ToString().ToLower().Contains(searchTerm));
        }

        if (filters.SubjectId.HasValue)
        {
            var subjectId = new SubjectId(filters.SubjectId.Value);
            predicate = predicate.And(ms => ms.SubjectId == subjectId);
        }

        if (filters.ModuleId.HasValue)
        {
            var moduleId = new ModuleId(filters.ModuleId.Value);
            predicate = predicate.And(ms => ms.ModuleId == moduleId);
        }

        if (filters.ModuleSubjectId.HasValue)
        {
            var moduleSubjectId = new ModuleSubjectId(filters.ModuleSubjectId.Value);
            predicate = predicate.And(ms => ms.Id == moduleSubjectId);
        }

        var countSpec = new BaseSpecification<ModuleSubject>(predicate);
        var totalCount = await _moduleSubjectRepository.CountAsync(countSpec, cancellationToken);

        var dataSpec = new BaseSpecification<ModuleSubject>(predicate);
        dataSpec.AddInclude(ms => ms.Subject);
        dataSpec.AddInclude(ms => ms.Module);
        dataSpec.AddOrderBy(ms => ms.SubjectNumber);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var moduleSubjects = await _moduleSubjectRepository.FindAsync(dataSpec, cancellationToken);

        var moduleSubjectResponses = moduleSubjects.Select(ms => new ModuleSubjectResponse(
            ms.Id.Value,
            ms.SubjectId.Value,
            ms.Subject.Name,
            ms.ModuleId.Value,
            ms.SubjectNumber,
            ms.IsDeleted
        )).ToList();

        return new PaginatedList<ModuleSubjectResponse>(
            moduleSubjectResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}