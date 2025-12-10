using Domain.Entities.Professors;
using Domain.Entities.Shifts;
using ErrorOr;

namespace Application.UseCase.Professors.Commands.AssociateShift;

public class AssociateProfessorShiftCommand : IRequest<ErrorOr<Guid>>
{
    public Guid ProfessorId { get; set; }
    public Guid ShiftId { get; set; }
}