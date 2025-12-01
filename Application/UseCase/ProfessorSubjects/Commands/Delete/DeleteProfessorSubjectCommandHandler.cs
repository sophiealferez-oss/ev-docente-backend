using Domain.Entities.ProfessorSubjects;
using Domain.DomainErrors;

namespace Application.UseCase.ProfessorSubjects.Commands.Delete;

public class DeleteProfessorSubjectCommandHandler : IRequestHandler<DeleteProfessorSubjectCommand, ErrorOr<Unit>>
{
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProfessorSubjectCommandHandler(IProfessorSubjectRepository professorSubjectRepository, IUnitOfWork unitOfWork)
    {
        _professorSubjectRepository = professorSubjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteProfessorSubjectCommand request, CancellationToken cancellationToken)
    {
        var professorSubject = await _professorSubjectRepository.GetById(new ProfessorSubjectId(request.Id));

        if (professorSubject is null)
        {
            return Errors.ProfessorSubject.NotFound;
        }

        professorSubject.SoftDelete();

        _professorSubjectRepository.Update(professorSubject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
