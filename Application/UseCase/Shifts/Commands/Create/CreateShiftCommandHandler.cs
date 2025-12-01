using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Shifts.Commands.Create;

public class CreateShiftCommandHandler : IRequestHandler<CreateShiftCommand, ErrorOr<Guid>>
{
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateShiftCommandHandler(IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateShiftCommand request, CancellationToken cancellationToken)
    {
        var existingShift = await _shiftRepository.GetByName(request.Name);
        if (existingShift is not null)
        {
            return Errors.Shift.AlreadyExists;
        }

        var shift = new Shift(
            new ShiftId(Guid.NewGuid()),
            request.Name
        );

        _shiftRepository.Add(shift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return shift.Id.Value;
    }
}
