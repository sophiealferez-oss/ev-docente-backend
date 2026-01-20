using ErrorOr;
using MediatR;

namespace Application.UseCase.StudentShifts.Commands.Create;

public record CreateStudentShiftCommand(
    Guid StudentId,
    Guid ShiftId
) : IRequest<ErrorOr<Guid>>;

