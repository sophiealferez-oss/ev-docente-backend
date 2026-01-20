namespace Application.UseCase.Students.Commands.Update;

public record UpdateStudentCommand(
    Guid Id,
    string Document,
    string PhoneNumber
) : ICommand<Unit>;
