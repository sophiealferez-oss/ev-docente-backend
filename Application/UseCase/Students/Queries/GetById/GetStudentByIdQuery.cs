namespace Application.UseCase.Students.Queries.GetById;

public record GetStudentByIdQuery(Guid Id) : IRequest<ErrorOr<StudentResponse>>;

public record StudentResponse(
    Guid Id,
    Guid? ShiftId,
    string? Document,
    string? PhoneNumber,
    string? FullName,
    bool IsDeleted
);
