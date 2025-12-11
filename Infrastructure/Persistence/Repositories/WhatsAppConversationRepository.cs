using Domain.Entities.Students;
using Domain.Entities.WhatsApp;
using Domain.Specifications;
using Infrastructure.Persistence.Repositories.Common;

namespace Infrastructure.Persistence.Repositories;

public class WhatsAppConversationRepository : Repository<WhatsAppConversation, WhatsAppConversationId>, IWhatsAppConversationRepository
{
    public WhatsAppConversationRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<WhatsAppConversation?> GetByPhoneNumberAsync(
        string phoneNumber, 
        CancellationToken cancellationToken = default)
    {
        var normalizedPhone = NormalizePhoneNumber(phoneNumber);
        
        return await DbContext.WhatsAppConversations
            .FirstOrDefaultAsync(c => c.PhoneNumber == normalizedPhone, cancellationToken);
    }

    public async Task<WhatsAppConversation?> GetActiveByPhoneNumberAsync(
        string phoneNumber, 
        CancellationToken cancellationToken = default)
    {
        var normalizedPhone = NormalizePhoneNumber(phoneNumber);
        
        // Una conversación activa es aquella que no está en estado terminal
        return await DbContext.WhatsAppConversations
            .FirstOrDefaultAsync(c => 
                c.PhoneNumber == normalizedPhone &&
                c.State != ConversationState.Completed &&
                c.State != ConversationState.Cancelled &&
                c.State != ConversationState.Expired, 
                cancellationToken);
    }

    public async Task<IReadOnlyList<WhatsAppConversation>> GetByStudentIdAsync(
        StudentId studentId, 
        CancellationToken cancellationToken = default)
    {
        return await DbContext.WhatsAppConversations
            .Where(c => c.StudentId == studentId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WhatsAppConversation>> GetByStateAsync(
        ConversationState state, 
        CancellationToken cancellationToken = default)
    {
        return await DbContext.WhatsAppConversations
            .Where(c => c.State == state)
            .OrderBy(c => c.LastMessageAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WhatsAppConversation>> GetExpiredConversationsAsync(
        TimeSpan inactivityThreshold,
        CancellationToken cancellationToken = default)
    {
        var cutoffTime = DateTime.UtcNow - inactivityThreshold;
        
        return await DbContext.WhatsAppConversations
            .Where(c => 
                // Conversaciones en estados activos que están inactivas
                (c.State == ConversationState.Idle ||
                 c.State == ConversationState.AwaitingStart ||
                 c.State == ConversationState.InEvaluation ||
                 c.State == ConversationState.AwaitingRating ||
                 c.State == ConversationState.AwaitingText) &&
                (c.LastMessageAt == null || c.LastMessageAt < cutoffTime))
            .ToListAsync(cancellationToken);
    }

    public async Task<WhatsAppConversation> GetOrCreateAsync(
        string phoneNumber, 
        StudentId? studentId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedPhone = NormalizePhoneNumber(phoneNumber);
        
        var conversation = await DbContext.WhatsAppConversations
            .FirstOrDefaultAsync(c => c.PhoneNumber == normalizedPhone, cancellationToken);

        if (conversation == null)
        {
            conversation = WhatsAppConversation.Create(normalizedPhone, studentId);
            Add(conversation);
        }
        else if (studentId != null && conversation.StudentId == null)
        {
            // Si la conversación existe pero no tiene estudiante asociado, lo asociamos
            conversation.AssociateStudent(studentId);
        }

        return conversation;
    }

    private static string NormalizePhoneNumber(string phoneNumber)
    {
        var normalized = phoneNumber.Replace(" ", "").Replace("-", "").Replace("+", "");
        
        if (normalized.Length == 10)
        {
            normalized = "57" + normalized;
        }
        
        return normalized;
    }
}
