
using Application.UseCase.Cuts.Commands.Create;


namespace Application.Validators.Cuts;

public class CreateCutCommandValidator : AbstractValidator<CreateCutCommand>
{
    public CreateCutCommandValidator()
    {
        RuleFor(x => x.ModuleSubjectId)
            .NotEmpty()
            .WithMessage("El ModuleSubjectId es requerido");
        
        RuleFor(x => x.CutNumber)
            .InclusiveBetween(1, 3)
            .WithMessage("El número de corte debe estar entre 1 y 3");
    }
}
