using Application.UseCase.WhatsApp.Commands.NotifyCutClosed;
using Domain.DomainErrors;

namespace Application.Validators.WhatsApp;

public class NotifyCutClosedCommandValidator : AbstractValidator<NotifyCutClosedCommand>
{
    public NotifyCutClosedCommandValidator()
    {
        RuleFor(x => x.CutId)
            .NotEmpty()
            .WithMessage(Errors.Cut.NotFound.Description);
    }
}
