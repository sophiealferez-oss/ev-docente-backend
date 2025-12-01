
using MediatR;

namespace Application.UseCase.StudentEnrollments.Queries.GetById;

public record GetStudentEnrollmentByIdQuery(Guid Id) : IRequest<ErrorOr<StudentEnrollmentResponse>>;

public record StudentEnrollmentResponse(
    Guid Id,
    Guid StudentId,
    Guid ProgramId,
    Guid PeriodId,
    Guid ModuleId,
    Guid? SubjectId,
    DateTime EnrolledAt,
    bool IsDeleted,
    DateTime? DeletedAt
);
