using Domain.DomainErrors;
using Domain.Entities.Modules;

namespace Application.UseCase.Modules.Queries.GetById;

public class GetModuleByIdQueryHandler : IRequestHandler<GetModuleByIdQuery, ErrorOr<ModuleResponse>>
{
    private readonly IModuleRepository _moduleRepository;

    public GetModuleByIdQueryHandler(IModuleRepository moduleRepository)
    {
        _moduleRepository = moduleRepository;
    }

    public async Task<ErrorOr<ModuleResponse>> Handle(GetModuleByIdQuery request, CancellationToken cancellationToken)
    {
        var module = await _moduleRepository.GetById(new ModuleId(request.Id));

        if (module is null)
        {
            return Errors.Module.NotFound;
        }

        return new ModuleResponse(
            module.Id.Value,
            module.PeriodId.Value,
            module.ModuleNumber,
            module.IsDeleted // Added
        );
    }
}
