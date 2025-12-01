
using Application.UseCase.CustomQuestionAnswers.Commands.Create;
using Domain.DomainErrors;

namespace Application.Validators.CustomQuestionAnswers;

public class CreateCustomQuestionAnswerCommandValidator : AbstractValidator<CreateCustomQuestionAnswerCommand>
{
    public CreateCustomQuestionAnswerCommandValidator()
    {
        RuleFor(x => x.EvaluationSessionId).NotEmpty();
        RuleFor(x => x.CustomQuestionId).NotEmpty();
        RuleFor(x => x.StudentAnswer)
            .NotEmpty().WithMessage(Errors.CustomQuestionAnswer.StudentAnswerCannotBeEmpty.Description)
            .MaximumLength(1000).WithMessage(Errors.CustomQuestionAnswer.AnswerTooLong.Description);
    }
}
