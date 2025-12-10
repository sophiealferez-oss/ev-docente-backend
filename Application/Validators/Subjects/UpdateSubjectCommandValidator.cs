using Application.UseCase.Subjects.Commands.Update;
using FluentValidation;

namespace Application.Validators.Subjects;

public class UpdateSubjectCommandValidator : AbstractValidator<UpdateSubjectCommand>
{
    public UpdateSubjectCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}