using Domain.Entities.Subjects;
using Domain.DomainErrors;

namespace Application.UseCase.Subjects.Commands.Delete;

public class DeleteSubjectCommandHandler : IRequestHandler<DeleteSubjectCommand, ErrorOr<Unit>>
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSubjectCommandHandler(ISubjectRepository subjectRepository, IUnitOfWork unitOfWork)
    {
        _subjectRepository = subjectRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteSubjectCommand request, CancellationToken cancellationToken)
    {
        var subject = await _subjectRepository.GetById(new SubjectId(request.Id));

        if (subject is null)
        {
            return Errors.Subject.NotFound;
        }

        subject.SoftDelete();

        _subjectRepository.Update(subject);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
