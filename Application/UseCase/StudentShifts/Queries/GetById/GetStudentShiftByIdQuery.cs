using ErrorOr;
using MediatR;

namespace Application.UseCase.StudentShifts.Queries.GetById;

public record GetStudentShiftByIdQuery(Guid Id) : IRequest<ErrorOr<StudentShiftResponse>>;

public record StudentShiftResponse(
    Guid Id,
    Guid StudentId,
    Guid ShiftId
);

