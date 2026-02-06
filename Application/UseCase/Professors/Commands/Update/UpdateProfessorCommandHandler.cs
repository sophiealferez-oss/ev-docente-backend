using Domain.Entities.Professors;
using Domain.DomainErrors;

namespace Application.UseCase.Professors.Commands.Update;

public class UpdateProfessorCommandHandler : IRequestHandler<UpdateProfessorCommand, ErrorOr<Unit>>
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProfessorCommandHandler(IProfessorRepository professorRepository, IUnitOfWork unitOfWork)
    {
        _professorRepository = professorRepository;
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

        professor.Update(
            request.FullName,
            document,
            request.Email);

        _professorRepository.Update(professor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
