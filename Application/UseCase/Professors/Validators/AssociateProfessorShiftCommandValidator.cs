using Application.UseCase.Professors.Commands.AssociateShift;
using Domain.Entities.Professors;
using Domain.Entities.Shifts;

namespace Application.UseCase.Professors.Validators;

public class AssociateProfessorShiftCommandValidator : AbstractValidator<AssociateProfessorShiftCommand>
{
    public AssociateProfessorShiftCommandValidator()
    {
        RuleFor(x => x.ProfessorId)
            .NotEmpty()
            .WithMessage("El ID del profesor es obligatorio.")
            .NotEqual(Guid.Empty)
            .WithMessage("El ID del profesor no puede ser un GUID vacío.");

        RuleFor(x => x.ShiftId)
            .NotEmpty()
            .WithMessage("El ID del turno es obligatorio.")
            .NotEqual(Guid.Empty)
            .WithMessage("El ID del turno no puede ser un GUID vacío.");
    }
}