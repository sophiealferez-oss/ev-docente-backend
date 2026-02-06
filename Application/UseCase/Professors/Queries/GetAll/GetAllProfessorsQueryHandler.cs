using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Professors;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.Professors.Queries.GetAll;

public class GetAllProfessorsQueryHandler : IRequestHandler<GetAllProfessorsQuery, PaginatedList<ProfessorResponse>>
{
    private readonly IProfessorRepository _professorRepository;

    public GetAllProfessorsQueryHandler(IProfessorRepository professorRepository)
    {
        _professorRepository = professorRepository;
    }

    public async Task<PaginatedList<ProfessorResponse>> Handle(GetAllProfessorsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<Professor, bool>> predicate = p => true;

        predicate = predicate.ApplyStateFilter(filters.State, p => p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(p =>
                (p.FullName != null && p.FullName.ToLower().Contains(searchTerm)) ||
                (p.Document != null && p.Document.ToLower().Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(filters.Document))
        {
            var document = filters.Document.Trim();
            predicate = predicate.And(p => p.Document == document);
        }

        // TODO: Filtrar por turnos se hará a través de la relación ProfessorShift


        var countSpec = new BaseSpecification<Professor>(predicate);
        var totalCount = await _professorRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<Professor>(predicate);
        dataSpec.AddOrderBy(p => p.FullName ?? p.Document);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var professors = await _professorRepository.FindAsync(dataSpec);

        var professorResponses = professors.Select(p => new ProfessorResponse(
            p.Id.Value,
            null, // Ya no se almacena ShiftId directamente en Professor
            p.FullName,
            p.Document,
            p.Email,
            p.IsDeleted
        )).ToList();

        return new PaginatedList<ProfessorResponse>(
            professorResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
