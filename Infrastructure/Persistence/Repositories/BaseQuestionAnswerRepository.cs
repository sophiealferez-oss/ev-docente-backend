using Domain.Abstractions;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.EvaluationSessions;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Common.Querying;

namespace Infrastructure.Persistence.Repositories;

internal sealed class BaseQuestionAnswerRepository : Repository<BaseQuestionAnswer, BaseQuestionAnswerId>, IBaseQuestionAnswerRepository
{
    public BaseQuestionAnswerRepository(EvaluacionDocenteDbContext dbContext) : base(dbContext)
    {
    }

    public Task<BaseQuestionAnswer?> GetLatestForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        return DbContext.Set<BaseQuestionAnswer>()
            .AsNoTracking() // Deshabilitar seguimiento para mejor rendimiento en lecturas
            .Where(a => a.EvaluationSessionId == sessionId && !a.IsDeleted)
            .OrderByDescending(a => a.AnsweredAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<List<BaseQuestionId>> GetAnsweredIdsForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        return DbContext.Set<BaseQuestionAnswer>()
            .AsNoTracking() // Deshabilitar seguimiento para mejor rendimiento
            .Where(a => a.EvaluationSessionId == sessionId && !a.IsDeleted)
            .Select(a => a.BaseQuestionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<BaseQuestionAnswer?> GetById(BaseQuestionAnswerId id)
    {
        return await DbContext.Set<BaseQuestionAnswer>()
            .AsNoTracking() // Deshabilitar seguimiento para mejor rendimiento
            .FirstOrDefaultAsync(bqa => bqa.Id == id && !bqa.IsDeleted);
    }

    public async Task<bool> AlreadyExists(EvaluationSessionId evaluationSessionId, BaseQuestionId baseQuestionId)
    {
        return await DbContext.Set<BaseQuestionAnswer>()
            .AsNoTracking() // Deshabilitar seguimiento para mejor rendimiento
            .AnyAsync(bqa => bqa.EvaluationSessionId == evaluationSessionId && bqa.BaseQuestionId == baseQuestionId && !bqa.IsDeleted);
    }

    public Task<List<BaseQuestionAnswer>> GetAllForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        return DbContext.Set<BaseQuestionAnswer>()
            .AsNoTracking() // Deshabilitar seguimiento para mejor rendimiento
            .Where(a => a.EvaluationSessionId == sessionId && !a.IsDeleted)
            .Include(a => a.BaseQuestion)
            .OrderBy(a => a.AnsweredAt)
            .ToListAsync(cancellationToken);
    }

    public Task<decimal?> GetAverageScoreForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        return DbContext.Set<BaseQuestionAnswer>()
            .AsNoTracking() // Deshabilitar seguimiento para mejor rendimiento
            .Where(a => a.EvaluationSessionId == sessionId && !a.IsDeleted)
            .Where(a => a.Score != null) // Separar el filtro para que el compilador lo reconozca
            .Select(a => (decimal?)a.Score!.Value) // Usar operador ! para indicar que no es nulo
            .AverageAsync(cancellationToken);
    }

    public Task<List<BaseQuestionAnswer>> GetWithBaseQuestionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        return DbContext.Set<BaseQuestionAnswer>()
            .AsNoTracking() // Deshabilitar seguimiento para mejor rendimiento
            .Include(a => a.BaseQuestion) // Cargar relación con pregunta base
            .Where(a => a.EvaluationSessionId == sessionId && !a.IsDeleted)
            .OrderBy(a => a.BaseQuestion != null ? a.BaseQuestion.Order : 0) // Ordenar por el orden de la pregunta base
            .ToListAsync(cancellationToken);
    }

    public async Task<PaginatedList<TDto>> GetProjectedFilteredPaginatedAsync<TDto>(
        Expression<Func<BaseQuestionAnswer, bool>> criteria,
        Expression<Func<BaseQuestionAnswer, object>>? orderBy,
        bool isAscending,
        int skip,
        int take,
        Expression<Func<BaseQuestionAnswer, TDto>> selector,
        CancellationToken cancellationToken = default)
    {
        var query = DbContext.Set<BaseQuestionAnswer>().AsNoTracking().Where(criteria);

        if (orderBy != null)
        {
            query = isAscending ? query.OrderBy(orderBy) : query.OrderByDescending(orderBy);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip(skip)
            .Take(take)
            .Select(selector)
            .ToListAsync(cancellationToken);

        return new PaginatedList<TDto>(items, totalCount, (skip / take) + 1, take);
    }
}
