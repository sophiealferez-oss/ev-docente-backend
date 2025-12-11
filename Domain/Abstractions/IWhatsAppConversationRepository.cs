using Domain.Entities.Students;
using Domain.Entities.WhatsApp;

namespace Domain.Abstractions;

/// <summary>
/// Repositorio para conversaciones de WhatsApp
/// </summary>
public interface IWhatsAppConversationRepository : IRepository<WhatsAppConversation, WhatsAppConversationId>
{
    /// <summary>
    /// Obtiene una conversación por número de teléfono
    /// </summary>
    Task<WhatsAppConversation?> GetByPhoneNumberAsync(
        string phoneNumber, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene la conversación activa por número de teléfono (no Completed, Cancelled, ni Expired)
    /// </summary>
    Task<WhatsAppConversation?> GetActiveByPhoneNumberAsync(
        string phoneNumber, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene conversaciones por ID de estudiante
    /// </summary>
    Task<IReadOnlyList<WhatsAppConversation>> GetByStudentIdAsync(
        StudentId studentId, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene conversaciones por estado
    /// </summary>
    Task<IReadOnlyList<WhatsAppConversation>> GetByStateAsync(
        ConversationState state, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene conversaciones expiradas (para limpieza)
    /// </summary>
    Task<IReadOnlyList<WhatsAppConversation>> GetExpiredConversationsAsync(
        TimeSpan inactivityThreshold,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Obtiene o crea una conversación para un número de teléfono
    /// </summary>
    Task<WhatsAppConversation> GetOrCreateAsync(
        string phoneNumber, 
        StudentId? studentId = null,
        CancellationToken cancellationToken = default);
}
