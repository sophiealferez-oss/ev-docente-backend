using Domain.Abstractions;
using Domain.Entities.OpenAI;
using Infrastructure.Persistence.Repositories.Common;

namespace Infrastructure.Persistence.Repositories;

internal sealed class AiUsageLogRepository : Repository<AiUsageLog, AiUsageLogId>, IAiUsageLogRepository
{
    public AiUsageLogRepository(EvaluacionDocenteDbContext dbContext) : base(dbContext)
    {
    }
}
