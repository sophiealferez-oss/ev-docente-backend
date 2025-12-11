
using Application.UseCase.Programs.Commands.Create;


namespace Application.Validators.Programs;

public class CreateProgramCommandValidator : AbstractValidator<CreateProgramCommand>
{
    public CreateProgramCommandValidator()
    {
        RuleFor(x => x.ProgramTypeId)
            .NotEmpty()
            .WithMessage("El ProgramTypeId es requerido");
        
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("El nombre del programa es requerido")
            .MaximumLength(100)
            .WithMessage("El nombre del programa no puede exceder 100 caracteres");
        
        RuleFor(x => x.TotalPeriods)
            .InclusiveBetween(1, 20)
            .WithMessage("El total de períodos debe estar entre 1 y 20");
    }
}
