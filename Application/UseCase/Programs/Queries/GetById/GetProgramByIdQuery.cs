namespace Application.UseCase.Programs.Queries.GetById;

public record GetProgramByIdQuery(Guid Id) : IRequest<ErrorOr<ProgramResponse>>;

public record ProgramResponse(
    Guid Id,
    Guid ProgramTypeId,
    string Name,
    int TotalPeriods,
    bool IsDeleted
);
