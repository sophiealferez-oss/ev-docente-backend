using Domain.Entities.Professors;
using Domain.DomainErrors;

namespace Application.UseCase.Professors.Commands.Create;

public class CreateProfessorCommandHandler : IRequestHandler<CreateProfessorCommand, ErrorOr<Guid>>
{
    private readonly IProfessorRepository _professorRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProfessorCommandHandler(IProfessorRepository professorRepository, IUnitOfWork unitOfWork)
    {
        _professorRepository = professorRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateProfessorCommand request, CancellationToken cancellationToken)
    {
        var document = request.Document.Trim();

        if (await _professorRepository.AlreadyExists(document))
        {
            return Errors.Professor.DuplicateDocument;
        }


        var professor = new Professor(
            new ProfessorId(Guid.NewGuid()),
            request.FullName,
            document,
            request.Email
        );

        _professorRepository.Add(professor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return professor.Id.Value;
    }
}
