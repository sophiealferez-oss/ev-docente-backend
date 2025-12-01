using Domain.Abstractions;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.BaseQuestionAnswers;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence.Repositories.Common;

namespace Infrastructure.Persistence.Repositories;

internal sealed class CustomQuestionAnswerRepository : Repository<CustomQuestionAnswer, CustomQuestionAnswerId>, ICustomQuestionAnswerRepository
{
    public CustomQuestionAnswerRepository(EvaluacionDocenteDbContext dbContext) : base(dbContext)
    {
    }

    public Task<CustomQuestionAnswer?> GetLatestForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        return DbContext.Set<CustomQuestionAnswer>()
            .Where(a => a.EvaluationSessionId == sessionId)
            .OrderByDescending(a => a.AnsweredAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<CustomQuestionAnswer?> GetById(CustomQuestionAnswerId id)
    {
        return await DbContext.Set<CustomQuestionAnswer>().FirstOrDefaultAsync(cqa => cqa.Id == id);
    }

    public async Task<bool> AlreadyExists(EvaluationSessionId evaluationSessionId, CustomQuestionId customQuestionId)
    {
        return await DbContext.Set<CustomQuestionAnswer>()
            .AnyAsync(cqa => cqa.EvaluationSessionId == evaluationSessionId && cqa.CustomQuestionId == customQuestionId);
    }

    public Task<List<CustomQuestionAnswer>> GetAllForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        return DbContext.Set<CustomQuestionAnswer>()
            .Where(a => a.EvaluationSessionId == sessionId && !a.IsDeleted)
            .Include(a => a.CustomQuestion)
            .OrderBy(a => a.AnsweredAt)
            .ToListAsync(cancellationToken);
    }

    public Task<List<CustomQuestionAnswer>> GetByBaseAnswerIdAsync(BaseQuestionAnswerId baseAnswerId, CancellationToken cancellationToken)
    {
        return DbContext.Set<CustomQuestionAnswer>()
            .Where(a => !a.IsDeleted && 
                       a.CustomQuestion.BaseQuestionAnswerId == baseAnswerId && 
                       !a.CustomQuestion.IsDeleted)
            .Include(a => a.CustomQuestion)
            .OrderBy(a => a.AnsweredAt)
            .ToListAsync(cancellationToken);
    }
}