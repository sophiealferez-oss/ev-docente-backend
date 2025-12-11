using Domain.Abstractions;
using Domain.Entities.EvaluationSessions;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace Application.Common.Services;

/// <summary>
/// Servicio para generar y gestionar resúmenes de evaluación
/// </summary>
public class EvaluationSummaryService : IEvaluationSummaryService
{
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly IOpenAIService _openAIService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAcademicProgressionService _academicProgressionService;
    private readonly ILogger<EvaluationSummaryService> _logger;

    private const int MaxSummaryLength = 450;
    private const int MaxContentLength = 350;

    public EvaluationSummaryService(
        IBaseQuestionAnswerRepository baseQuestionAnswerRepository,
        ICustomQuestionAnswerRepository customQuestionAnswerRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IStudentRepository studentRepository,
        IProfessorRepository professorRepository,
        IOpenAIService openAIService,
        IUnitOfWork unitOfWork,
        IAcademicProgressionService academicProgressionService,
        ILogger<EvaluationSummaryService> logger)
    {
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _studentRepository = studentRepository;
        _professorRepository = professorRepository;
        _openAIService = openAIService;
        _unitOfWork = unitOfWork;
        _academicProgressionService = academicProgressionService;
        _logger = logger;
    }

    public async Task GenerateAndSaveSummaryAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        var session = await _evaluationSessionRepository.GetByIdAsync(sessionId, cancellationToken);
        if (session is null) return;

