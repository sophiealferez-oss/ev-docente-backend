using Domain.DomainErrors;
using Domain.Entities.Periods;


namespace Application.UseCase.Periods.Commands.Delete;

public class DeletePeriodCommandHandler : IRequestHandler<DeletePeriodCommand, ErrorOr<Unit>>
{
    private readonly IPeriodRepository _periodRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeletePeriodCommandHandler(IPeriodRepository periodRepository, IUnitOfWork unitOfWork)
    {
        _periodRepository = periodRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeletePeriodCommand request, CancellationToken cancellationToken)
    {
        var period = await _periodRepository.GetById(new PeriodId(request.Id));

        if (period is null)
        {
            return Errors.Period.NotFound;
        }

        period.SoftDelete();

        _periodRepository.Update(period);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
