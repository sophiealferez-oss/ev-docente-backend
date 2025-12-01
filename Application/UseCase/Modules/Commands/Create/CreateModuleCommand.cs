using ErrorOr;

namespace Application.UseCase.Modules.Commands.Create;

public record CreateModuleCommand(
    Guid PeriodId,
    int ModuleNumber
) : IRequest<ErrorOr<Guid>>;
