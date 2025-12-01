namespace Application.UseCase.StudentEnrollments.Commands.Update;

public record UpdateStudentEnrollmentCommand(
    Guid Id,
    Guid StudentId,
    Guid ProgramId,
    Guid PeriodId,
    Guid ModuleId,
    Guid? SubjectId
) : IRequest<ErrorOr<Unit>>;
