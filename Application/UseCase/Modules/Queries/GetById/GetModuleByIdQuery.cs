namespace Application.UseCase.Modules.Queries.GetById;

public record GetModuleByIdQuery(Guid Id) : IRequest<ErrorOr<ModuleResponse>>;

public record ModuleResponse(
    Guid Id,
    Guid PeriodId,
    int ModuleNumber,
    bool IsDeleted
);
