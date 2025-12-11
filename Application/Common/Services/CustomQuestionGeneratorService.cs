using Domain.Abstractions;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.DomainErrors;
using Microsoft.Extensions.Logging;

namespace Application.Common.Services;

/// <summary>
/// Servicio para generar preguntas personalizadas usando IA.
/// Se encarga de la generación y gestión de custom questions basadas en respuestas con scores bajos.
/// </summary>
public class CustomQuestionGeneratorService : ICustomQuestionGeneratorService
{
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly IOpenAIService _openAIService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CustomQuestionGeneratorService> _logger;

    private const int MaxCustomQuestions = 1;
    private const int ScoreThreshold = 2;

    public CustomQuestionGeneratorService(
        IBaseQuestionRepository baseQuestionRepository,
        ICustomQuestionRepository customQuestionRepository,
        IOpenAIService openAIService,
        IUnitOfWork unitOfWork,
        ILogger<CustomQuestionGeneratorService> logger)
    {
        _baseQuestionRepository = baseQuestionRepository;
        _customQuestionRepository = customQuestionRepository;
        _openAIService = openAIService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<CustomQuestion?>> GenerateCustomQuestionAsync(
        BaseQuestionAnswer baseAnswer,
        EvaluationSession session,
        CancellationToken cancellationToken)
    {
        // Si no tiene score o es mayor al umbral, no generar custom question
        if (baseAnswer.Score == null || baseAnswer.Score.Value > ScoreThreshold)
        {
            return (CustomQuestion?)null;
        }

        // Verificar si ya se alcanzó el máximo de custom questions
        var existingCount = await _customQuestionRepository.GetCountForBaseAnswerAsync(baseAnswer.Id, cancellationToken);
        if (existingCount >= MaxCustomQuestions)
        {
            return (CustomQuestion?)null;
        }

        // Obtener la pregunta base original
        var baseQuestion = await _baseQuestionRepository.GetById(baseAnswer.BaseQuestionId);
        if (baseQuestion is null)
        {
            return Errors.BaseQuestion.NotFound;
        }

        // Obtener preguntas custom anteriores para evitar redundancias
        var allCustomQuestions = await _customQuestionRepository.GetAllForSessionAsync(session.Id, cancellationToken);
        var previousCustomQuestions = allCustomQuestions
            .Select(cq => cq.StatementCustom.Value)
            .ToList();

        // Generar la pregunta usando IA
        var customQuestionStatementResult = await _openAIService.AnalyzeScoreAndGenerateQuestion(
            baseAnswer.Score.Value,
            baseQuestion.Statement.Value,
            session.Id,
            null,
            baseAnswer.StudentAnswer?.Value,
            previousCustomQuestions.Count > 0 ? previousCustomQuestions : null);

        // Guardar los logs de uso de IA
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (customQuestionStatementResult.IsError)
        {
            _logger.LogError("Error calling OpenAI service: {Errors}", 
                string.Join(", ", customQuestionStatementResult.Errors.Select(e => e.Description)));
            return (CustomQuestion?)null;
        }

        var customQuestionStatement = customQuestionStatementResult.Value;

        // Si la IA determina que no se necesita profundizar
        if (customQuestionStatement == "OK")
        {
            return (CustomQuestion?)null;
        }

        // Crear la nueva custom question
        var newCustomQuestionResult = CustomQuestion.Create(
            new CustomQuestionId(Guid.NewGuid()),
            baseAnswer.Id,
            session.Id,
            session.ProfessorId,
            customQuestionStatement);

        if (newCustomQuestionResult.IsError)
        {
            return newCustomQuestionResult.Errors;
        }

        var newCustomQuestion = newCustomQuestionResult.Value;
        _customQuestionRepository.Add(newCustomQuestion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return newCustomQuestion;
    }

    public async Task<ErrorOr<CustomQuestion?>> GenerateFollowUpQuestionAsync(
        BaseQuestionAnswer baseAnswer,
        EvaluationSession session,
        CustomQuestionId previousCustomQuestionId,
        CancellationToken cancellationToken)
    {
        // Si no tiene score, no generar follow-up
        if (baseAnswer.Score == null)
        {
            return (CustomQuestion?)null;
        }

        // Verificar si ya se alcanzó el máximo
        var existingCount = await _customQuestionRepository.GetCountForBaseAnswerAsync(baseAnswer.Id, cancellationToken);
        if (existingCount >= MaxCustomQuestions)
        {
            return (CustomQuestion?)null;
        }

        // Obtener la pregunta base original
        var baseQuestion = await _baseQuestionRepository.GetById(baseAnswer.BaseQuestionId);
        if (baseQuestion is null)
        {
            return Errors.BaseQuestion.NotFound;
        }

        // Obtener preguntas custom anteriores
        var previousCustomQuestions = await _customQuestionRepository.GetByBaseAnswerIdAsync(baseAnswer.Id, cancellationToken);
        var previousStatements = previousCustomQuestions.Select(cq => cq.StatementCustom.Value).ToList();

        // Generar pregunta de seguimiento
        var newQuestionStatementResult = await _openAIService.GenerateFollowUpQuestion(
            baseAnswer.Score.Value,
            baseQuestion.Statement.Value,
            previousStatements,
            session.Id,
            previousCustomQuestionId,
            baseAnswer.StudentAnswer?.Value);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (newQuestionStatementResult.IsError)
        {
            _logger.LogError("Error calling OpenAI service for follow-up question: {Errors}", 
                string.Join(", ", newQuestionStatementResult.Errors.Select(e => e.Description)));
            return (CustomQuestion?)null;
        }

        var newQuestionStatement = newQuestionStatementResult.Value;

        // Crear la nueva custom question
        var newCustomQuestionResult = CustomQuestion.Create(
            new CustomQuestionId(Guid.NewGuid()),
            baseAnswer.Id,
            session.Id,
            session.ProfessorId,
            newQuestionStatement);

        if (newCustomQuestionResult.IsError)
        {
            return newCustomQuestionResult.Errors;
        }

        var newCustomQuestion = newCustomQuestionResult.Value;
        _customQuestionRepository.Add(newCustomQuestion);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return newCustomQuestion;
    }

    public async Task<ErrorOr<string>> AnalyzeJustificationAsync(
        string studentAnswer,
        EvaluationSessionId sessionId,
        CustomQuestionId customQuestionId)
    {
        var result = await _openAIService.AnalyzeJustification(studentAnswer, sessionId, customQuestionId);

        if (result.IsError)
        {
            _logger.LogError("Error calling OpenAI service for justification analysis: {Errors}", 
                string.Join(", ", result.Errors.Select(e => e.Description)));
            // Si hay error, asumir justificación válida para no interrumpir el flujo
            return "OK";
        }

        return result.Value;
    }
}
