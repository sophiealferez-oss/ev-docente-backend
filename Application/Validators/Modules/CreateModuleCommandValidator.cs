
using Application.UseCase.Modules.Commands.Create;


namespace Application.Validators.Modules;

public class CreateModuleCommandValidator : AbstractValidator<CreateModuleCommand>
{
    public CreateModuleCommandValidator()
    {
        RuleFor(x => x.PeriodId)
            .NotEmpty()
            .WithMessage("El PeriodId es requerido");
        
        RuleFor(x => x.ModuleNumber)
            .InclusiveBetween(1, 3)
            .WithMessage("El número de módulo debe estar entre 1 y 3");
    }
}
