using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Professors;
using Domain.Entities.ModuleSubjects;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.ProfessorSubjects.Queries.GetAll;

public class GetAllProfessorSubjectsQueryHandler : IRequestHandler<GetAllProfessorSubjectsQuery, PaginatedList<ProfessorSubjectResponse>>
{
    private readonly IProfessorSubjectRepository _professorSubjectRepository;

    public GetAllProfessorSubjectsQueryHandler(IProfessorSubjectRepository professorSubjectRepository)
    {
        _professorSubjectRepository = professorSubjectRepository;
    }

    public async Task<PaginatedList<ProfessorSubjectResponse>> Handle(GetAllProfessorSubjectsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<ProfessorSubject, bool>> predicate = ps => true;

        predicate = predicate.ApplyStateFilter(filters.State, ps => ps.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(ps =>
                ps.ProfessorId.Value.ToString().ToLower().Contains(searchTerm) ||
                ps.ModuleSubjectId.Value.ToString().ToLower().Contains(searchTerm));
        }

        if (filters.ProfessorId.HasValue)
        {
            var professorId = new ProfessorId(filters.ProfessorId.Value);
            predicate = predicate.And(ps => ps.ProfessorId == professorId);
        }

        // Update to use ModuleSubjectId instead of SubjectId
        if (filters.ModuleSubjectId.HasValue)
        {
            var moduleSubjectId = new ModuleSubjectId(filters.ModuleSubjectId.Value);
            predicate = predicate.And(ps => ps.ModuleSubjectId == moduleSubjectId);
        }


        var countSpec = new BaseSpecification<ProfessorSubject>(predicate);
        var totalCount = await _professorSubjectRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<ProfessorSubject>(predicate);
        dataSpec.AddOrderBy(ps => ps.CreatedAt);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var professorSubjects = await _professorSubjectRepository.FindAsync(dataSpec);

        var professorSubjectResponses = professorSubjects.Select(ps => new ProfessorSubjectResponse(
            ps.Id.Value,
            ps.ProfessorId.Value,
            ps.ModuleSubjectId.Value,
            ps.IsDeleted // Added
        )).ToList();

        return new PaginatedList<ProfessorSubjectResponse>(
            professorSubjectResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
