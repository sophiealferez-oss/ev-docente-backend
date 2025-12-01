
using Application.UseCase.BaseQuestions.Commands.Update;
using Domain.DomainErrors;

namespace Application.Validators.BaseQuestions;

public class UpdateBaseQuestionCommandValidator : AbstractValidator<UpdateBaseQuestionCommand>
{
    public UpdateBaseQuestionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Statement)
            .NotEmpty().WithMessage(Errors.BaseQuestion.StatementCannotBeEmpty.Description)
            .MaximumLength(500).WithMessage(Errors.BaseQuestion.StatementTooLong.Description);
    }
}
