namespace Application.UseCase.WhatsApp.Queries.GetMessagesByStudent;

/// <summary>
/// Query para obtener el historial de mensajes de un estudiante
/// </summary>
public record GetMessagesByStudentQuery(Guid StudentId, int Limit = 50) : IRequest<ErrorOr<MessageHistoryResponse>>;

/// <summary>
/// Respuesta con el historial de mensajes
/// </summary>
public record MessageHistoryResponse(
    Guid StudentId,
    string? StudentName,
    int TotalMessages,
    List<MessageResponse> Messages
);

/// <summary>
/// Respuesta individual de mensaje
/// </summary>
public record MessageResponse(
    Guid Id,
    string? MetaMessageId,
    string PhoneNumber,
    string Direction,
    string Type,
    string? Content,
    string? TemplateName,
    string Status,
    string? ErrorCode,
    string? ErrorMessage,
    int RetryCount,
    DateTime CreatedAt,
    DateTime? SentAt,
    DateTime? DeliveredAt,
    DateTime? ReadAt
);
