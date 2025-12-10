
using Domain.Entities.BaseQuestions;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Students;
using Domain.Entities.BaseQuestionAnswers;

namespace Infrastructure.Persistence.Repositories;

public class BaseQuestionRepository : Repository<BaseQuestion, BaseQuestionId>, IBaseQuestionRepository
{
    public BaseQuestionRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<BaseQuestion?> GetById(BaseQuestionId id)
    {
        var spec = new BaseSpecification<BaseQuestion>(bq => bq.Id == id);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<bool> AlreadyExists(string statement)
    {
        // Obtener todas las preguntas base y evaluar en cliente para evitar problemas de traducción LINQ
        var allBaseQuestions = await DbContext.Set<BaseQuestion>()
            .ToListAsync();

        // Evaluar en cliente
        return allBaseQuestions.Any(bq => bq.Statement.Value == statement);
    }

    public async Task<BaseQuestion?> GetFirstQuestionForEvaluationSessionAsync(EvaluationSessionId evaluationSessionId, CancellationToken cancellationToken)
    {
        // Assuming BaseQuestions are ordered by creation date and are globally available.
        // A more robust solution would link BaseQuestions to Programs/Modules/Subjects.
        return await DbContext.Set<BaseQuestion>()
            .Where(bq => !bq.IsDeleted)
            .OrderBy(bq => bq.Order)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<BaseQuestion?> GetNextUnansweredQuestionForSessionAndStudentAsync(EvaluationSessionId evaluationSessionId, StudentId studentId, BaseQuestionId currentBaseQuestionId, CancellationToken cancellationToken)
    {
        // Get all BaseQuestionIds already answered by the student in this session
        var answeredQuestionIds = await DbContext.Set<BaseQuestionAnswer>()
            .Where(bqa => bqa.EvaluationSessionId == evaluationSessionId)
            .Select(bqa => bqa.BaseQuestionId)
            .ToListAsync(cancellationToken);

        // Find the next BaseQuestion that has not been answered yet
        return await DbContext.Set<BaseQuestion>()
            .Where(bq => !bq.IsDeleted && !answeredQuestionIds.Contains(bq.Id))
            .OrderBy(bq => bq.Order)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<BaseQuestion>> ListAsync(CancellationToken cancellationToken = default)
    {
        var spec = new BaseSpecification<BaseQuestion>(x => !x.IsDeleted);
        return await FindAsync(spec);
    }

    public Task<BaseQuestion?> GetFirstAsync(int cutNumber, CancellationToken cancellationToken)
    {
        return DbContext.Set<BaseQuestion>()
            .Where(q => !q.IsDeleted && q.CutNumber == cutNumber)
            .OrderBy(q => q.Order)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<BaseQuestion?> GetNextUnansweredAsync(List<BaseQuestionId> answeredIds, int cutNumber, CancellationToken cancellationToken)
    {
        return DbContext.Set<BaseQuestion>()
            .Where(q => !q.IsDeleted && !answeredIds.Contains(q.Id) && q.CutNumber == cutNumber)
            .OrderBy(q => q.Order)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<int> GetTotalCountByCutNumberAsync(int cutNumber, CancellationToken cancellationToken)
    {
        return DbContext.Set<BaseQuestion>()
            .Where(q => !q.IsDeleted && q.CutNumber == cutNumber)
            .CountAsync(cancellationToken);
    }
}
