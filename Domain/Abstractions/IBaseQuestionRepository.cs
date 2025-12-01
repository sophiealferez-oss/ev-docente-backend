using Domain.Entities.BaseQuestions;

namespace Domain.Abstractions;

public interface IBaseQuestionRepository : IRepository<BaseQuestion, BaseQuestionId>
{
    Task<BaseQuestion?> GetById(BaseQuestionId id);
    Task<bool> AlreadyExists(string statement);
    Task<BaseQuestion?> GetFirstAsync(int cutNumber, CancellationToken cancellationToken);
    Task<BaseQuestion?> GetNextUnansweredAsync(List<BaseQuestionId> answeredIds, int cutNumber, CancellationToken cancellationToken);
    Task<int> GetTotalCountByCutNumberAsync(int cutNumber, CancellationToken cancellationToken);
}
