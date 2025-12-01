using Domain.Entities.OpenAI;

namespace Domain.Abstractions;

public interface IAiUsageLogRepository : IRepository<AiUsageLog, AiUsageLogId>
{
}
