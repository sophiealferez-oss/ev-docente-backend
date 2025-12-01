using Domain.Abstractions;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.BaseQuestions;
using Domain.Entities.Students;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Domain.ValueObjects.Texts;

namespace Infrastructure.Persistence.Repositories;

public class CustomQuestionRepository : Repository<CustomQuestion, CustomQuestionId>, ICustomQuestionRepository
{
    public CustomQuestionRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<CustomQuestion?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customQuestionId = new CustomQuestionId(id);
        var spec = new BaseSpecification<CustomQuestion>(cq => cq.Id == customQuestionId);
        return await FirstOrDefaultAsync(spec, cancellationToken);
    }

    public async Task<CustomQuestion?> GetByIdWithBaseQuestionAnswerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customQuestionId = new CustomQuestionId(id);
        return await DbContext.Set<CustomQuestion>()
            .Include(cq => cq.BaseQuestionAnswer)
            .Where(cq => cq.Id == customQuestionId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> AlreadyExists(BaseQuestionAnswerId baseQuestionAnswerId, string statement)
    {
        var statementText = CustomQuestionText.Create(statement).Value;
        return await DbContext.Set<CustomQuestion>()
            .AnyAsync(cq => cq.BaseQuestionAnswerId == baseQuestionAnswerId &&
                cq.StatementCustom == statementText);
    }

    public async Task<int> CountCustomQuestionsForBaseQuestionAsync(BaseQuestionId baseQuestionId, EvaluationSessionId evaluationSessionId, StudentId studentId, CancellationToken cancellationToken)
    {
        return await DbContext.Set<CustomQuestion>()
            .Include(cq => cq.BaseQuestionAnswer)
            .Where(cq => cq.BaseQuestionAnswer.BaseQuestionId == baseQuestionId && cq.EvaluationSessionId == evaluationSessionId && cq.EvaluationSession.StudentId == studentId)
            .CountAsync(cancellationToken);
    }

    public Task<int> GetCountForBaseAnswerAsync(BaseQuestionAnswerId baseAnswerId, CancellationToken cancellationToken)
    {
        return DbContext.Set<CustomQuestion>()
            .CountAsync(cq => cq.BaseQuestionAnswerId == baseAnswerId, cancellationToken);
    }

    public async Task<List<CustomQuestion>> GetByBaseAnswerIdAsync(BaseQuestionAnswerId baseAnswerId, CancellationToken cancellationToken)
    {
        return await DbContext.Set<CustomQuestion>()
            .Where(cq => cq.BaseQuestionAnswerId == baseAnswerId && !cq.IsDeleted)
            .OrderBy(cq => cq.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomQuestion?> GetNextUnansweredForBaseAnswerAsync(BaseQuestionAnswerId baseAnswerId, EvaluationSessionId evaluationSessionId, CancellationToken cancellationToken)
    {
        // Obtener todas las custom questions para esta base answer
        var allCustomQuestions = await DbContext.Set<CustomQuestion>()
            .Where(cq => cq.BaseQuestionAnswerId == baseAnswerId &&
                        cq.EvaluationSessionId == evaluationSessionId &&
                        !cq.IsDeleted)
            .OrderBy(cq => cq.CreatedAt)
            .ToListAsync(cancellationToken);

        if (allCustomQuestions.Count == 0)
        {
            return null;
        }

        // Obtener las custom question IDs que ya fueron respondidas en esta sesión
        var answeredCustomQuestionIds = await DbContext.Set<CustomQuestionAnswer>()
            .Where(cqa => cqa.EvaluationSessionId == evaluationSessionId)
            .Select(cqa => cqa.CustomQuestionId.Value)
            .ToListAsync(cancellationToken);

        // Buscar la primera custom question que no ha sido respondida
        return allCustomQuestions
            .FirstOrDefault(cq => !answeredCustomQuestionIds.Contains(cq.Id.Value));
    }

    public Task<List<CustomQuestion>> GetAllForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        return DbContext.Set<CustomQuestion>()
            .Where(cq => cq.EvaluationSessionId == sessionId && !cq.IsDeleted)
            .OrderBy(cq => cq.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
