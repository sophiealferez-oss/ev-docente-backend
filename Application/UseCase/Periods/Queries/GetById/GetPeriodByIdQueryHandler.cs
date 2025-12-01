using Domain.DomainErrors;
using Domain.Entities.Periods;

namespace Application.UseCase.Periods.Queries.GetById;

public class GetPeriodByIdQueryHandler : IRequestHandler<GetPeriodByIdQuery, ErrorOr<PeriodResponse>>
{
    private readonly IPeriodRepository _periodRepository;

    public GetPeriodByIdQueryHandler(IPeriodRepository periodRepository)
    {
        _periodRepository = periodRepository;
    }

    public async Task<ErrorOr<PeriodResponse>> Handle(GetPeriodByIdQuery request, CancellationToken cancellationToken)
    {
        var period = await _periodRepository.GetById(new PeriodId(request.Id));

        if (period is null)
        {
            return Errors.Period.NotFound;
        }

        return new PeriodResponse(
            period.Id.Value,
            period.ProgramId.Value,
            period.PeriodNumber,
            period.IsDeleted // Added
        );
    }
}
