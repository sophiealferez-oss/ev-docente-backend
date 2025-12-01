using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Shifts.Queries.GetById;

public class GetShiftByIdQueryHandler : IRequestHandler<GetShiftByIdQuery, ErrorOr<ShiftResponse>>
{
    private readonly IShiftRepository _shiftRepository;

    public GetShiftByIdQueryHandler(IShiftRepository shiftRepository)
    {
        _shiftRepository = shiftRepository;
    }

    public async Task<ErrorOr<ShiftResponse>> Handle(GetShiftByIdQuery request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetById(new ShiftId(request.Id));

        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        return new ShiftResponse(
            shift.Id.Value,
            shift.Name,
            shift.IsDeleted // Added
        );
    }
}
