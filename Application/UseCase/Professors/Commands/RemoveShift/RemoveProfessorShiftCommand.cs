using ErrorOr;

namespace Application.UseCase.Professors.Commands.RemoveShift;

public class RemoveProfessorShiftCommand : IRequest<ErrorOr<bool>>
{
    public Guid ProfessorShiftId { get; set; }
}