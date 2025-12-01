using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;

namespace Domain.Abstractions;

public interface ICustomQuestionRepository : IRepository<CustomQuestion, CustomQuestionId>
{
    Task<CustomQuestion?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> AlreadyExists(BaseQuestionAnswerId baseQuestionAnswerId, string statement);
    Task<int> GetCountForBaseAnswerAsync(BaseQuestionAnswerId baseAnswerId, CancellationToken cancellationToken);
    Task<List<CustomQuestion>> GetByBaseAnswerIdAsync(BaseQuestionAnswerId baseAnswerId, CancellationToken cancellationToken);
    Task<CustomQuestion?> GetNextUnansweredForBaseAnswerAsync(BaseQuestionAnswerId baseAnswerId, EvaluationSessionId evaluationSessionId, CancellationToken cancellationToken);
    Task<List<CustomQuestion>> GetAllForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken);
}
