
using MediatR;
using Domain.Common.Querying;

namespace Application.UseCase.StudentEnrollments.Queries.GetAll;

public record GetAllStudentEnrollmentsQuery(
    PaginationParameters Pagination,
    FilterParameters? Filters = null) : IRequest<PaginatedList<StudentEnrollmentResponse>>;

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
