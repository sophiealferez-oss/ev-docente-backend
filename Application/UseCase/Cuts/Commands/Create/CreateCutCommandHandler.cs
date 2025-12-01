using Domain.Entities.Cuts;
using Domain.Entities.Subjects;
using Domain.DomainErrors;
using ErrorOr;

namespace Application.UseCase.Cuts.Commands.Create;

public class CreateCutCommandHandler : IRequestHandler<CreateCutCommand, ErrorOr<Guid>>
{
    private readonly ICutRepository _cutRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCutCommandHandler(ICutRepository cutRepository, IUnitOfWork unitOfWork)
    {
        _cutRepository = cutRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateCutCommand request, CancellationToken cancellationToken)
    {
        if (request.CutNumber < 1 || request.CutNumber > 3)
        {
            return Errors.Cut.CutNumberInvalid;
        }

        var subjectId = new SubjectId(request.SubjectId);

        var existingCut = await _cutRepository.GetBySubjectIdAndNumberAsync(subjectId, request.CutNumber);
        if (existingCut is not null)
        {
            return Errors.Cut.AlreadyExists;
        }

        var cut = new Cut(
            new CutId(Guid.NewGuid()),
            subjectId,
            request.CutNumber
        );

        _cutRepository.Add(cut);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return cut.Id.Value;
    }
}
