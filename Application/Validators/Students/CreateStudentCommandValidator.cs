

using Application.UseCase.Students.Commands.Create;
using Domain.DomainErrors;
using FluentValidation;

namespace Application.UseCase.Students.Commands.Create;

public class CreateStudentCommandValidator : AbstractValidator<CreateStudentCommand>
{
    public CreateStudentCommandValidator()
    {
        RuleFor(x => x.Document)
            .NotEmpty().WithMessage(Errors.Student.DocumentCannotBeEmpty.Description)
            .MinimumLength(6).WithMessage(Errors.Student.DocumentTooShort.Description)
            .MaximumLength(20).WithMessage(Errors.Student.DocumentTooLong.Description)
            .Matches("^[0-9]*$").WithMessage(Errors.Student.DocumentMustContainOnlyNumbers.Description);
        When(x => !string.IsNullOrEmpty(x.PhoneNumber), () =>
        {
            RuleFor(x => x.PhoneNumber)
                .Must(phone => !string.IsNullOrWhiteSpace(phone) && !phone.Contains(" ")).WithMessage(Errors.Student.PhoneNumberInvalidFormat.Description)
                .Length(10).WithMessage(Errors.Student.PhoneNumberInvalidLength.Description)
                .Matches("^3[0-9]{9}$").WithMessage(Errors.Student.PhoneNumberInvalidFormat.Description);
        });

    }
}
