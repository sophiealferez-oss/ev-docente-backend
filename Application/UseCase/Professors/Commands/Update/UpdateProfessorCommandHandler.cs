using Domain.Entities.Professors;
using Domain.Entities.Shifts;
using Domain.DomainErrors;

namespace Application.UseCase.Professors.Commands.Update;

public class UpdateProfessorCommandHandler : IRequestHandler<UpdateProfessorCommand, ErrorOr<Unit>>
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IShiftRepository _shiftRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProfessorCommandHandler(IProfessorRepository professorRepository, IShiftRepository shiftRepository, IUnitOfWork unitOfWork)
    {
        _professorRepository = professorRepository;
        _shiftRepository = shiftRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateProfessorCommand request, CancellationToken cancellationToken)
    {
        var professor = await _professorRepository.GetById(new ProfessorId(request.Id));
        if (professor is null)
        {
            return Errors.Professor.NotFound;
        }

        var document = request.Document.Trim();

        if (!string.Equals(document, professor.Document, StringComparison.Ordinal) &&
            await _professorRepository.AlreadyExists(document))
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

        professor.Update(
            request.ShiftId.HasValue ? new ShiftId(request.ShiftId.Value) : null,
            request.FullName,
            document);

        _professorRepository.Update(professor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
