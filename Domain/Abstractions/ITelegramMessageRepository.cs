using Domain.Entities.Students;
using Domain.Entities.Telegram;
using Domain.Entities.WhatsApp;

namespace Domain.Abstractions;

public interface ITelegramMessageRepository : IRepository<TelegramMessage, TelegramMessageId>
{
    Task<TelegramMessage?> GetByTelegramMessageIdAsync(
        int telegramMessageId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TelegramMessage>> GetByChatIdAsync(
        long chatId,
        int? limit = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TelegramMessage>> GetByStudentIdAsync(
        StudentId studentId,
        int? limit = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TelegramMessage>> GetByStatusAsync(
        MessageStatus status,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByTelegramMessageIdAsync(
        int telegramMessageId,
        CancellationToken cancellationToken = default);
}
