using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Shifts.Commands.Update;

public class UpdateShiftCommandHandler : IRequestHandler<UpdateShiftCommand, ErrorOr<Unit>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateShiftCommandHandler(IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetById(new ShiftId(request.Id));

        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        var existingShift = await _shiftRepository.GetByName(request.Name);
        if (existingShift is not null && existingShift.Id != shift.Id)
        {
            return Errors.Shift.AlreadyExists;
        }

        shift.Update(request.Name);

        _shiftRepository.Update(shift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
