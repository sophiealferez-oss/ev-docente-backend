namespace Application.UseCase.Students.Commands.Create;

public record CreateStudentCommand(
    Guid ShiftId,
    string Document,
    string PhoneNumber,
    string? FullName = null
) : ICommand<Guid>;
