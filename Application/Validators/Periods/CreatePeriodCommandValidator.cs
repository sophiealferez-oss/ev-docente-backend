
using Application.UseCase.Periods.Commands.Create;


namespace Application.Validators.Periods;

public class CreatePeriodCommandValidator : AbstractValidator<CreatePeriodCommand>
{
    public CreatePeriodCommandValidator()
    {
        RuleFor(x => x.ProgramId).NotEmpty();
        RuleFor(x => x.PeriodNumber).NotEmpty().GreaterThan(0);
    }
}
