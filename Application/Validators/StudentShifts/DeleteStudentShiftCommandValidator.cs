using Application.UseCase.StudentShifts.Commands.Delete;
using Domain.DomainErrors;
using FluentValidation;

namespace Application.Validators.StudentShifts;

public class DeleteStudentShiftCommandValidator : AbstractValidator<DeleteStudentShiftCommand>
{
    public DeleteStudentShiftCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(Errors.StudentShift.NotFound.Description)
            .NotEqual(Guid.Empty).WithMessage(Errors.StudentShift.NotFound.Description);
    }
}