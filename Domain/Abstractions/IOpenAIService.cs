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

    // Method for semantic matching of subject names (auto-registration)
    Task<ErrorOr<string?>> MatchSubjectByName(string userInput, List<string> availableSubjects);

    // Method for generating congratulation email for top professors
    Task<ErrorOr<string>> GenerateCongratulationEmail(string professorName, decimal averageScore, int totalEvaluations, string subjectNames, string programName, Dictionary<string, decimal>? categoryScores = null);

    // Method for sentiment analysis on student feedback
    Task<ErrorOr<string>> AnalyzeSentimentBatch(
        string professorName,
        string subjectName,
        List<string> studentResponses,
        decimal averageScore);

    // Method for suggesting optimal evaluation schedule dates
    Task<ErrorOr<string>> SuggestOptimalSchedule(
        string shiftName,
        string cutInfo,
        int totalStudents,
        List<string> subjectNames,
        List<string>? historicalPatterns = null);

    // Methods for generating summary reports
    Task<ErrorOr<SummaryGenerationResult>> GenerateCutSummary(int cutNumber, string period, string subject, string program, string professor, decimal averageScore, int totalEvaluations, Dictionary<string, decimal> averageScoresByCategory, List<string> commonFeedback, EvaluationSessionId evaluationSessionId);
    Task<ErrorOr<SummaryGenerationResult>> GenerateSubjectSummary(string period, string subject, string program, string professor, decimal finalAverageScore, int totalEvaluations, Dictionary<int, decimal> cutAverageScores, Dictionary<string, Dictionary<int, decimal>> categoryScoresByCut, List<string> evolutionNotes, EvaluationSessionId evaluationSessionId);
}
