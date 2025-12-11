using Domain.Abstractions;
using Domain.Entities.WhatsApp;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs;

/// <summary>
/// Job que limpia conversaciones expiradas de WhatsApp.
/// Se ejecuta cada hora para limpiar conversaciones que han expirado
/// o que llevan más de 48 horas sin actividad.
/// </summary>
public class ConversationCleanupJob
{
    private readonly IWhatsAppConversationRepository _conversationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ConversationCleanupJob> _logger;

    public ConversationCleanupJob(
        IWhatsAppConversationRepository conversationRepository,
        IUnitOfWork unitOfWork,
        ILogger<ConversationCleanupJob> logger)
    {
        _conversationRepository = conversationRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting conversation cleanup job at {Time}", DateTime.UtcNow);

        try
        {
            // Obtener todas las conversaciones expiradas (inactivas por más de 48 horas)
            var inactivityThreshold = TimeSpan.FromHours(48);
            var expiredConversations = await _conversationRepository.GetExpiredConversationsAsync(inactivityThreshold, cancellationToken);
            
            var cleanedCount = 0;
            foreach (var conversation in expiredConversations)
            {
                try
                {
                    // Marcar la conversación como expirada/completada
                    conversation.Expire();
                    _conversationRepository.Update(conversation);
                    cleanedCount++;
                    
                    _logger.LogDebug(
                        "Cleaned up expired conversation {ConversationId} for phone {PhoneNumber}",
                        conversation.Id.Value,
                        conversation.PhoneNumber);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error cleaning up conversation {ConversationId}",
                        conversation.Id.Value);
                }
            }

            // Guardar todos los cambios
            if (cleanedCount > 0)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            _logger.LogInformation(
                "Conversation cleanup job completed. Cleaned {Count} expired conversations",
                cleanedCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during conversation cleanup job");
            throw;
        }
    }
}
