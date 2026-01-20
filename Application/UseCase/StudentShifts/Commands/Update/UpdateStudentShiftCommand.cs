using ErrorOr;
using MediatR;

namespace Application.UseCase.StudentShifts.Commands.Update;

public record UpdateStudentShiftCommand(
    Guid Id,
    Guid StudentId,
    Guid ShiftId
) : IRequest<ErrorOr<Unit>>;

