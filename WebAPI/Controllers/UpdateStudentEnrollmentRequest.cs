namespace WebAPI.Controllers;

public record UpdateStudentEnrollmentRequest(
    Guid StudentId,
    Guid ProgramId,
    Guid PeriodId,
    Guid ModuleId,
    Guid? SubjectId
);
