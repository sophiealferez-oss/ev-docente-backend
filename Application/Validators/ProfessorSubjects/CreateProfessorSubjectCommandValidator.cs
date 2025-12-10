
using Application.UseCase.ProfessorSubjects.Commands.Create;


namespace Application.Validators.ProfessorSubjects;

public class CreateProfessorSubjectCommandValidator : AbstractValidator<CreateProfessorSubjectCommand>
{
    public CreateProfessorSubjectCommandValidator()
    {
        RuleFor(x => x.ProfessorId).NotEmpty();
        RuleFor(x => x.ModuleSubjectId).NotEmpty();
    }
}
