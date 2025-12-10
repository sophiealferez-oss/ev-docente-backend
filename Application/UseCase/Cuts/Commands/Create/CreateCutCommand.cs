using ErrorOr;

namespace Application.UseCase.Cuts.Commands.Create;

public record CreateCutCommand(
    Guid ModuleSubjectId,
    int CutNumber
) : IRequest<ErrorOr<Guid>>;
