using Application.UseCase.StudentShifts.Commands.Create;
using Domain.DomainErrors;
using FluentValidation;

namespace Application.Validators.StudentShifts;

public class CreateStudentShiftCommandValidator : AbstractValidator<CreateStudentShiftCommand>
{
    public CreateStudentShiftCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage(Errors.Student.InvalidId.Description)
            .NotEqual(Guid.Empty).WithMessage(Errors.Student.InvalidId.Description);

        RuleFor(x => x.ShiftId)
            .NotEmpty().WithMessage(Errors.Shift.InvalidName.Description)
            .NotEqual(Guid.Empty).WithMessage(Errors.Shift.InvalidName.Description);
    }
}