using Domain.Entities.Professors;
using Domain.DomainErrors;
using Domain.ValueObjects;
using ErrorOr;

namespace Application.UseCase.Professors.Commands.RemoveShift;

public class RemoveProfessorShiftCommandHandler : IRequestHandler<RemoveProfessorShiftCommand, ErrorOr<bool>>
{
    private readonly IProfessorShiftRepository _professorShiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveProfessorShiftCommandHandler(IProfessorShiftRepository professorShiftRepository, IUnitOfWork unitOfWork)
    {
        _professorShiftRepository = professorShiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<bool>> Handle(RemoveProfessorShiftCommand request, CancellationToken cancellationToken)
    {
        var professorShiftId = ProfessorShiftId.Create(request.ProfessorShiftId);
        var professorShift = await _professorShiftRepository.GetByIdAsync(professorShiftId, cancellationToken);
        if (professorShift is null)
        {
            return Errors.ProfessorShift.NotFound;
        }

        _professorShiftRepository.Remove(professorShift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}