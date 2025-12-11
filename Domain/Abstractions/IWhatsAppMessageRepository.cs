using Domain.Entities.Students;
using Domain.Entities.WhatsApp;

namespace Domain.Abstractions;

/// <summary>
/// Repositorio para mensajes de WhatsApp
/// </summary>
public interface IWhatsAppMessageRepository : IRepository<WhatsAppMessage, WhatsAppMessageId>
{
    /// <summary>
    /// Obtiene un mensaje por su ID de Meta (wamid)
    /// </summary>
    Task<WhatsAppMessage?> GetByMetaMessageIdAsync(string metaMessageId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene mensajes por número de teléfono
    /// </summary>
    Task<IReadOnlyList<WhatsAppMessage>> GetByPhoneNumberAsync(
        string phoneNumber, 
        int? limit = null,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene mensajes por ID de estudiante
    /// </summary>
    Task<IReadOnlyList<WhatsAppMessage>> GetByStudentIdAsync(
        StudentId studentId, 
        int? limit = null,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene mensajes por estado
    /// </summary>
    Task<IReadOnlyList<WhatsAppMessage>> GetByStatusAsync(
        MessageStatus status, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene mensajes pendientes de reintento (Queued o Failed con retries < maxRetries)
    /// </summary>
    Task<IReadOnlyList<WhatsAppMessage>> GetPendingRetriesAsync(
        int maxRetries = 3, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Verifica si un mensaje ya existe (para idempotencia)
    /// </summary>
    Task<bool> ExistsByMetaMessageIdAsync(string metaMessageId, CancellationToken cancellationToken = default);
}
