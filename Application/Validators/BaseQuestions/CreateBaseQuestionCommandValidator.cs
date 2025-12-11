
using Application.UseCase.BaseQuestions.Commands.Create;
using Domain.DomainErrors;
using Domain.Entities.BaseQuestions;

namespace Application.Validators.BaseQuestions;

public class CreateBaseQuestionCommandValidator : AbstractValidator<CreateBaseQuestionCommand>
{
    public CreateBaseQuestionCommandValidator()
    {
        RuleFor(x => x.Statement)
            .NotEmpty().WithMessage(Errors.BaseQuestion.StatementCannotBeEmpty.Description)
            .MaximumLength(500).WithMessage(Errors.BaseQuestion.StatementTooLong.Description);

        RuleFor(x => x.Order)
            .GreaterThan(0)
            .WithMessage("El orden de la pregunta debe ser mayor a 0");

        RuleFor(x => x.QuestionType)
            .IsInEnum()
            .WithMessage("El tipo de pregunta no es válido");

        RuleFor(x => x.CutNumber)
            .InclusiveBetween(1, 3)
            .WithMessage("El número de corte debe estar entre 1 y 3");
    }
}
