using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities.Students;
using Domain.Extensions;
using Domain.Specifications;
using System.Linq.Expressions;

namespace Application.UseCase.Students.Queries.GetAll;

public class GetAllStudentsQueryHandler : IRequestHandler<GetAllStudentsQuery, PaginatedList<StudentResponse>>
{
    private readonly IStudentRepository _studentRepository;

    public GetAllStudentsQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<PaginatedList<StudentResponse>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
    {
        var filters = request.Filters ?? new FilterParameters();
        Expression<Func<Student, bool>> predicate = s => true;

        predicate = predicate.ApplyStateFilter(filters.State, s => s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var searchTerm = filters.Search.Trim().ToLower();
            predicate = predicate.And(s =>
                (s.FullName != null && s.FullName.ToLower().Contains(searchTerm)) ||
                (s.Document != null && s.Document.ToLower().Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(filters.Document))
        {
            var document = filters.Document.Trim();
            predicate = predicate.And(s => s.Document == document);
        }

        if (filters.ShiftId.HasValue)
        {
            predicate = predicate.And(s => s.StudentShifts.Any(ss => ss.ShiftId.Value == filters.ShiftId.Value));
        }


        var countSpec = new BaseSpecification<Student>(predicate);
        var totalCount = await _studentRepository.CountAsync(countSpec);

        var dataSpec = new BaseSpecification<Student>(predicate);
        dataSpec.AddOrderBy(s => s.FullName ?? s.Document);
        dataSpec.ApplyPaging(
            (request.Pagination.Page - 1) * request.Pagination.PageSize,
            request.Pagination.PageSize);

        var students = await _studentRepository.FindAsync(dataSpec);

        var studentResponses = students.Select(s => new StudentResponse(
            s.Id.Value,
            s.StudentShifts?.FirstOrDefault()?.ShiftId?.Value,
            s.Document,
            s.PhoneNumber,
            s.FullName,
            s.IsDeleted
        )).ToList();

        return new PaginatedList<StudentResponse>(
            studentResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}
