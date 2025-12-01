namespace Application.UseCase.ProgramTypes.Queries.GetById;

public record GetProgramTypeByIdQuery(Guid Id) : IRequest<ErrorOr<ProgramTypeResponse>>;

public record ProgramTypeResponse(
    Guid Id,
    string Code,
    bool IsDeleted
);
