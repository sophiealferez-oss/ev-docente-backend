
using Application.UseCase.Professors.Commands.Create;
using Domain.DomainErrors;


namespace Application.Validators.Professors;

public class CreateProfessorCommandValidator : AbstractValidator<CreateProfessorCommand>
{
    public CreateProfessorCommandValidator()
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
