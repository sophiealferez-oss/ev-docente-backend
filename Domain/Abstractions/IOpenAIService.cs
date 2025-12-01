using Domain.Entities.OpenAI;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.CustomQuestions;
using Domain.Common.Results;

namespace Domain.Abstractions;

public interface IOpenAIService
{
    // Old methods used by existing UseCases
    Task<ErrorOr<EvaluationResult>> GetQuestionForScoreAsync(decimal score, CancellationToken cancellationToken);
    Task<ErrorOr<EvaluationResult>> EvaluateAnswerAsync(decimal answer, CancellationToken cancellationToken);
    Task<ErrorOr<EvaluationResult>> AnalyzeJustificationAsync(string justification, CancellationToken cancellationToken);

    // New methods for the evaluation flow orchestrator with logging parameters
    Task<ErrorOr<string>> AnalyzeScoreAndGenerateQuestion(decimal score, string baseQuestionStatement, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId = null, string? baseAnswerText = null, List<string>? previousCustomQuestions = null);
    Task<ErrorOr<string>> AnalyzeJustification(string justification, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId = null);
    Task<ErrorOr<string>> GenerateFollowUpQuestion(decimal originalScore, string baseQuestionStatement, List<string> previousCustomQuestions, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId = null, string? baseAnswerText = null);
    Task<ErrorOr<string>> GenerateEvaluationSummary(List<string> baseQuestionAnswers, List<string> customQuestionAnswers, EvaluationSessionId evaluationSessionId, string studentDocument, string professorName);

    // Methods for generating summary reports
    Task<ErrorOr<SummaryGenerationResult>> GenerateCutSummary(int cutNumber, string period, string subject, string program, string professor, decimal averageScore, int totalEvaluations, Dictionary<string, decimal> averageScoresByCategory, List<string> commonFeedback, EvaluationSessionId evaluationSessionId);
    Task<ErrorOr<SummaryGenerationResult>> GenerateSubjectSummary(string period, string subject, string program, string professor, decimal finalAverageScore, int totalEvaluations, Dictionary<int, decimal> cutAverageScores, Dictionary<string, Dictionary<int, decimal>> categoryScoresByCut, List<string> evolutionNotes, EvaluationSessionId evaluationSessionId);
}
