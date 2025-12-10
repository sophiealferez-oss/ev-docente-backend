using Domain.Common.Querying;
using Domain.Entities;
using Domain.Entities.Professors;
using Domain.Specifications;
using Domain.Extensions;
using System.Linq.Expressions;

namespace Application.UseCase.Professors.Queries.GetProfessorShifts;

public class GetProfessorShiftsQueryHandler : IRequestHandler<GetProfessorShiftsQuery, ErrorOr<PaginatedList<ProfessorShiftResponse>>>
{
    private readonly IProfessorShiftRepository _professorShiftRepository;

    public GetProfessorShiftsQueryHandler(IProfessorShiftRepository professorShiftRepository)
    {
        _professorShiftRepository = professorShiftRepository;
    }

    public async Task<ErrorOr<PaginatedList<ProfessorShiftResponse>>> Handle(GetProfessorShiftsQuery request, CancellationToken cancellationToken)
    {
        // Crear una expresión lambda que combine todos los filtros necesarios
        Expression<Func<Domain.Entities.ProfessorShift, bool>> criteria = ps => true;

        // Aplicar filtros si es necesario
        if (request.Filters?.ProfessorId.HasValue == true)
        {
            var professorId = request.Filters.ProfessorId.Value; // Captura para evitar problemas con el cierre
            criteria = criteria.And(ps => ps.ProfessorId.Value == professorId);
        }

        if (request.Filters?.ShiftId.HasValue == true)
        {
            var shiftId = request.Filters.ShiftId.Value; // Captura para evitar problemas con el cierre
            criteria = criteria.And(ps => ps.ShiftId.Value == shiftId);
        }

        var spec = new BaseSpecification<Domain.Entities.ProfessorShift>(criteria);

        var totalCount = await _professorShiftRepository.CountAsync(spec, cancellationToken);

        spec.AddInclude(ps => ps.Professor);
        spec.AddInclude(ps => ps.Shift);
        spec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var professorShifts = await _professorShiftRepository.FindAsync(spec, cancellationToken);

        var professorShiftResponses = professorShifts.Select(ps => new ProfessorShiftResponse
        {
            Id = ps.Id.Value,
            ProfessorId = ps.ProfessorId.Value,
            ShiftId = ps.ShiftId.Value,
            ProfessorFullName = ps.Professor.FullName,
            ShiftName = ps.Shift.Name
        }).ToList();

        return new PaginatedList<ProfessorShiftResponse>(
            professorShiftResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}