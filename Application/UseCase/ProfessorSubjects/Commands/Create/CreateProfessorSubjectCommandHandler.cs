
using Domain.Entities.Professors;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Subjects;
using Domain.DomainErrors;

namespace Application.UseCase.ProfessorSubjects.Commands.Create;

public class CreateProfessorSubjectCommandHandler : IRequestHandler<CreateProfessorSubjectCommand, ErrorOr<Guid>>
{
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProfessorSubjectCommandHandler(IProfessorSubjectRepository professorSubjectRepository, IProfessorRepository professorRepository, ISubjectRepository subjectRepository, IUnitOfWork unitOfWork)
    {
        _professorSubjectRepository = professorSubjectRepository;
        _professorRepository = professorRepository;
        _subjectRepository = subjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateProfessorSubjectCommand request, CancellationToken cancellationToken)
    {
        var professor = await _professorRepository.GetById(new ProfessorId(request.ProfessorId));
        if (professor is null)
        {
            return Errors.Professor.NotFound;
        }

        // Assuming Professor entity has an IsDeleted property
        if (professor.IsDeleted) // This line assumes 'IsDeleted' property exists on Professor entity
        {
            return Errors.Professor.ProfessorIsDeleted;
        }

        var subject = await _subjectRepository.GetById(new SubjectId(request.SubjectId));
        if (subject is null)
        {
            return Errors.Subject.NotFound;
        }

        var existingProfessorSubject = await _professorSubjectRepository.GetByProfessorIdAndSubjectId(new ProfessorId(request.ProfessorId), new SubjectId(request.SubjectId));
        if (existingProfessorSubject is not null)
        {
            return Errors.ProfessorSubject.AlreadyExists;
        }

        var professorSubject = new ProfessorSubject(
            new ProfessorSubjectId(Guid.NewGuid()),
            new ProfessorId(request.ProfessorId),
            new SubjectId(request.SubjectId)
        );

        _professorSubjectRepository.Add(professorSubject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return professorSubject.Id.Value;
    }
}
