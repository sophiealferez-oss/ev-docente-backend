
using Application.UseCase.Periods.Commands.Update;


namespace Application.Validators.Periods;

public class UpdatePeriodCommandValidator : AbstractValidator<UpdatePeriodCommand>
{
    public UpdatePeriodCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.PeriodNumber).NotEmpty().GreaterThan(0);
    }
}
