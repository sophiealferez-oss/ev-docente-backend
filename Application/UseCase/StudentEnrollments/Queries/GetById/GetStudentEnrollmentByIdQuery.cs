
using MediatR;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.StudentEnrollments.Queries.GetById;

public record GetStudentEnrollmentByIdQuery(Guid Id) : IRequest<ErrorOr<StudentEnrollmentResponse>>;

public record StudentEnrollmentResponse(
    Guid Id,
    Guid StudentId,
    Guid ProgramId,
    Guid PeriodId,
    Guid ModuleId,
    Guid? ModuleSubjectId,
    DateTime EnrolledAt,
    bool IsDeleted,
    DateTime? DeletedAt
);
