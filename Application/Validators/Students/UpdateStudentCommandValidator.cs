using Application.UseCase.Students.Commands.Update;
using Domain.DomainErrors;
using FluentValidation;

namespace Application.Validators.Students;

public class UpdateStudentCommandValidator : AbstractValidator<UpdateStudentCommand>
{
    public UpdateStudentCommandValidator()
    {
        RuleFor(x => x.ShiftId).NotEmpty();
        RuleFor(x => x.Document)
            .NotEmpty().WithMessage(Errors.Student.DocumentCannotBeEmpty.Description)
            .MinimumLength(6).WithMessage(Errors.Student.DocumentTooShort.Description)
            .MaximumLength(20).WithMessage(Errors.Student.DocumentTooLong.Description)
            .Matches("^[0-9]*$").WithMessage(Errors.Student.DocumentMustContainOnlyNumbers.Description);
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage(Errors.Student.PhoneNumberCannotBeEmpty.Description)
            .Must(phone => !string.IsNullOrWhiteSpace(phone) && !phone.Contains(" ")).WithMessage(Errors.Student.PhoneNumberInvalidFormat.Description)
            .Length(10).WithMessage(Errors.Student.PhoneNumberInvalidLength.Description)
            .Matches("^3[0-9]{9}$").WithMessage(Errors.Student.PhoneNumberInvalidFormat.Description);
    }
}