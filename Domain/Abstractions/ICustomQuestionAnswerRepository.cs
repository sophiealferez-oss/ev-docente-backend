using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.BaseQuestionAnswers;

namespace Domain.Abstractions;

public interface ICustomQuestionAnswerRepository : IRepository<CustomQuestionAnswer, CustomQuestionAnswerId>
{
    Task<CustomQuestionAnswer?> GetById(CustomQuestionAnswerId id);
    Task<bool> AlreadyExists(EvaluationSessionId evaluationSessionId, CustomQuestionId customQuestionId);
    Task<CustomQuestionAnswer?> GetLatestForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken);
    Task<List<CustomQuestionAnswer>> GetAllForSessionAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken);
    Task<List<CustomQuestionAnswer>> GetByBaseAnswerIdAsync(BaseQuestionAnswerId baseAnswerId, CancellationToken cancellationToken);
}
