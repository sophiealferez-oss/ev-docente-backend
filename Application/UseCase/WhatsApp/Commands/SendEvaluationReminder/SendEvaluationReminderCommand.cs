using Application.Abstractions.Messaging;

namespace Application.UseCase.WhatsApp.Commands.SendEvaluationReminder;

/// <summary>
/// Command para enviar un recordatorio de evaluación a un estudiante
/// </summary>
public sealed record SendEvaluationReminderCommand(
    Guid StudentId,
    Guid? EvaluationSessionId = null,
    string? CustomMessage = null
) : ICommand<SendEvaluationReminderResponse>;

/// <summary>
/// Respuesta del envío del recordatorio
/// </summary>
public sealed record SendEvaluationReminderResponse(
    bool Success,
    string? MessageId,
    string? PhoneNumber,
    string? ErrorMessage = null
);
