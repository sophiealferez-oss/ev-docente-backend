using Application.UseCase.WhatsApp.Commands.SendBulkReminders;

namespace Application.Validators.WhatsApp;

public class SendBulkRemindersCommandValidator : AbstractValidator<SendBulkRemindersCommand>
{
    public SendBulkRemindersCommandValidator()
    {
        RuleFor(x => x.BatchSize)
            .GreaterThan(0)
            .When(x => x.BatchSize.HasValue)
            .WithMessage("El tamaño del lote debe ser mayor a 0")
            .LessThanOrEqualTo(1000)
            .When(x => x.BatchSize.HasValue)
            .WithMessage("El tamaño del lote no puede exceder 1000");

        RuleFor(x => x.DelayBetweenBatchesMs)
            .GreaterThanOrEqualTo(100)
            .When(x => x.DelayBetweenBatchesMs.HasValue)
            .WithMessage("El delay entre lotes debe ser al menos 100ms")
            .LessThanOrEqualTo(60000)
            .When(x => x.DelayBetweenBatchesMs.HasValue)
            .WithMessage("El delay entre lotes no puede exceder 60 segundos");
    }
}
