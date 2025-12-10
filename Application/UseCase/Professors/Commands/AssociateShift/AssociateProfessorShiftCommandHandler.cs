using Domain.Entities.Professors;
using Domain.Entities.Shifts;
using Domain.DomainErrors;
using ErrorOr;

namespace Application.UseCase.Professors.Commands.AssociateShift;

public class AssociateProfessorShiftCommandHandler : IRequestHandler<AssociateProfessorShiftCommand, ErrorOr<Guid>>
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IProfessorShiftRepository _professorShiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AssociateProfessorShiftCommandHandler(
        IProfessorRepository professorRepository,
        IShiftRepository shiftRepository,
        IProfessorShiftRepository professorShiftRepository,
        IUnitOfWork unitOfWork)
    {
        _professorRepository = professorRepository;
        _shiftRepository = shiftRepository;
        _professorShiftRepository = professorShiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(AssociateProfessorShiftCommand request, CancellationToken cancellationToken)
    {
        var professor = await _professorRepository.GetById(new ProfessorId(request.ProfessorId));
        if (professor is null)
        {
            return Errors.Professor.NotFound;
        }

        var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId));
        if (shift is null)
        {
            return Errors.Shift.NotFound;
        }

        // Verificar si ya existe la asociación
        var existingAssociation = await _professorShiftRepository.GetByProfessorAndShiftAsync(
            new ProfessorId(request.ProfessorId),
            new ShiftId(request.ShiftId),
            cancellationToken);

        if (existingAssociation is not null)
        {
            return Errors.ProfessorShift.AlreadyExists;
        }

        var professorShift = Domain.Entities.ProfessorShift.Create(
            new ProfessorId(request.ProfessorId),
            new ShiftId(request.ShiftId));

        _professorShiftRepository.Add(professorShift);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return professorShift.Id.Value;
    }
}