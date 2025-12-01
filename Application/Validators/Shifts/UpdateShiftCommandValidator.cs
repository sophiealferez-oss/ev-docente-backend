using Application.UseCase.Shifts.Commands.Update;
using Domain.DomainErrors;
using FluentValidation;

namespace Application.Validators.Shifts;

public class UpdateShiftCommandValidator : AbstractValidator<UpdateShiftCommand>
{
    public UpdateShiftCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Must(name => name == "Diurna" || name == "Nocturna" || name == "Fines de semana")
            .WithErrorCode(Errors.Shift.InvalidName.Code)
            .WithMessage(Errors.Shift.InvalidName.Description);
    }
}