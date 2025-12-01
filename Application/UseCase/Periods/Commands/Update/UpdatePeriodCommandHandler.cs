using Domain.DomainErrors;
using Domain.Entities.Periods;
using Domain.Specifications.Periods;
using Domain.Entities.Programs; // Added for ProgramId and IProgramRepository
using Domain.Abstractions; // Added for IProgramRepository

namespace Application.UseCase.Periods.Commands.Update;

public class UpdatePeriodCommandHandler : IRequestHandler<UpdatePeriodCommand, ErrorOr<Unit>>
{
    private readonly IPeriodRepository _periodRepository;
    private readonly IProgramRepository _programRepository; // Added
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePeriodCommandHandler(
        IPeriodRepository periodRepository,
        IProgramRepository programRepository, // Added
        IUnitOfWork unitOfWork)
    {
        _periodRepository = periodRepository;
        _programRepository = programRepository; // Added
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdatePeriodCommand request, CancellationToken cancellationToken)
    {
        var period = await _periodRepository.GetById(new PeriodId(request.Id));

        if (period is null)
        {
            return Errors.Period.NotFound;
        }

        var program = await _programRepository.GetById(period.ProgramId); // Get the program
        if (program is null)
        {
            // This should ideally not happen if data integrity is maintained,
            // but it's good to handle it.
            return Errors.Program.NotFound;
        }

        if (request.PeriodNumber <= 0)
        {
            return Errors.Period.PeriodNumberInvalid;
        }

        if (request.PeriodNumber > program.TotalPeriods)
        {
            return Errors.Period.PeriodNumberExceedsTotalPeriods(program.TotalPeriods);
        }

        var existingPeriod = await _periodRepository.FirstOrDefaultAsync(
            new PeriodByProgramIdAndPeriodNumberSpecification(
                period.ProgramId,
                request.PeriodNumber));

        if (existingPeriod is not null && existingPeriod.Id != period.Id)
        {
            return Errors.Period.AlreadyExists;
        }

        period.Update(request.PeriodNumber);

        _periodRepository.Update(period);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
