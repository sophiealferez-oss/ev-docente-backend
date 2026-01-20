using Domain.Common.Querying;
using MediatR;

namespace Application.UseCase.StudentShifts.Queries.GetAll;

public record GetAllStudentShiftsQuery(PaginationParameters Pagination) : IRequest<PaginatedList<StudentShiftResponse>>;

public record StudentShiftResponse(
    Guid Id,
    Guid StudentId,
    Guid ShiftId
);

