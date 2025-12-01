using Application.UseCase.CustomQuestions.Commands.Create;
using Domain.DomainErrors;

namespace Application.Validators.CustomQuestions;

public class CreateCustomQuestionCommandValidator : AbstractValidator<CreateCustomQuestionCommand>
{
    public CreateCustomQuestionCommandValidator()
    {
        RuleFor(x => x.BaseQuestionAnswerId).NotEmpty();
        RuleFor(x => x.StatementCustom).NotEmpty().WithMessage(Errors.CustomQuestion.StatementCannotBeEmpty.Description).MaximumLength(500).WithMessage(Errors.CustomQuestion.StatementTooLong.Description);
    }
}