using Application.UseCase.StudentShifts.Commands.Update;
using Domain.DomainErrors;
using FluentValidation;

namespace Application.Validators.StudentShifts;

public class UpdateStudentShiftCommandValidator : AbstractValidator<UpdateStudentShiftCommand>
{
    public UpdateStudentShiftCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(Errors.StudentShift.NotFound.Description)
            .NotEqual(Guid.Empty).WithMessage(Errors.StudentShift.NotFound.Description);

        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage(Errors.Student.InvalidId.Description)
            .NotEqual(Guid.Empty).WithMessage(Errors.Student.InvalidId.Description);

        RuleFor(x => x.ShiftId)
            .NotEmpty().WithMessage(Errors.Shift.InvalidName.Description)
            .NotEqual(Guid.Empty).WithMessage(Errors.Shift.InvalidName.Description);
    }
}