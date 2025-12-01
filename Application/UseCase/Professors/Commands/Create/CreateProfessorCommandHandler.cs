using Domain.Entities.Professors;
using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Professors.Commands.Create;

public class CreateProfessorCommandHandler : IRequestHandler<CreateProfessorCommand, ErrorOr<Guid>>
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProfessorCommandHandler(IProfessorRepository professorRepository, IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _professorRepository = professorRepository;
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateProfessorCommand request, CancellationToken cancellationToken)
    {
        var document = request.Document.Trim();

        if (await _professorRepository.AlreadyExists(document))
        {
            return Errors.Professor.DuplicateDocument;
        }

        if (request.ShiftId.HasValue)
        {
            var shift = await _shiftRepository.GetById(new ShiftId(request.ShiftId.Value));
            if (shift is null)
            {
                return Errors.Shift.NotFound;
            }
        }

        var professor = new Professor(
            new ProfessorId(Guid.NewGuid()),
            request.ShiftId.HasValue ? new ShiftId(request.ShiftId.Value) : null,
            request.FullName,
            document
        );

        _professorRepository.Add(professor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return professor.Id.Value;
    }
}
