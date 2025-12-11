using Domain.Entities.Students;
using Domain.Entities.WhatsApp;
using Domain.Specifications;
using Infrastructure.Persistence.Repositories.Common;

namespace Infrastructure.Persistence.Repositories;

public class WhatsAppMessageRepository : Repository<WhatsAppMessage, WhatsAppMessageId>, IWhatsAppMessageRepository
{
    public WhatsAppMessageRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<WhatsAppMessage?> GetByMetaMessageIdAsync(
        string metaMessageId, 
        CancellationToken cancellationToken = default)
    {
        return await DbContext.WhatsAppMessages
            .FirstOrDefaultAsync(m => m.MetaMessageId == metaMessageId, cancellationToken);
    }

    public async Task<IReadOnlyList<WhatsAppMessage>> GetByPhoneNumberAsync(
        string phoneNumber, 
        int? limit = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedPhone = NormalizePhoneNumber(phoneNumber);
        
        var query = DbContext.WhatsAppMessages
            .Where(m => m.PhoneNumber == normalizedPhone)
            .OrderByDescending(m => m.CreatedAt);

        if (limit.HasValue)
        {
            query = (IOrderedQueryable<WhatsAppMessage>)query.Take(limit.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WhatsAppMessage>> GetByStudentIdAsync(
        StudentId studentId, 
        int? limit = null,
        CancellationToken cancellationToken = default)
    {
        var query = DbContext.WhatsAppMessages
            .Where(m => m.StudentId == studentId)
            .OrderByDescending(m => m.CreatedAt);

        if (limit.HasValue)
        {
            query = (IOrderedQueryable<WhatsAppMessage>)query.Take(limit.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WhatsAppMessage>> GetByStatusAsync(
        MessageStatus status, 
        CancellationToken cancellationToken = default)
    {
        return await DbContext.WhatsAppMessages
            .Where(m => m.Status == status)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WhatsAppMessage>> GetPendingRetriesAsync(
        int maxRetries = 3, 
        CancellationToken cancellationToken = default)
    {
        return await DbContext.WhatsAppMessages
            .Where(m => 
                m.Direction == MessageDirection.Outbound &&
                (m.Status == MessageStatus.Queued || m.Status == MessageStatus.Failed) && 
                m.RetryCount < maxRetries)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByMetaMessageIdAsync(
        string metaMessageId, 
        CancellationToken cancellationToken = default)
    {
        return await DbContext.WhatsAppMessages
            .AnyAsync(m => m.MetaMessageId == metaMessageId, cancellationToken);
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
