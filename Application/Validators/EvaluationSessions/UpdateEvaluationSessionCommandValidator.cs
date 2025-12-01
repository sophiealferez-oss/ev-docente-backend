
using Application.UseCase.EvaluationSessions.Commands.Update;
using Domain.DomainErrors;
using Domain.Entities.EvaluationSessions;

namespace Application.Validators.EvaluationSessions;

public class UpdateEvaluationSessionCommandValidator : AbstractValidator<UpdateEvaluationSessionCommand>
{
    public UpdateEvaluationSessionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(status => EvaluationSessionStatus.IsValid(status))
            .WithErrorCode(Errors.EvaluationSession.InvalidStatus.Code)
            .WithMessage(Errors.EvaluationSession.InvalidStatus.Description);
    }
}
