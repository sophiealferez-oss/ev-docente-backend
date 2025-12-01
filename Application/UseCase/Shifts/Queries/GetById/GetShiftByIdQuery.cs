namespace Application.UseCase.Shifts.Queries.GetById;

public record GetShiftByIdQuery(Guid Id) : IRequest<ErrorOr<ShiftResponse>>;

public record ShiftResponse(
    Guid Id,
    string Name,
    bool IsDeleted
);
