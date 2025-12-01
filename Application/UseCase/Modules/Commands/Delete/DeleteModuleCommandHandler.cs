using Domain.DomainErrors;
using Domain.Entities.Modules;

namespace Application.UseCase.Modules.Commands.Delete;

public class DeleteModuleCommandHandler : IRequestHandler<DeleteModuleCommand, ErrorOr<Unit>>
{
    private readonly IModuleRepository _moduleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteModuleCommandHandler(IModuleRepository moduleRepository, IUnitOfWork unitOfWork)
    {
        _moduleRepository = moduleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ErrorOr<Unit>> Handle(DeleteModuleCommand request, CancellationToken cancellationToken)
    {
        var module = await _moduleRepository.GetById(new ModuleId(request.Id));

        if (module is null)
        {
            return Errors.Module.NotFound;
        }

        module.SoftDelete();

        _moduleRepository.Update(module);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
