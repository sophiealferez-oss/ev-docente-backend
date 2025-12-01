using Application.UseCase.Programs.Commands.Update;
using FluentValidation;

namespace Application.Validators.Programs;

public class UpdateProgramCommandValidator : AbstractValidator<UpdateProgramCommand>
{
    public UpdateProgramCommandValidator()
    {
        RuleFor(x => x.ProgramTypeId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.TotalPeriods).GreaterThan(0);
    }
}