using Application.UseCase.Professors.Commands.RemoveShift;

namespace Application.UseCase.Professors.Validators;

public class RemoveProfessorShiftCommandValidator : AbstractValidator<RemoveProfessorShiftCommand>
{
    public RemoveProfessorShiftCommandValidator()
    {
        RuleFor(x => x.ProfessorShiftId)
            .NotEmpty()
            .WithMessage("El ID de la asociación profesor-turno es obligatorio.")
            .NotEqual(Guid.Empty)
            .WithMessage("El ID de la asociación profesor-turno no puede ser un GUID vacío.");
    }
}