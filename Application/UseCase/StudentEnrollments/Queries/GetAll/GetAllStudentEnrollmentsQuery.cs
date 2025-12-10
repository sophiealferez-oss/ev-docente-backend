
using MediatR;
using Domain.Common.Querying;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.StudentEnrollments.Queries.GetAll;

public record GetAllStudentEnrollmentsQuery(
    PaginationParameters Pagination,
    StudentEnrollmentFilterParameters? Filters = null) : IRequest<PaginatedList<StudentEnrollmentResponse>>;

public record StudentEnrollmentFilterParameters(
    Guid? StudentId = null,
    Guid? ProgramId = null,
    Guid? PeriodId = null,
    Guid? ModuleId = null,
    Guid? ModuleSubjectId = null,
    string? Search = null,
    string? State = null
);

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
