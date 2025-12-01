
using Application.UseCase.Programs.Commands.Create;


namespace Application.Validators.Programs;

public class CreateProgramCommandValidator : AbstractValidator<CreateProgramCommand>
{
    public CreateProgramCommandValidator()
    {
        RuleFor(x => x.ProgramTypeId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TotalPeriods).GreaterThan(0);
    }
}
