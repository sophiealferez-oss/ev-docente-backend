using Application.UseCase.Shifts.Commands.Create;
using Domain.DomainErrors;
using FluentValidation;

namespace Application.Validators.Shifts;

public class CreateShiftCommandValidator : AbstractValidator<CreateShiftCommand>
{
    public CreateShiftCommandValidator()
    {
         RuleFor(x => x.Name)
            .NotEmpty().WithMessage("The field cannot be empty")
            .Must(name => name == "Diurna" || name == "Nocturna" || name == "Fines de semana")
            .WithErrorCode(Errors.Shift.InvalidName.Code)
            .WithMessage(Errors.Shift.InvalidName.Description);
    }
}