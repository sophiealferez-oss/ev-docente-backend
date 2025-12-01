using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.EvaluationSessions;
using System.Linq.Expressions;
using Domain.Common.Querying;

namespace Domain.Abstractions;

public interface IBaseQuestionAnswerRepository : IRepository<BaseQuestionAnswer, BaseQuestionAnswerId>
{
    Task<BaseQuestionAnswer?> GetById(BaseQuestionAnswerId id);
    Task<bool> AlreadyExists(EvaluationSessionId evaluationSessionId, BaseQuestionId baseQuestionId);
    Task<BaseQuestionAnswer?> GetLatestForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken);
    Task<List<BaseQuestionId>> GetAnsweredIdsForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken);
    Task<List<BaseQuestionAnswer>> GetAllForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken);
    Task<PaginatedList<TDto>> GetProjectedFilteredPaginatedAsync<TDto>(
        Expression<Func<BaseQuestionAnswer, bool>> criteria,
        Expression<Func<BaseQuestionAnswer, object>>? orderBy,
        bool isAscending,
        int skip,
        int take,
        Expression<Func<BaseQuestionAnswer, TDto>> selector,
        CancellationToken cancellationToken = default);
}