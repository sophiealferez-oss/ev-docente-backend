namespace Application.UseCase.Students.Commands.Update;

public record UpdateStudentCommand(
    Guid Id,
    Guid ShiftId,
    string Document,
    string PhoneNumber
) : ICommand<Unit>;
