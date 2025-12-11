using Application.UseCase.WhatsApp.Commands.ProcessIncomingMessage;
using Domain.DomainErrors;

namespace Application.Validators.WhatsApp;

public class ProcessIncomingMessageCommandValidator : AbstractValidator<ProcessIncomingMessageCommand>
{
    public ProcessIncomingMessageCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage(Errors.WhatsApp.InvalidPhoneNumber.Description)
            .MinimumLength(10)
            .WithMessage("El número de teléfono debe tener al menos 10 dígitos")
            .MaximumLength(15)
            .WithMessage("El número de teléfono no puede tener más de 15 dígitos");

        RuleFor(x => x.MetaMessageId)
            .NotEmpty()
            .WithMessage("El ID del mensaje de Meta es requerido");

        RuleFor(x => x.Content)
            .MaximumLength(4096)
            .WithMessage("El contenido del mensaje no puede exceder 4096 caracteres");
    }
}
