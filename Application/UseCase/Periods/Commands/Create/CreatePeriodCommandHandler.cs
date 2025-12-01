using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Abstractions;
using Domain.DomainErrors;
using Domain.Specifications.Periods;

namespace Application.UseCase.Periods.Commands.Create;

public class CreatePeriodCommandHandler : IRequestHandler<CreatePeriodCommand, ErrorOr<Guid>>
{
    private readonly IPeriodRepository _periodRepository;
    private readonly IProgramRepository _programRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePeriodCommandHandler(
        IPeriodRepository periodRepository, 
        IUnitOfWork unitOfWork, 
        IProgramRepository programRepository)
    {
        _periodRepository = periodRepository;
        _unitOfWork = unitOfWork;
        _programRepository = programRepository;
    }

    public async Task<ErrorOr<Guid>> Handle(CreatePeriodCommand request, CancellationToken cancellationToken)
    {
        if (request.PeriodNumber <= 0)
        {
            return Errors.Period.PeriodNumberInvalid;
        }

        var program = await _programRepository.GetById(new ProgramId(request.ProgramId));

        if (program is null)
        {
            return Errors.Program.NotFound;
        }

        if (request.PeriodNumber > program.TotalPeriods)
        {
            return Errors.Period.PeriodNumberExceedsTotalPeriods(program.TotalPeriods);
        }

        var existingPeriod = await _periodRepository.FirstOrDefaultAsync(
            new PeriodByProgramIdAndPeriodNumberSpecification(
                new ProgramId(request.ProgramId),
                request.PeriodNumber));

        if (existingPeriod is not null)
        {
            return Errors.Period.AlreadyExists;
        }

        var period = new Period(
            new PeriodId(Guid.NewGuid()),
            new ProgramId(request.ProgramId),
            request.PeriodNumber
        );

        _periodRepository.Add(period);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return period.Id.Value;
    }
}
