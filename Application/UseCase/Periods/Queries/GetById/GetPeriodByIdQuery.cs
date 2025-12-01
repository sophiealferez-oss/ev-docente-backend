namespace Application.UseCase.Periods.Queries.GetById;

public record GetPeriodByIdQuery(Guid Id) : IRequest<ErrorOr<PeriodResponse>>;

public record PeriodResponse(
    Guid Id,
    Guid ProgramId,
    int PeriodNumber,
    bool IsDeleted
);
