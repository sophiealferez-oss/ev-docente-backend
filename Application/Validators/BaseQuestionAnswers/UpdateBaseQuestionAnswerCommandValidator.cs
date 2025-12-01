
using Application.UseCase.BaseQuestionAnswers.Commands.Update;
using Domain.DomainErrors;

namespace Application.Validators.BaseQuestionAnswers;

public class UpdateBaseQuestionAnswerCommandValidator : AbstractValidator<UpdateBaseQuestionAnswerCommand>
{
    public UpdateBaseQuestionAnswerCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Score)
            .NotEmpty()
            .When(x => x.Score != null)
            .WithMessage(Errors.BaseQuestionAnswer.InvalidScore.Description);

        When(x => x.Score != null, () =>
        {
            RuleFor(x => x.Score!.Value)
                .InclusiveBetween(1, 5)
                .WithMessage(Errors.BaseQuestionAnswer.InvalidScore.Description)
                .Must(score => decimal.Round(score, 1) == score)
                .WithMessage(Errors.BaseQuestionAnswer.InvalidScale.Description);
        });

        RuleFor(x => x.StudentAnswer)
            .MaximumLength(1000)
            .WithMessage(Errors.BaseQuestionAnswer.AnswerTooLong.Description);
    }
}
