using Application.Abstractions.Messaging;

namespace Application.UseCase.Students.Commands.AddShiftToStudent;

public record AddShiftToStudentCommand(
    Guid StudentId,
    Guid ShiftId
) : ICommand<Guid>;