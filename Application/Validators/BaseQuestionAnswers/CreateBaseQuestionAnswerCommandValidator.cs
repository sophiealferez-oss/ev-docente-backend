
using Application.UseCase.BaseQuestionAnswers.Commands.Create;
using Domain.ValueObjects;
using Domain.DomainErrors;

namespace Application.Validators.BaseQuestionAnswers;

public class CreateBaseQuestionAnswerCommandValidator : AbstractValidator<CreateBaseQuestionAnswerCommand>
{
    public CreateBaseQuestionAnswerCommandValidator()
    {
        RuleFor(x => x.EvaluationSessionId).NotEmpty();
        RuleFor(x => x.BaseQuestionId).NotEmpty();

        RuleFor(x => x.Score)
            .NotNull()
            .GreaterThan(0)
            .LessThan(6)
            .WithMessage(Errors.BaseQuestionAnswer.InvalidScore.Description)
            .Must(score => score % 1 == 0) // Solo enteros
            .WithMessage(Errors.BaseQuestionAnswer.InvalidScale.Description);

        RuleFor(x => x.StudentAnswer)
            .MaximumLength(1000)
            .WithMessage(Errors.BaseQuestionAnswer.AnswerTooLong.Description);
    }
}
