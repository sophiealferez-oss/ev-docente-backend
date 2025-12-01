using ErrorOr;

namespace Application.UseCase.Cuts.Commands.Create;

public record CreateCutCommand(
    Guid SubjectId,
    int CutNumber
) : IRequest<ErrorOr<Guid>>;
