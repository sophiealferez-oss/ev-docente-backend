
using Application.UseCase.Modules.Commands.Create;


namespace Application.Validators.Modules;

public class CreateModuleCommandValidator : AbstractValidator<CreateModuleCommand>
{
    public CreateModuleCommandValidator()
    {
        RuleFor(x => x.PeriodId).NotEmpty();
        RuleFor(x => x.ModuleNumber).NotEmpty().GreaterThan(0);
    }
}
