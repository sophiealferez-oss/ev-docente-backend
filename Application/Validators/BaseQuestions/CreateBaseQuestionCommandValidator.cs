
using Application.UseCase.BaseQuestions.Commands.Create;
using Domain.DomainErrors;

namespace Application.Validators.BaseQuestions;

public class CreateBaseQuestionCommandValidator : AbstractValidator<CreateBaseQuestionCommand>
{
    public CreateBaseQuestionCommandValidator()
    {
        RuleFor(x => x.Statement)
            .NotEmpty().WithMessage(Errors.BaseQuestion.StatementCannotBeEmpty.Description)
            .MaximumLength(500).WithMessage(Errors.BaseQuestion.StatementTooLong.Description);
    }
}
