
using Application.UseCase.StudentEnrollments.Commands.Create;


namespace Application.Validators.StudentEnrollments;

public class CreateStudentEnrollmentCommandValidator : AbstractValidator<CreateStudentEnrollmentCommand>
{
    public CreateStudentEnrollmentCommandValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.ProgramId).NotEmpty();
        RuleFor(x => x.PeriodId).NotEmpty();
        RuleFor(x => x.ModuleId).NotEmpty();
        RuleFor(x => x.ModuleSubjectId).NotEmpty();
    }
}
