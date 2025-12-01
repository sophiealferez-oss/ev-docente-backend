
using Application.UseCase.Evaluations.AnswerBaseQuestion;
using Domain.DomainErrors;

namespace Application.Validators.Evaluations;

public class AnswerBaseQuestionCommandValidator : AbstractValidator<AnswerBaseQuestionCommand>
{
    public AnswerBaseQuestionCommandValidator()
    {
        RuleFor(x => x.EvaluationSessionId)
            .NotEmpty()
            .WithMessage(Errors.EvaluationSession.InvalidId.Description);

        RuleFor(x => x.BaseQuestionId)
            .NotEmpty()
            .WithMessage(Errors.BaseQuestion.InvalidId.Description);

        // Validar que al menos uno de Score o StudentAnswer esté presente
        // Nota: StudentAnswer puede ser null o vacío para preguntas de sugerencias (se valida en el handler)
        RuleFor(x => x)
            .Must(x => x.Score != null || x.StudentAnswer != null)
            .WithMessage(Errors.BaseQuestionAnswer.MissingFields.Description);

        // Validar Score cuando está presente
        When(x => x.Score != null, () =>
        {
            RuleFor(x => x.Score!.Value)
                .InclusiveBetween(1, 5)
                .WithMessage(Errors.BaseQuestionAnswer.InvalidScore.Description)
                .Must(score => score % 1 == 0) // Solo enteros
                .WithMessage(Errors.BaseQuestionAnswer.InvalidScale.Description);
        });
    }
}

