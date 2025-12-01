
using Application.UseCase.Modules.Commands.Update;


namespace Application.Validators.Modules;

public class UpdateModuleCommandValidator : AbstractValidator<UpdateModuleCommand>
{
    public UpdateModuleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ModuleNumber).NotEmpty().GreaterThan(0);
    }
}
