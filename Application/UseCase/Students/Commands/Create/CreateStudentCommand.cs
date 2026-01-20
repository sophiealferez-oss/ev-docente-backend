namespace Application.UseCase.Students.Commands.Create;

public record CreateStudentCommand(
    string Document,
    string PhoneNumber,
    string? FullName = null
) : ICommand<Guid>;
