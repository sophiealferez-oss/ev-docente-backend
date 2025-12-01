using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Shifts.Commands.Delete;

public class DeleteShiftCommandHandler : IRequestHandler<DeleteShiftCommand, ErrorOr<Unit>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteShiftCommandHandler(IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteShiftCommand request, CancellationToken cancellationToken)
    {
        var shift = await _shiftRepository.GetById(new ShiftId(request.Id));

        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        shift.SoftDelete();

        _shiftRepository.Update(shift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
