using Application.UseCase.Shifts.Queries.GetAll;
using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Shifts;
using Domain.Specifications;
using MediatR;

namespace Application.UseCase.Shifts.Queries.GetAll;

public class GetAllShiftsQueryHandler : IRequestHandler<GetAllShiftsQuery, PaginatedList<ShiftResponse>>
{
    private readonly IShiftRepository _shiftRepository;

    public GetAllShiftsQueryHandler(IShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public async Task<PaginatedList<ShiftResponse>> Handle(GetAllShiftsQuery request, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<Shift>(s => true);

        var totalCount = await _shiftRepository.CountAsync(spec);

        spec.ApplyPaging((request.Pagination.Page - 1) * request.Pagination.PageSize, request.Pagination.PageSize);

        var shifts = await _shiftRepository.FindAsync(spec);

        var shiftResponses = shifts.Select(s => new ShiftResponse(
            s.Id.Value,
            s.Name,
            s.IsDeleted // Added
        )).ToList();

        return new PaginatedList<ShiftResponse>(
            shiftResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
