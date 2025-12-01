
using Application.UseCase.EvaluationSessions.Commands.Create;


namespace Application.Validators.EvaluationSessions;

public class CreateEvaluationSessionCommandValidator : AbstractValidator<CreateEvaluationSessionCommand>
{
    public CreateEvaluationSessionCommandValidator()
    {
        RuleFor(x => x.StudentEnrollmentId).NotEmpty().WithMessage("La inscripción del estudiante es requerida.");
        RuleFor(x => x.ProfessorSubjectId).NotEmpty().WithMessage("La asignación del profesor es requerida.");
        RuleFor(x => x.CutId).NotEmpty().WithMessage("El corte es requerido.");
    }
}
