using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;
using Domain.Primitives;

namespace Domain.Entities.WhatsApp;

/// <summary>
/// Entidad que representa un mensaje de WhatsApp (entrante o saliente)
/// </summary>
public sealed class WhatsAppMessage : AggregateRoot<WhatsAppMessageId>
{
    /// <summary>
    /// ID del mensaje en Meta (wamid)
    /// </summary>
    public string? MetaMessageId { get; private set; }
    
    /// <summary>
    /// Número de teléfono del usuario (formato internacional sin +)
    /// </summary>
    public string PhoneNumber { get; private set; }
    
    /// <summary>
    /// Dirección del mensaje (Inbound/Outbound)
    /// </summary>
    public MessageDirection Direction { get; private set; }
    
    /// <summary>
    /// Tipo de mensaje (Text/Template/Interactive)
    /// </summary>
    public MessageType Type { get; private set; }
    
    /// <summary>
    /// Contenido del mensaje
    /// </summary>
    public string? Content { get; private set; }
    
    /// <summary>
    /// Nombre del template (si aplica)
    /// </summary>
    public string? TemplateName { get; private set; }
    
    /// <summary>
    /// Estado del mensaje
    /// </summary>
    public MessageStatus Status { get; private set; }
    
    /// <summary>
    /// Código de error (si falló)
    /// </summary>
    public string? ErrorCode { get; private set; }
    
    /// <summary>
    /// Mensaje de error (si falló)
    /// </summary>
    public string? ErrorMessage { get; private set; }
    
    /// <summary>
    /// ID del estudiante relacionado (opcional)
    /// </summary>
    public StudentId? StudentId { get; private set; }
    
    /// <summary>
    /// ID de la sesión de evaluación relacionada (opcional)
    /// </summary>
    public EvaluationSessionId? EvaluationSessionId { get; private set; }
    
    /// <summary>
    /// Número de intentos de envío
    /// </summary>
    public int RetryCount { get; private set; }
    
    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime CreatedAt { get; private set; }
    
    /// <summary>
    /// Fecha de envío
    /// </summary>
    public DateTime? SentAt { get; private set; }
    
    /// <summary>
    /// Fecha de entrega
    /// </summary>
    public DateTime? DeliveredAt { get; private set; }
    
    /// <summary>
    /// Fecha de lectura
    /// </summary>
    public DateTime? ReadAt { get; private set; }
    
    // Navegación
    public Student? Student { get; private set; }
    public EvaluationSession? EvaluationSession { get; private set; }

    // Constructor privado para EF Core
    private WhatsAppMessage()
    {
        PhoneNumber = string.Empty;
    }

    private WhatsAppMessage(
        WhatsAppMessageId id,
        string phoneNumber,
        MessageDirection direction,
        MessageType type,
        string? content,
        string? templateName,
        StudentId? studentId,
        EvaluationSessionId? evaluationSessionId)
        : base(id)
    {
        PhoneNumber = phoneNumber;
        Direction = direction;
        Type = type;
        Content = content;
        TemplateName = templateName;
        StudentId = studentId;
        EvaluationSessionId = evaluationSessionId;
        Status = direction == MessageDirection.Outbound ? MessageStatus.Queued : MessageStatus.Delivered;
        RetryCount = 0;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Crea un mensaje saliente (del bot al usuario)
    /// </summary>
    public static WhatsAppMessage CreateOutbound(
        string phoneNumber,
        MessageType type,
        string content,
        string? templateName = null,
        StudentId? studentId = null,
        EvaluationSessionId? evaluationSessionId = null)
    {
        return new WhatsAppMessage(
            WhatsAppMessageId.New(),
            NormalizePhoneNumber(phoneNumber),
            MessageDirection.Outbound,
            type,
            content,
            templateName,
            studentId,
            evaluationSessionId);
    }

    /// <summary>
    /// Crea un mensaje entrante (del usuario al bot)
    /// </summary>
    public static WhatsAppMessage CreateInbound(
        string metaMessageId,
        string phoneNumber,
        MessageType type,
        string content,
        StudentId? studentId = null,
        EvaluationSessionId? evaluationSessionId = null)
    {
        var message = new WhatsAppMessage(
            WhatsAppMessageId.New(),
            NormalizePhoneNumber(phoneNumber),
            MessageDirection.Inbound,
            type,
            content,
            null,
            studentId,
            evaluationSessionId);
        
        message.MetaMessageId = metaMessageId;
        message.Status = MessageStatus.Delivered;
        message.DeliveredAt = DateTime.UtcNow;
        
        return message;
    }

    /// <summary>
    /// Marca el mensaje como enviado
    /// </summary>
    public void MarkAsSent(string metaMessageId)
    {
        MetaMessageId = metaMessageId;
        Status = MessageStatus.Sent;
        SentAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca el mensaje como entregado
    /// </summary>
    public void MarkAsDelivered()
    {
        Status = MessageStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca el mensaje como leído
    /// </summary>
    public void MarkAsRead()
    {
        Status = MessageStatus.Read;
        ReadAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marca el mensaje como fallido
    /// </summary>
    public void MarkAsFailed(string errorCode, string errorMessage)
    {
        Status = MessageStatus.Failed;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    /// <summary>
    /// Incrementa el contador de reintentos
    /// </summary>
    public void IncrementRetry()
    {
        RetryCount++;
    }

    /// <summary>
    /// Asocia el mensaje a un estudiante
    /// </summary>
    public void AssociateStudent(StudentId studentId)
    {
        StudentId = studentId;
    }

    /// <summary>
    /// Asocia el mensaje a una sesión de evaluación
    /// </summary>
    public void AssociateEvaluationSession(EvaluationSessionId evaluationSessionId)
    {
        EvaluationSessionId = evaluationSessionId;
    }

    /// <summary>
    /// Normaliza el número de teléfono al formato internacional sin +
    /// </summary>
    private static string NormalizePhoneNumber(string phoneNumber)
    {
        // Eliminar espacios, guiones y el símbolo +
        var normalized = phoneNumber.Replace(" ", "").Replace("-", "").Replace("+", "");
        
        // Si no tiene código de país (10 dígitos), agregar 57 (Colombia)
        if (normalized.Length == 10)
        {
            normalized = "57" + normalized;
        }
        
        return normalized;
    }
}
