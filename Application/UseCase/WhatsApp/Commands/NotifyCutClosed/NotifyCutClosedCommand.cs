namespace Application.UseCase.WhatsApp.Commands.NotifyCutClosed;

/// <summary>
/// Command para notificar a los estudiantes que un corte ha cerrado
/// </summary>
public record NotifyCutClosedCommand(Guid CutId) : IRequest<ErrorOr<NotifyCutClosedResponse>>;

/// <summary>
/// Respuesta del comando de notificación de cierre de corte
/// </summary>
public record NotifyCutClosedResponse(
    Guid CutId,
    string CutName,
    int TotalStudents,
    int NotificationsSent,
    int NotificationsFailed,
    int ConversationsCompleted
);
