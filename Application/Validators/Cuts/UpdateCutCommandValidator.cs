using Application.UseCase.Cuts.Commands.Update;
using FluentValidation;
using Domain.DomainErrors;

namespace Application.Validators.Cuts;

public class UpdateCutCommandValidator : AbstractValidator<UpdateCutCommand>
{
    public UpdateCutCommandValidator()
    {
        RuleFor(x => x.CutNumber)
            .InclusiveBetween(1, 3)
            .WithMessage(Errors.Cut.CutNumberInvalid.Description);
    }
}