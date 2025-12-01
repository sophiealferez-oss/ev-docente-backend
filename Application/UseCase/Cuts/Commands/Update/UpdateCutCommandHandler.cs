using Domain.DomainErrors;
using Domain.Entities.Cuts;


namespace Application.UseCase.Cuts.Commands.Update;

public class UpdateCutCommandHandler : IRequestHandler<UpdateCutCommand, ErrorOr<Unit>>
{
    private readonly ICutRepository _cutRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCutCommandHandler(ICutRepository cutRepository, IUnitOfWork unitOfWork)
    {
        _cutRepository = cutRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateCutCommand request, CancellationToken cancellationToken)
    {
        var cut = await _cutRepository.GetById(new CutId(request.Id));

        if (cut is null)
        {
            return Errors.Cut.NotFound;
        }

        cut.Update(request.CutNumber);

        _cutRepository.Update(cut);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
