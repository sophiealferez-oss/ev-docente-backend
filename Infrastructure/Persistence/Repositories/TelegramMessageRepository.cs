using Domain.Entities.Students;
using Domain.Entities.Telegram;
using Domain.Entities.WhatsApp;
using Infrastructure.Persistence.Repositories.Common;

namespace Infrastructure.Persistence.Repositories;

public class TelegramMessageRepository : Repository<TelegramMessage, TelegramMessageId>, ITelegramMessageRepository
{
    public TelegramMessageRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<TelegramMessage?> GetByTelegramMessageIdAsync(
        int telegramMessageId, CancellationToken cancellationToken = default)
    {
        return await DbContext.TelegramMessages
            .FirstOrDefaultAsync(m => m.TelegramMessageIdValue == telegramMessageId, cancellationToken);
    }

    public async Task<IReadOnlyList<TelegramMessage>> GetByChatIdAsync(
        long chatId, int? limit = null, CancellationToken cancellationToken = default)
    {
        var query = DbContext.TelegramMessages
            .Where(m => m.ChatId == chatId)
            .OrderByDescending(m => m.CreatedAt);

        if (limit.HasValue)
            query = (IOrderedQueryable<TelegramMessage>)query.Take(limit.Value);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TelegramMessage>> GetByStudentIdAsync(
        StudentId studentId, int? limit = null, CancellationToken cancellationToken = default)
    {
        var query = DbContext.TelegramMessages
            .Where(m => m.StudentId == studentId)
            .OrderByDescending(m => m.CreatedAt);

        if (limit.HasValue)
            query = (IOrderedQueryable<TelegramMessage>)query.Take(limit.Value);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TelegramMessage>> GetByStatusAsync(
        MessageStatus status, CancellationToken cancellationToken = default)
    {
        return await DbContext.TelegramMessages
            .Where(m => m.Status == status)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByTelegramMessageIdAsync(
        int telegramMessageId, CancellationToken cancellationToken = default)
    {
        return await DbContext.TelegramMessages
            .AnyAsync(m => m.TelegramMessageIdValue == telegramMessageId, cancellationToken);
    }
}
