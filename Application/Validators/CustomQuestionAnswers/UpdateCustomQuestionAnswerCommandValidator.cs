
using Application.UseCase.CustomQuestionAnswers.Commands.Update;


namespace Application.Validators.CustomQuestionAnswers;

public class UpdateCustomQuestionAnswerCommandValidator : AbstractValidator<UpdateCustomQuestionAnswerCommand>
{
    public UpdateCustomQuestionAnswerCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.StudentAnswer).NotEmpty();
    }
}
