namespace Application.UseCase.Professors.Queries.GetById;

public record GetProfessorByIdQuery(Guid Id) : IRequest<ErrorOr<ProfessorResponse>>;

public record ProfessorResponse(
    Guid Id,
    Guid? ShiftId,
    string? FullName,
    string? Document,
    string? Email,
    bool IsDeleted
);
