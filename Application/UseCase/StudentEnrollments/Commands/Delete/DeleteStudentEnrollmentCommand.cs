namespace Application.UseCase.StudentEnrollments.Commands.Delete;

public record DeleteStudentEnrollmentCommand(Guid Id) : IRequest<ErrorOr<Unit>>;
