using Domain.Entities.Subjects;
using Domain.DomainErrors;
using Domain.Abstractions;
using Domain.Specifications.Subjects;
using Domain.Entities.Modules; // Added for ModuleId

namespace Application.UseCase.Subjects.Commands.Update;

public class UpdateSubjectCommandHandler : IRequestHandler<UpdateSubjectCommand, ErrorOr<Unit>>
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSubjectCommandHandler(ISubjectRepository subjectRepository, IUnitOfWork unitOfWork)
    {
        _subjectRepository = subjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateSubjectCommand request, CancellationToken cancellationToken)
    {
        var subject = await _subjectRepository.GetById(new SubjectId(request.Id));
        if (subject is null)
        {
            return Errors.Subject.NotFound;
        }

        // Check for duplicate subject name within the same module
        var existingSubjectWithName = await _subjectRepository.FirstOrDefaultAsync(
            new SubjectByModuleIdAndNameSpecification(
                subject.ModuleId,
                request.Name!));

        if (existingSubjectWithName is not null && existingSubjectWithName.Id != subject.Id)
        {
            return Errors.Subject.NameAlreadyExists;
        }

        subject.Update(request.Name);

        _subjectRepository.Update(subject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
