using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Entities.Programs;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Subjects;
using Domain.Entities.Students;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;
using Domain.Entities.ModuleSubjects;

namespace Application.UseCase.StudentEnrollments.Queries.GetAll;

public class GetAllStudentEnrollmentsQueryHandler : IRequestHandler<GetAllStudentEnrollmentsQuery, PaginatedList<StudentEnrollmentResponse>>
{
    private readonly IStudentEnrollmentRepository _studentEnrollmentRepository;

    public GetAllStudentEnrollmentsQueryHandler(IStudentEnrollmentRepository studentEnrollmentRepository)
    {
        _studentEnrollmentRepository = studentEnrollmentRepository;
    }

    public async Task<PaginatedList<StudentEnrollmentResponse>> Handle(GetAllStudentEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new StudentEnrollmentFilterParameters();
        Expression<Func<StudentEnrollment, bool>> predicate = se => true;

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(se =>
                se.StudentId.Value.ToString().ToLower().Contains(searchTerm) ||
                se.ProgramId.Value.ToString().ToLower().Contains(searchTerm));
        }

        if (filters.StudentId.HasValue)
        {
            var studentId = new StudentId(filters.StudentId.Value);
            predicate = predicate.And(se => se.StudentId == studentId);
        }

        if (filters.ProgramId.HasValue)
        {
            var programId = new ProgramId(filters.ProgramId.Value);
            predicate = predicate.And(se => se.ProgramId == programId);
        }

        if (filters.PeriodId.HasValue)
        {
            var periodId = new PeriodId(filters.PeriodId.Value);
            predicate = predicate.And(se => se.PeriodId == periodId);
        }

        if (filters.ModuleId.HasValue)
        {
            var moduleId = new ModuleId(filters.ModuleId.Value);
            predicate = predicate.And(se => se.ModuleId == moduleId);
        }

        if (filters.ModuleSubjectId.HasValue)
        {
            var moduleSubjectId = new ModuleSubjectId(filters.ModuleSubjectId.Value);
            predicate = predicate.And(se => se.ModuleSubjectId == moduleSubjectId);
        }


        var countSpec = new BaseSpecification<StudentEnrollment>(predicate);
        var totalCount = await _studentEnrollmentRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<StudentEnrollment>(predicate);
        dataSpec.AddOrderBy(se => se.EnrolledAt);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var studentEnrollments = await _studentEnrollmentRepository.FindAsync(dataSpec);

        var studentEnrollmentResponses = studentEnrollments.Select(se => new StudentEnrollmentResponse(
            se.Id.Value,
            se.StudentId.Value,
            se.ProgramId.Value,
            se.PeriodId.Value,
            se.ModuleId.Value,
            se.ModuleSubjectId == null ? null : se.ModuleSubjectId.Value,
            se.EnrolledAt,
            se.IsDeleted,
            se.DeletedAt
        )).ToList();

        return new PaginatedList<StudentEnrollmentResponse>(
            studentEnrollmentResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}