using ErrorOr;
using MediatR;

namespace Application.UseCase.StudentShifts.Commands.Delete;

public record DeleteStudentShiftCommand(
    Guid Id
) : IRequest<ErrorOr<Unit>>;