        // Si ya tiene un resumen, asegurar que el estado esté en COMPLETED y retornar
        if (!string.IsNullOrWhiteSpace(session.Summary?.Value))
        {
            if (session.Status != EvaluationSessionStatus.Completed)
            {
                session.UpdateStatus(EvaluationSessionStatus.Completed);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            return;
        }

        // Formatear respuestas
        var (baseAnswersFormatted, customAnswersFormatted) = await FormatAnswersForSummaryAsync(sessionId, cancellationToken);

        // Obtener datos del estudiante y profesor
        var student = await _studentRepository.GetById(session.StudentId);
        var professor = await _professorRepository.GetById(session.ProfessorId);
        var studentDocument = student?.Document ?? "";
        var professorName = professor?.FullName ?? "";

        // Generar el resumen usando IA
        var summaryResult = await _openAIService.GenerateEvaluationSummary(
            baseAnswersFormatted,
            customAnswersFormatted,
            sessionId,
            studentDocument,
            professorName);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        string summary;
        if (summaryResult.IsError)
        {
            _logger.LogError("Error calling OpenAI service for evaluation summary: {Errors}", 
                string.Join(", ", summaryResult.Errors.Select(e => e.Description)));
            summary = "";
        }
        else
        {
            summary = summaryResult.Value;
        }

        // Verificar que el resumen no esté vacío
        if (string.IsNullOrWhiteSpace(summary))
        {
            _logger.LogWarning("El resumen generado por IA está vacío para la sesión {SessionId}", sessionId.Value);
            session.UpdateStatus(EvaluationSessionStatus.Completed);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        // Truncar el resumen según las reglas de negocio
        var truncatedSummary = TruncateSummary(summary, studentDocument, professorName);

        // Actualizar la sesión con el resumen
        var updateSummaryResult = session.UpdateSummary(truncatedSummary);
        if (updateSummaryResult.IsError)
        {
            _logger.LogError(
                "Error al actualizar el resumen de la sesión {SessionId}: {Errors}. Resumen: {Summary}",
                sessionId.Value,
                string.Join(", ", updateSummaryResult.Errors.Select(e => e.Description)),
                truncatedSummary);
        }

        // Actualizar el estado a COMPLETED
        if (session.Status != EvaluationSessionStatus.Completed)
        {
            session.UpdateStatus(EvaluationSessionStatus.Completed);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (!updateSummaryResult.IsError)
        {
            _logger.LogInformation(
                "Resumen guardado exitosamente para la sesión {SessionId}. Longitud: {Length} caracteres",
                sessionId.Value,
                truncatedSummary.Length);
        }

        // Crear automáticamente la siguiente sesión de evaluación
        await CreateNextSessionAsync(session, cancellationToken);
    }

    public async Task<(List<string> BaseAnswers, List<string> CustomAnswers)> FormatAnswersForSummaryAsync(
        EvaluationSessionId sessionId, 
        CancellationToken cancellationToken)
    {
        var baseAnswers = await _baseQuestionAnswerRepository.GetAllForSessionAsync(sessionId, cancellationToken);
        var customAnswers = await _customQuestionAnswerRepository.GetAllForSessionAsync(sessionId, cancellationToken);

        var baseAnswersFormatted = new List<string>();
        foreach (var answer in baseAnswers)
        {
            var questionText = answer.BaseQuestion?.Statement.Value ?? "Pregunta base";
            var formattedAnswer = questionText + ": ";

            if (answer.Score != null)
            {
                formattedAnswer += $"Calificación {answer.Score.Value}/5";
                if (!string.IsNullOrWhiteSpace(answer.StudentAnswer?.Value))
                {
                    formattedAnswer += $". Respuesta: {answer.StudentAnswer.Value}";
                }
            }
            else if (!string.IsNullOrWhiteSpace(answer.StudentAnswer?.Value))
            {
                formattedAnswer += answer.StudentAnswer.Value;
            }

            baseAnswersFormatted.Add(formattedAnswer);
        }

        var customAnswersFormatted = new List<string>();
        foreach (var answer in customAnswers)
        {
            var questionText = answer.CustomQuestion?.StatementCustom.Value ?? "Pregunta custom";
            if (!string.IsNullOrWhiteSpace(answer.StudentAnswer?.Value))
            {
                customAnswersFormatted.Add($"{questionText}: {answer.StudentAnswer.Value}");
            }
        }

        return (baseAnswersFormatted, customAnswersFormatted);
    }

    public string TruncateSummary(string summary, string studentDocument, string professorName)
    {
        var prefixPattern = @"^El estudiante con el número de documento \d+ evaluó a .+? y opina que\s*";
        var regex = new Regex(prefixPattern);
        var match = regex.Match(summary);

        if (match.Success)
        {
            return TruncateWithPrefix(summary, match.Length);
        }

        var exactPrefix = $"El estudiante con el número de documento {studentDocument} evaluó a {professorName} y opina que";
        if (summary.StartsWith(exactPrefix))
        {
            return TruncateWithPrefix(summary, exactPrefix.Length);
        }

        return summary.Length > MaxSummaryLength
            ? summary.Substring(0, MaxSummaryLength - 3) + "..."
            : summary;
    }

    private string TruncateWithPrefix(string summary, int prefixLength)
    {
        var prefix = summary.Substring(0, prefixLength);
        var contentAfterPrefix = summary.Substring(prefixLength);

        if (contentAfterPrefix.Length > MaxContentLength)
        {
            contentAfterPrefix = contentAfterPrefix.Substring(0, MaxContentLength - 3) + "...";
        }

        var truncatedSummary = prefix + contentAfterPrefix;

        if (truncatedSummary.Length > MaxSummaryLength)
        {
            var maxContentLength = Math.Max(0, MaxSummaryLength - prefixLength);
            if (maxContentLength > 0)
            {
                contentAfterPrefix = contentAfterPrefix.Substring(0, Math.Min(maxContentLength - 3, contentAfterPrefix.Length - 3)) + "...";
                truncatedSummary = prefix + contentAfterPrefix;
            }
            else
            {
                truncatedSummary = summary.Substring(0, MaxSummaryLength - 3) + "...";
            }
        }

        return truncatedSummary;
    }

    private async Task CreateNextSessionAsync(EvaluationSession session, CancellationToken cancellationToken)
    {
        try
        {
            var nextSessionResult = await _academicProgressionService.GetOrCreateNextEvaluationSession(
                session.StudentId,
                session);

            if (nextSessionResult.IsError)
            {
                _logger.LogWarning(
                    "No se pudo crear la siguiente sesión para el estudiante {StudentId}. Error: {Error}",
                    session.StudentId.Value,
                    string.Join(", ", nextSessionResult.Errors.Select(e => e.Description)));
            }
            else
            {
                _logger.LogInformation(
                    "Siguiente sesión creada: {SessionId} para el estudiante {StudentId}",
                    nextSessionResult.Value.Id.Value,
                    session.StudentId.Value);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error al crear automáticamente la siguiente sesión para el estudiante {StudentId}",
                session.StudentId.Value);
        }
    }
}
