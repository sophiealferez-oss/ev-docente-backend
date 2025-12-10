using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Domain.DomainErrors;
using Domain.Specifications.Subjects; // Added for SubjectByModuleIdAndNameSpecification

namespace Application.UseCase.Subjects.Commands.Create;

public class CreateSubjectCommandHandler : IRequestHandler<CreateSubjectCommand, ErrorOr<Guid>>
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSubjectCommandHandler(ISubjectRepository subjectRepository, IModuleRepository moduleRepository, IUnitOfWork unitOfWork)
    {
        _subjectRepository = subjectRepository;
        _moduleRepository = moduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateSubjectCommand request, CancellationToken cancellationToken)
    {
        var module = await _moduleRepository.GetById(new ModuleId(request.ModuleId));
        if (module is null)
        {
            return Errors.Module.NotFound;
        }

        var subjectsCount = await _subjectRepository.CountByModuleIdAsync(new ModuleId(request.ModuleId));
        if (subjectsCount >= 4)
        {
            return Errors.Subject.MaxSubjectsPerModuleExceeded;
        }

        // Check for duplicate subject name within the same module
        var existingSubjectWithName = await _subjectRepository.FirstOrDefaultAsync(
            new SubjectByModuleIdAndNameSpecification(
                new ModuleId(request.ModuleId),
                request.Name!));

        if (existingSubjectWithName is not null)
        {
            return Errors.Subject.NameAlreadyExists;
        }

        var subject = new Subject(
            new SubjectId(Guid.NewGuid()),
            new ModuleId(request.ModuleId),
            request.Name
        );

        _subjectRepository.Add(subject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return subject.Id.Value;
    }
}
