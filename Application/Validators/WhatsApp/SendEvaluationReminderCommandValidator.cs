using Application.UseCase.WhatsApp.Commands.SendEvaluationReminder;
using Domain.DomainErrors;

namespace Application.Validators.WhatsApp;

public class SendEvaluationReminderCommandValidator : AbstractValidator<SendEvaluationReminderCommand>
{
    public SendEvaluationReminderCommandValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty()
            .WithMessage(Errors.WhatsApp.StudentNotFound.Description);
    }
}
