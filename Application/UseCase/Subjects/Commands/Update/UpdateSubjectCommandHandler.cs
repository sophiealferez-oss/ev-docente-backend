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
        if (request.SubjectNumber < 1 || request.SubjectNumber > 2)
        {
            return Errors.Subject.SubjectNumberInvalid;
        }

        var subject = await _subjectRepository.GetById(new SubjectId(request.Id));
        if (subject is null)
        {
            return Errors.Subject.NotFound;
        }

        // Check for duplicate subject number within the same module
        var existingSubjectWithSameNumber = await _subjectRepository.GetByModuleIdAndNumber(subject.ModuleId, request.SubjectNumber);
        if (existingSubjectWithSameNumber is not null && existingSubjectWithSameNumber.Id != subject.Id)
        {
            return Errors.Subject.AlreadyExists;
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

        // Check if updating would exceed the maximum number of subjects per module
        var subjectsInModule = await _subjectRepository.FindAsync(new SubjectsByModuleIdSpecification(subject.ModuleId));
        var distinctSubjectNumbers = subjectsInModule
            .Where(s => s.Id != subject.Id) // Exclude the current subject from the count if its number is changing
            .Select(s => s.SubjectNumber)
            .Distinct()
            .ToList();

        if (!distinctSubjectNumbers.Contains(request.SubjectNumber) && distinctSubjectNumbers.Count >= 2)
        {
            return Errors.Subject.MaxSubjectsPerModuleExceeded;
        }


        subject.Update(request.SubjectNumber, request.Name);

        _subjectRepository.Update(subject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
