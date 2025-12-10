using Domain.Entities.ModuleSubjects;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;
using Domain.DomainErrors;
using Domain.Abstractions;

namespace Application.UseCase.ModuleSubjects.Commands.Create;

public class CreateModuleSubjectCommandHandler : IRequestHandler<CreateModuleSubjectCommand, ErrorOr<Guid>>
{
    private readonly IModuleSubjectRepository _moduleSubjectRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateModuleSubjectCommandHandler(
        IModuleSubjectRepository moduleSubjectRepository,
        ISubjectRepository subjectRepository,
        IModuleRepository moduleRepository,
        IUnitOfWork unitOfWork)
    {
        _moduleSubjectRepository = moduleSubjectRepository;
        _subjectRepository = subjectRepository;
        _moduleRepository = moduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateModuleSubjectCommand request, CancellationToken cancellationToken)
    {
        var subject = await _subjectRepository.GetByIdAsync(new SubjectId(request.SubjectId), cancellationToken);
        if (subject is null)
        {
            return Errors.Subject.NotFound;
        }

        if (subject.IsDeleted)
        {
            return Errors.Subject.SubjectIsDeleted;
        }

        var module = await _moduleRepository.GetByIdAsync(new ModuleId(request.ModuleId), cancellationToken);
        if (module is null)
        {
            return Errors.Module.NotFound;
        }

        if (module.IsDeleted)
        {
            return Errors.Module.ModuleIsDeleted;
        }

        // Check if the maximum number of unique subjects per module has been exceeded
        var uniqueSubjectsCount = await _moduleSubjectRepository.CountUniqueSubjectsByModuleIdAsync(new ModuleId(request.ModuleId), cancellationToken);
        if (uniqueSubjectsCount >= 4)
        {
            return Errors.ModuleSubject.MaxModuleSubjectsPerModuleExceeded;
        }

        // Check if a ModuleSubject with the same ModuleId, SubjectNumber and SubjectId already exists
        var existingModuleSubject = await _moduleSubjectRepository.GetByModuleIdAndSubjectNumberAndSubjectId(
            new ModuleId(request.ModuleId),
            request.SubjectNumber,
            new SubjectId(request.SubjectId),
            cancellationToken);

        if (existingModuleSubject is not null)
        {
            return Errors.ModuleSubject.AlreadyExists;
        }

        var moduleSubject = new ModuleSubject(
            new ModuleSubjectId(Guid.NewGuid()),
            new SubjectId(request.SubjectId),
            new ModuleId(request.ModuleId),
            request.SubjectNumber
        );

        _moduleSubjectRepository.Add(moduleSubject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return moduleSubject.Id.Value;
    }
}