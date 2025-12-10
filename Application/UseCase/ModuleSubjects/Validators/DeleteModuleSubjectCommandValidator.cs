using FluentValidation;
using Application.UseCase.ModuleSubjects.Commands.Delete;

namespace Application.UseCase.ModuleSubjects.Validators;

public class DeleteModuleSubjectCommandValidator : AbstractValidator<DeleteModuleSubjectCommand>
{
    public DeleteModuleSubjectCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("ModuleSubject ID is required.");
    }
}