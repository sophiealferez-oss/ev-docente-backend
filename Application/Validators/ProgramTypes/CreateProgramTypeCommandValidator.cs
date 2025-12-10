
using Application.UseCase.ProgramTypes.Commands.Create;
using Domain.DomainErrors; // Added for Errors.ProgramType.InvalidCode
using FluentValidation;

namespace Application.Validators.ProgramTypes;

public class CreateProgramTypeCommandValidator : AbstractValidator<CreateProgramTypeCommand>
{
    public CreateProgramTypeCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().MaximumLength(100)
            .Must(code => code == "POSTGRADO" || code == "PREGRADO" || code == "TECNICO")
            .WithErrorCode(Errors.ProgramType.InvalidCode.Code)
            .WithMessage(Errors.ProgramType.InvalidCode.Description);
    }
}
