
using Domain.Entities.Professors;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.ModuleSubjects;
using Domain.DomainErrors;

namespace Application.UseCase.ProfessorSubjects.Commands.Create;

public class CreateProfessorSubjectCommandHandler : IRequestHandler<CreateProfessorSubjectCommand, ErrorOr<Guid>>
{
    private readonly IProfessorSubjectRepository _professorSubjectRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly IModuleSubjectRepository _moduleSubjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProfessorSubjectCommandHandler(IProfessorSubjectRepository professorSubjectRepository, IProfessorRepository professorRepository, IModuleSubjectRepository moduleSubjectRepository, IUnitOfWork unitOfWork)
    {
        _professorSubjectRepository = professorSubjectRepository;
        _professorRepository = professorRepository;
        _moduleSubjectRepository = moduleSubjectRepository;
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

        var moduleSubject = await _moduleSubjectRepository.GetByIdAsync(new ModuleSubjectId(request.ModuleSubjectId), cancellationToken);
        if (moduleSubject is null)
        {
            return Errors.ModuleSubject.NotFound;
        }

        // Contar registros activos existentes (permite duplicados una sola vez)
        var activeCount = await _professorSubjectRepository.CountActiveByProfessorIdAndModuleSubjectId(
            new ProfessorId(request.ProfessorId), 
            new ModuleSubjectId(request.ModuleSubjectId), 
            cancellationToken);
        
        // Permitir máximo 2 registros activos (1 original + 1 duplicado)
        if (activeCount >= 2)
        {
            return Errors.ProfessorSubject.AlreadyExists;
        }

        var professorSubject = new ProfessorSubject(
            new ProfessorSubjectId(Guid.NewGuid()),
            new ProfessorId(request.ProfessorId),
            new ModuleSubjectId(request.ModuleSubjectId)
        );

        _professorSubjectRepository.Add(professorSubject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return professorSubject.Id.Value;
    }
}
