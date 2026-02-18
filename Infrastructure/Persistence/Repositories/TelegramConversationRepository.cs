using Domain.Entities.Students;
using Domain.Entities.Telegram;
using Domain.Entities.WhatsApp;
using Infrastructure.Persistence.Repositories.Common;

namespace Infrastructure.Persistence.Repositories;

public class TelegramConversationRepository : Repository<TelegramConversation, TelegramConversationId>, ITelegramConversationRepository
{
    public TelegramConversationRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<TelegramConversation?> GetByChatIdAsync(
        long chatId, CancellationToken cancellationToken = default)
    {
        return await DbContext.TelegramConversations
            .FirstOrDefaultAsync(c => c.ChatId == chatId, cancellationToken);
    }

    public async Task<TelegramConversation?> GetActiveByChatIdAsync(
        long chatId, CancellationToken cancellationToken = default)
    {
        return await DbContext.TelegramConversations
            .FirstOrDefaultAsync(c =>
                c.ChatId == chatId &&
                c.State != ConversationState.Completed &&
                c.State != ConversationState.Cancelled &&
                c.State != ConversationState.Expired,
                cancellationToken);
    }

    public async Task<IReadOnlyList<TelegramConversation>> GetByStudentIdAsync(
        StudentId studentId, CancellationToken cancellationToken = default)
    {
        return await DbContext.TelegramConversations
            .Where(c => c.StudentId == studentId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TelegramConversation>> GetByStateAsync(
        ConversationState state, CancellationToken cancellationToken = default)
    {
        return await DbContext.TelegramConversations
            .Where(c => c.State == state)
            .OrderBy(c => c.LastMessageAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TelegramConversation>> GetExpiredConversationsAsync(
        TimeSpan inactivityThreshold, CancellationToken cancellationToken = default)
    {
        var cutoffTime = DateTime.UtcNow - inactivityThreshold;

        return await DbContext.TelegramConversations
            .Where(c =>
                (c.State == ConversationState.Idle ||
                 c.State == ConversationState.AwaitingStart ||
                 c.State == ConversationState.InEvaluation ||
                 c.State == ConversationState.AwaitingRating ||
                 c.State == ConversationState.AwaitingText) &&
                (c.LastMessageAt == null || c.LastMessageAt < cutoffTime))
            .ToListAsync(cancellationToken);
    }

    public async Task<TelegramConversation> GetOrCreateAsync(
        long chatId, string? username = null, string? firstName = null,
        StudentId? studentId = null, CancellationToken cancellationToken = default)
    {
        var conversation = await DbContext.TelegramConversations
            .FirstOrDefaultAsync(c => c.ChatId == chatId, cancellationToken);

        if (conversation == null)
        {
            conversation = TelegramConversation.Create(chatId, username, firstName, studentId);
            Add(conversation);
        }
        else if (studentId != null && conversation.StudentId == null)
        {
            conversation.AssociateStudent(studentId);
        }

        return conversation;
    }
}
