using FluentValidation;
using Application.UseCase.ModuleSubjects.Commands.Update;

namespace Application.UseCase.ModuleSubjects.Validators;

public class UpdateModuleSubjectCommandValidator : AbstractValidator<UpdateModuleSubjectCommand>
{
    public UpdateModuleSubjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("ModuleSubject ID is required.");

        RuleFor(x => x.SubjectNumber)
            .InclusiveBetween(1, 2)
            .WithMessage("Subject number must be between 1 and 2.");
    }
}