
using Application.UseCase.StudentEnrollments.Commands.Update;


namespace Application.Validators.StudentEnrollments;

public class UpdateStudentEnrollmentCommandValidator : AbstractValidator<UpdateStudentEnrollmentCommand>
{
    public UpdateStudentEnrollmentCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.ProgramId).NotEmpty();
        RuleFor(x => x.PeriodId).NotEmpty();
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.ModuleSubjectId).NotEmpty();
    }
}
