using Application.UseCase.StudentShifts.Queries.GetAll;
using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Entities;
using Domain.Specifications;
using MediatR;

namespace Application.UseCase.StudentShifts.Queries.GetAll;

public class GetAllStudentShiftsQueryHandler : IRequestHandler<GetAllStudentShiftsQuery, PaginatedList<StudentShiftResponse>>
{
    private readonly IStudentShiftRepository _studentShiftRepository;

    public GetAllStudentShiftsQueryHandler(IStudentShiftRepository studentShiftRepository)
    {
        _studentShiftRepository = studentShiftRepository;
    }

    public async Task<PaginatedList<StudentShiftResponse>> Handle(GetAllStudentShiftsQuery request, CancellationToken cancellationToken)
    {
        var spec = new BaseSpecification<StudentShift>(ss => true);

        var totalCount = await _studentShiftRepository.CountAsync(spec);

        spec.ApplyPaging((request.Pagination.Page - 1) * request.Pagination.PageSize, request.Pagination.PageSize);

        var studentShifts = await _studentShiftRepository.FindAsync(spec);

        var studentShiftResponses = studentShifts.Select(ss => new StudentShiftResponse(
            ss.Id.Value,
            ss.StudentId.Value,
            ss.ShiftId.Value
        )).ToList();

        return new PaginatedList<StudentShiftResponse>(
            studentShiftResponses,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize
        );
    }
}

