
using Domain.DomainErrors;
using Domain.Entities.Modules;
using Domain.Specifications.Modules;
using Domain.Abstractions;

namespace Application.UseCase.Modules.Commands.Update;

public class UpdateModuleCommandHandler : IRequestHandler<UpdateModuleCommand, ErrorOr<Unit>>
{
    private readonly IModuleRepository _moduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateModuleCommandHandler(IModuleRepository moduleRepository, IUnitOfWork unitOfWork)
    {
        _moduleRepository = moduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateModuleCommand request, CancellationToken cancellationToken)
    {
        if (request.ModuleNumber < 1 || request.ModuleNumber > 3)
        {
            return Errors.Module.ModuleNumberInvalid;
        }

        var module = await _moduleRepository.GetById(new ModuleId(request.Id));

        if (module is null)
        {
            return Errors.Module.NotFound;
        }

        var existingModule = await _moduleRepository.FirstOrDefaultAsync(
            new ModuleByPeriodIdAndModuleNumberSpecification(
                module.PeriodId,
                request.ModuleNumber));

        if (existingModule is not null && existingModule.Id != module.Id)
        {
            return Errors.Module.AlreadyExists;
        }

        module.Update(request.ModuleNumber);

        _moduleRepository.Update(module);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
