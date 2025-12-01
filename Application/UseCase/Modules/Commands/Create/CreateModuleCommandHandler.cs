using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.DomainErrors;
using ErrorOr;
using Domain.Specifications.Modules;
using Domain.Abstractions;

namespace Application.UseCase.Modules.Commands.Create;

public class CreateModuleCommandHandler : IRequestHandler<CreateModuleCommand, ErrorOr<Guid>>
{
    private readonly IModuleRepository _moduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateModuleCommandHandler(IModuleRepository moduleRepository, IUnitOfWork unitOfWork)
    {
        _moduleRepository = moduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Guid>> Handle(CreateModuleCommand request, CancellationToken cancellationToken)
    {
        if (request.ModuleNumber < 1 || request.ModuleNumber > 3)
        {
            return Errors.Module.ModuleNumberInvalid;
        }

        var periodId = new PeriodId(request.PeriodId);

        var existingModule = await _moduleRepository.FirstOrDefaultAsync(
            new ModuleByPeriodIdAndModuleNumberSpecification(
                periodId,
                request.ModuleNumber));

        if (existingModule is not null)
        {
            return Errors.Module.AlreadyExists;
        }

        var modulesCount = await _moduleRepository.CountByPeriodIdAsync(periodId);
        if (modulesCount >= 3)
        {
            return Errors.Module.MaxModulesPerPeriodExceeded;
        }

        var module = new Module(
            new ModuleId(Guid.NewGuid()),
            periodId,
            request.ModuleNumber
        );

        _moduleRepository.Add(module);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return module.Id.Value;
    }
}
