using Domain.Entities.Students;
using Domain.Entities.Telegram;
using Domain.Entities.WhatsApp;

namespace Domain.Abstractions;

public interface ITelegramConversationRepository : IRepository<TelegramConversation, TelegramConversationId>
{
    Task<TelegramConversation?> GetByChatIdAsync(
        long chatId,
        CancellationToken cancellationToken = default);

    Task<TelegramConversation?> GetActiveByChatIdAsync(
        long chatId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TelegramConversation>> GetByStudentIdAsync(
        StudentId studentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TelegramConversation>> GetByStateAsync(
        ConversationState state,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TelegramConversation>> GetExpiredConversationsAsync(
        TimeSpan inactivityThreshold,
        CancellationToken cancellationToken = default);

    Task<TelegramConversation> GetOrCreateAsync(
        long chatId,
        string? username = null,
        string? firstName = null,
        StudentId? studentId = null,
        CancellationToken cancellationToken = default);
}
