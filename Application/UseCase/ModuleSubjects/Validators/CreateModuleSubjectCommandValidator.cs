using FluentValidation;
using Application.UseCase.ModuleSubjects.Commands.Create;

namespace Application.UseCase.ModuleSubjects.Validators;

public class CreateModuleSubjectCommandValidator : AbstractValidator<CreateModuleSubjectCommand>
{
    public CreateModuleSubjectCommandValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("Subject ID is required.");

        RuleFor(x => x.ModuleId)
            .NotEmpty()
            .WithMessage("Module ID is required.");

        RuleFor(x => x.SubjectNumber)
            .InclusiveBetween(1, 2)
            .WithMessage("Subject number must be between 1 and 2.");
    }
}