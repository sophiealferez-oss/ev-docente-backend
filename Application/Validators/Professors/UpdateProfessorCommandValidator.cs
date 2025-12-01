using Application.UseCase.Professors.Commands.Update;
using Domain.DomainErrors;
using FluentValidation;

namespace Application.Validators.Professors;

public class UpdateProfessorCommandValidator : AbstractValidator<UpdateProfessorCommand>
{
    public UpdateProfessorCommandValidator()
    {
        RuleFor(x => x.ShiftId).NotEmpty();
        RuleFor(x => x.FullName).NotEmpty().WithMessage(Errors.Professor.FullNameCannotBeEmpty.Description).MaximumLength(100).WithMessage(Errors.Professor.FullNameTooLong.Description);
        RuleFor(x => x.Document)
            .NotEmpty().WithMessage(Errors.Professor.DocumentCannotBeEmpty.Description)
            .MinimumLength(6).WithMessage(Errors.Professor.DocumentTooShort.Description)
            .MaximumLength(20).WithMessage(Errors.Professor.DocumentTooLong.Description)
            .Matches("^[0-9]*$").WithMessage(Errors.Professor.DocumentMustContainOnlyNumbers.Description);
    }
}