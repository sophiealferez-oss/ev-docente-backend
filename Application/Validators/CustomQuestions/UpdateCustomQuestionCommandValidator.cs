

using Application.UseCase.CustomQuestions.Commands.Update;
using Domain.DomainErrors;


namespace Application.Validators.CustomQuestions;

    public class UpdateCustomQuestionCommandValidator : AbstractValidator<UpdateCustomQuestionCommand>
    {
        public UpdateCustomQuestionCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.StatementCustom).NotEmpty().WithMessage(Errors.CustomQuestion.StatementCannotBeEmpty.Description).MaximumLength(500).WithMessage(Errors.CustomQuestion.StatementTooLong.Description);
        }
    }
