using System.Text;
using System.Text.Json;
using Domain.Abstractions;
using Domain.Entities.OpenAI;
using Domain.Common.Results;
using Microsoft.Extensions.Configuration;
using ErrorOr;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.CustomQuestions;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Infrastructure.Services;

public class OpenAIService : IOpenAIService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly IAiUsageLogRepository _aiUsageLogRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<OpenAIService> _logger;
    private readonly ConcurrentDictionary<string, CachedResponse> _responseCache = new();

    public OpenAIService(
        HttpClient httpClient,
        IConfiguration configuration,
        IAiUsageLogRepository aiUsageLogRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IUnitOfWork unitOfWork,
        ILogger<OpenAIService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _aiUsageLogRepository = aiUsageLogRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    private async Task<string> GetChatGptResponse(string taskDescription, string userPrompt, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId, string taskType)
    {
        // Crear una clave para la cache basada en el contenido
        var cacheKey = $"{taskType}_{taskDescription}_{userPrompt}".GetHashCode().ToString();

        // Intentar obtener de la cache primero
        if (_responseCache.TryGetValue(cacheKey, out var cached))
        {
            if (DateTime.UtcNow.Subtract(cached.Timestamp).TotalMinutes < 30) // Cache válida por 30 minutos
            {
                _logger.LogDebug("Using cached response for key {CacheKey}", cacheKey);
                return cached.Response;
            }
        }

        var apiKey = _configuration["OpenAISettings:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogError("OpenAI API Key not configured");
            return "Error: API Key not configured.";
        }

        var model = _configuration["OpenAISettings:Model"];
        if (string.IsNullOrEmpty(model))
        {
            _logger.LogError("OpenAI Model not configured");
            return "Error: Model not configured.";
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        var requestBody = new CustomOpenAIRequest
        {
            Model = model,
            Messages = new List<CustomMessage>
            {
                new() { Role = "system", Content = "Actúa como un Asistente de IA experto en pedagogía y análisis de datos para una evaluación docente universitaria. Tu comportamiento es el de un servicio automatizado: preciso, consistente y sin adornos. No conversas. Tu respuesta debe ser siempre procesable por una máquina." },
                new() { Role = "system", Content = taskDescription },
                new() { Role = "user", Content = userPrompt }
            }
        };

        try
        {
            var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions());
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API error: {StatusCode} - {ErrorMessage}", response.StatusCode, errorContent);

                // En caso de error, devolver un mensaje genérico para preguntas de seguimiento
                if (taskType == "ScoreAnalysis" || taskType == "QuestionGeneration")
                {
                    return "OK"; // Indicar que no se debe generar pregunta adicional
                }

                return $"Error: {errorContent}";
            }

            var result = await response.Content.ReadFromJsonAsync<CustomOpenAIResponse>();

            if (result?.Usage != null)
            {
                // Validate that evaluationSessionId exists in database before creating AiUsageLog
                bool sessionExists = evaluationSessionId != null;
                EvaluationSession? session = null;
                
                if (sessionExists)
                {
                    session = await _evaluationSessionRepository.GetByIdAsync(evaluationSessionId!, default);
                    sessionExists = session != null;
                }

                if (sessionExists && session != null)
                {
                    var log = new AiUsageLog(
                        AiUsageLogId.CreateUnique(),
                        evaluationSessionId!,
                        customQuestionId,
                        taskType,
                        requestBody.Model,
                        result.Usage.PromptTokens,
                        result.Usage.CompletionTokens,
                        result.Usage.PromptTokenDetails?.CachedTokens ?? 0,
                        0 // CacheWriteTokens is not available in the new response format
                    );
                    _aiUsageLogRepository.Add(log);

                    // Update total tokens for the evaluation session
                    session.AddTokens(log.TotalTokens);
                }
                else
                {
                    // Log a warning but continue processing - the service should work even if the session doesn't exist
                    _logger.LogWarning("EvaluationSessionId {EvaluationSessionId} does not exist in database, skipping AI usage log creation",
                        evaluationSessionId?.Value);
                }

                await _unitOfWork.SaveChangesAsync();
            }

            var responseContent = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "No response.";

            // Almacenar en cache para respuestas frecuentes
            if (!string.IsNullOrWhiteSpace(responseContent))
            {
                _responseCache[cacheKey] = new CachedResponse(responseContent, DateTime.UtcNow);
            }

            return responseContent;
        }
        catch (OperationCanceledException ex)
        {
            // Capturar OperationCanceledException y TaskCanceledException (que es una subclase)
            _logger.LogError(ex, "Timeout or cancellation calling OpenAI API for task type {TaskType}", taskType);

            // En caso de timeout, devolver un mensaje genérico para preguntas de seguimiento
            if (taskType == "ScoreAnalysis" || taskType == "QuestionGeneration")
            {
                return "OK"; // Indicar que no se debe generar pregunta adicional
            }

            return "Error: Request timeout or cancellation.";
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error calling OpenAI API for task type {TaskType}", taskType);
            return "Error: Network issue connecting to AI service.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling OpenAI API for task type {TaskType}", taskType);
            return "Error: Unexpected issue with AI service.";
        }
    }

    private async Task<(string response, int totalTokensUsed)> GetChatGptResponseWithTokens(string taskDescription, string userPrompt, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId, string taskType)
    {
        // Crear una clave para la cache basada en el contenido
        var cacheKey = $"{taskType}_{taskDescription}_{userPrompt}".GetHashCode().ToString();

        // Intentar obtener de la cache primero
        if (_responseCache.TryGetValue(cacheKey, out var cached))
        {
            if (DateTime.UtcNow.Subtract(cached.Timestamp).TotalMinutes < 30) // Cache válida por 30 minutos
            {
                _logger.LogDebug("Using cached response for key {CacheKey}", cacheKey);
                return (cached.Response, 0); // No hay tokens en cache
            }
        }

        var apiKey = _configuration["OpenAISettings:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogError("OpenAI API Key not configured");
            return ("Error: API Key not configured.", 0);
        }

        var model = _configuration["OpenAISettings:Model"];
        if (string.IsNullOrEmpty(model))
        {
            _logger.LogError("OpenAI Model not configured");
            return ("Error: Model not configured.", 0);
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        var requestBody = new CustomOpenAIRequest
        {
            Model = model,
            Messages = new List<CustomMessage>
            {
                new() { Role = "system", Content = "Actúa como un Asistente de IA experto en pedagogía y análisis de datos para una evaluación docente universitaria. Tu comportamiento es el de un servicio automatizado: preciso, consistente y sin adornos. No conversas. Tu respuesta debe ser siempre procesable por una máquina." },
                new() { Role = "system", Content = taskDescription },
                new() { Role = "user", Content = userPrompt }
            }
        };

        try
        {
            var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions());
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API error: {StatusCode} - {ErrorMessage}", response.StatusCode, errorContent);

                // En caso de error, devolver un mensaje genérico para preguntas de seguimiento
                if (taskType == "ScoreAnalysis" || taskType == "QuestionGeneration")
                {
                    return ("OK", 0); // Indicar que no se debe generar pregunta adicional
                }

                return ($"Error: {errorContent}", 0);
            }

            var result = await response.Content.ReadFromJsonAsync<CustomOpenAIResponse>();

            if (result?.Usage != null)
            {
                // Validate that evaluationSessionId exists in database before creating AiUsageLog
                bool sessionExists = evaluationSessionId != null;
                EvaluationSession? session = null;
                
                if (sessionExists)
                {
                    session = await _evaluationSessionRepository.GetByIdAsync(evaluationSessionId!, default);
                    sessionExists = session != null;
                }

                if (sessionExists && session != null)
                {
                    var log = new AiUsageLog(
                        AiUsageLogId.CreateUnique(),
                        evaluationSessionId!,
                        customQuestionId,
                        taskType,
                        requestBody.Model,
                        result.Usage.PromptTokens,
                        result.Usage.CompletionTokens,
                        result.Usage.PromptTokenDetails?.CachedTokens ?? 0,
                        0 // CacheWriteTokens is not available in the new response format
                    );
                    _aiUsageLogRepository.Add(log);

                    // Update total tokens for the evaluation session
                    session.AddTokens(log.TotalTokens);
                }
                else
                {
                    // Log a warning but continue processing - the service should work even if the session doesn't exist
                    _logger.LogWarning("EvaluationSessionId {EvaluationSessionId} does not exist in database, skipping AI usage log creation",
                        evaluationSessionId?.Value);
                }

                await _unitOfWork.SaveChangesAsync();

                var responseContent = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "No response.";

                // Almacenar en cache para respuestas frecuentes
                if (!string.IsNullOrWhiteSpace(responseContent))
                {
                    _responseCache[cacheKey] = new CachedResponse(responseContent, DateTime.UtcNow);
                }

                var totalTokens = result?.Usage?.TotalTokens ?? 0;
                return (responseContent, totalTokens);
            }

            var responseContent2 = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "No response.";

            // Almacenar en cache para respuestas frecuentes
            if (!string.IsNullOrWhiteSpace(responseContent2))
            {
                _responseCache[cacheKey] = new CachedResponse(responseContent2, DateTime.UtcNow);
            }

            return (responseContent2, 0); // No se encontraron datos de uso
        }
        catch (OperationCanceledException ex)
        {
            // Capturar OperationCanceledException y TaskCanceledException (que es una subclase)
            _logger.LogError(ex, "Timeout or cancellation calling OpenAI API for task type {TaskType}", taskType);

            // En caso de timeout, devolver un mensaje genérico para preguntas de seguimiento
            if (taskType == "ScoreAnalysis" || taskType == "QuestionGeneration")
            {
                return ("OK", 0); // Indicar que no se debe generar pregunta adicional
            }

            return ("Error: Request timeout or cancellation.", 0);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error calling OpenAI API for task type {TaskType}", taskType);
            return ("Error: Network issue connecting to AI service.", 0);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling OpenAI API for task type {TaskType}", taskType);
            return ("Error: Unexpected issue with AI service.", 0);
        }
    }

    private static string RemoveQuotes(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        text = text.Trim();

        // Remover comillas dobles al inicio y al final si existen
        while (text.Length >= 2 && text.StartsWith("\"") && text.EndsWith("\""))
        {
            text = text.Substring(1, text.Length - 2).Trim();
        }

        // Remover comillas simples al inicio y al final si existen
        while (text.Length >= 2 && text.StartsWith("'") && text.EndsWith("'"))
        {
            text = text.Substring(1, text.Length - 2).Trim();
        }

        return text;
    }

    public async Task<ErrorOr<string>> AnalyzeScoreAndGenerateQuestion(decimal score, string baseQuestionStatement, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId = null, string? baseAnswerText = null, List<string>? previousCustomQuestions = null)
    {
        var response = await GetChatGptResponse(
            Infrastructure.Services.AIPrompts.ScoreAnalysis.ScoreAnalysisPrompts.TaskDescription,
            Infrastructure.Services.AIPrompts.ScoreAnalysis.ScoreAnalysisPrompts.GetUserPrompt(score, baseQuestionStatement, baseAnswerText, previousCustomQuestions),
            evaluationSessionId,
            customQuestionId,
            "ScoreAnalysis");

        if (response.StartsWith("Error:"))
        {
            return Error.Failure("OpenAI.Failure", response);
        }

        return RemoveQuotes(response);
    }

    public async Task<ErrorOr<string>> AnalyzeJustification(string justification, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId = null)
    {
        var response = await GetChatGptResponse(
            Infrastructure.Services.AIPrompts.JustificationAnalysis.JustificationAnalysisPrompts.TaskDescription,
            Infrastructure.Services.AIPrompts.JustificationAnalysis.JustificationAnalysisPrompts.GetUserPrompt(justification),
            evaluationSessionId,
            customQuestionId,
            "JustificationAnalysis");

        if (response.StartsWith("Error:"))
        {
            return Error.Failure("OpenAI.Failure", response);
        }

        return response;
    }

    public async Task<ErrorOr<string>> GenerateFollowUpQuestion(decimal originalScore, string baseQuestionStatement, List<string> previousCustomQuestions, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId = null, string? baseAnswerText = null)
    {
        var response = await GetChatGptResponse(
            Infrastructure.Services.AIPrompts.QuestionGeneration.QuestionGenerationPrompts.TaskDescription,
            Infrastructure.Services.AIPrompts.QuestionGeneration.QuestionGenerationPrompts.GetUserPrompt(originalScore, baseQuestionStatement, previousCustomQuestions, baseAnswerText),
            evaluationSessionId,
            customQuestionId,
            "QuestionGeneration");

        if (response.StartsWith("Error:"))
        {
            return Error.Failure("OpenAI.Failure", response);
        }

        return RemoveQuotes(response);
    }

    public async Task<ErrorOr<string>> GenerateEvaluationSummary(List<string> baseQuestionAnswers, List<string> customQuestionAnswers, EvaluationSessionId evaluationSessionId, string studentDocument, string professorName)
    {
        // Implementar lógica de reintento específica para generación de resumen
        int maxRetries = 3;
        int currentAttempt = 0;

        while (currentAttempt < maxRetries)
        {
            try
            {
                var response = await GetChatGptResponse(
                    Infrastructure.Services.AIPrompts.EvaluationSummary.EvaluationSummaryPrompts.TaskDescription,
                    Infrastructure.Services.AIPrompts.EvaluationSummary.EvaluationSummaryPrompts.GetUserPrompt(baseQuestionAnswers, customQuestionAnswers, studentDocument, professorName),
                    evaluationSessionId,
                    null,
                    "EvaluationSummary");

                // El límite de 350 caracteres se maneja en el handler que llama a este método
                // ya que necesita excluir el prefijo de identificación del conteo

                if (response.StartsWith("Error:"))
                {
                    _logger.LogError("Error from OpenAI API during evaluation summary generation: {Response}", response);
                    throw new Exception(response);
                }

                return response;
            }
            catch (Exception ex) when (currentAttempt < maxRetries - 1) // No capturar en el último intento
            {
                _logger.LogWarning(ex, "Error generating evaluation summary (attempt {Attempt}/{MaxRetries}), retrying...", currentAttempt + 1, maxRetries);

                // Esperar antes de reintentar (exponential backoff)
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, currentAttempt + 1)), CancellationToken.None);

                currentAttempt++;
            }
        }

        // Si todos los reintentos fallan, retornar un mensaje de error descriptivo
        _logger.LogError("All retry attempts for evaluation summary generation failed after {MaxRetries} attempts", maxRetries);
        return Error.Failure("OpenAI.SummaryGenerationFailure", "No se pudo generar el resumen de la evaluación debido a un problema con el servicio de IA. La evaluación se completó exitosamente.");
    }

    // --- Old methods implementation (dummy) ---
    public Task<ErrorOr<EvaluationResult>> GetQuestionForScoreAsync(decimal score, CancellationToken cancellationToken)
    {
        return Task.FromResult<ErrorOr<EvaluationResult>>(Error.Failure("NotImplemented", "This method is obsolete."));
    }

    public Task<ErrorOr<EvaluationResult>> EvaluateAnswerAsync(decimal answer, CancellationToken cancellationToken)
    {
        return Task.FromResult<ErrorOr<EvaluationResult>>(Error.Failure("NotImplemented", "This method is obsolete."));
    }

    public async Task<ErrorOr<SummaryGenerationResult>> GenerateCutSummary(int cutNumber, string period, string subject, string program, string professor, decimal averageScore, int totalEvaluations, Dictionary<string, decimal> averageScoresByCategory, List<string> commonFeedback, EvaluationSessionId evaluationSessionId)
    {
        // Implementar lógica de reintento específica para generación de resumen de corte
        int maxRetries = 5; // Aumentamos el número de reintentos para mayor robustez
        int currentAttempt = 0;

        while (currentAttempt < maxRetries)
        {
            try
            {
                var (response, tokensUsed) = await GetChatGptResponseWithTokens(
                    Infrastructure.Services.AIPrompts.EvaluationSummary.CutSummaryPrompt.TaskDescription,
                    Infrastructure.Services.AIPrompts.EvaluationSummary.CutSummaryPrompt.GetUserPrompt(
                        cutNumber,
                        period,
                        subject,
                        program,
                        professor,
                        averageScore,
                        totalEvaluations,
                        averageScoresByCategory,
                        commonFeedback),
                    evaluationSessionId,
                    null,
                    "GenerateCutSummary");

                if (response.StartsWith("Error:"))
                {
                    _logger.LogError("Error from OpenAI API during cut summary generation: {Response}", response);
                    throw new Exception(response);
                }

                // Usar la respuesta tal cual sin truncar o rellenar
                var result = SummaryGenerationResult.Create(response, tokensUsed);
                if (result.IsError)
                {
                    return result.Errors;
                }

                return result.Value;
            }
            catch (TaskCanceledException tcex) when (currentAttempt < maxRetries - 1)
            {
                _logger.LogWarning(tcex, "Timeout generating cut summary (attempt {Attempt}/{MaxRetries}), retrying...", currentAttempt + 1, maxRetries);

                // Esperar antes de reintentar (exponential backoff con jitter)
                var delay = TimeSpan.FromSeconds(Math.Pow(2, currentAttempt + 1));
                var jitter = TimeSpan.FromMilliseconds(new Random().Next(0, 1000)); // Jitter para evitar picos
                await Task.Delay(delay + jitter, CancellationToken.None);

                currentAttempt++;
            }
            catch (Exception ex) when (currentAttempt < maxRetries - 1) // No capturar en el último intento
            {
                _logger.LogWarning(ex, "Error generating cut summary (attempt {Attempt}/{MaxRetries}), retrying...", currentAttempt + 1, maxRetries);

                // Esperar antes de reintentar (exponential backoff con jitter)
                var delay = TimeSpan.FromSeconds(Math.Pow(2, currentAttempt + 1));
                var jitter = TimeSpan.FromMilliseconds(new Random().Next(0, 1000)); // Jitter para evitar picos
                await Task.Delay(delay + jitter, CancellationToken.None);

                currentAttempt++;
            }
        }

        // Si todos los reintentos fallan, retornar un mensaje de error descriptivo
        _logger.LogError("All retry attempts for cut summary generation failed after {MaxRetries} attempts", maxRetries);
        return Error.Failure("OpenAI.CutSummaryGenerationFailure", "No se pudo generar el resumen del corte académico debido a un problema persistente con el servicio de IA. Intente de nuevo más tarde.");
    }

    public async Task<ErrorOr<SummaryGenerationResult>> GenerateSubjectSummary(string period, string subject, string program, string professor, decimal finalAverageScore, int totalEvaluations, Dictionary<int, decimal> cutAverageScores, Dictionary<string, Dictionary<int, decimal>> categoryScoresByCut, List<string> evolutionNotes, EvaluationSessionId evaluationSessionId)
    {
        // Implementar lógica de reintento específica para generación de resumen de asignatura
        int maxRetries = 5; // Aumentamos el número de reintentos para mayor robustez
        int currentAttempt = 0;

        while (currentAttempt < maxRetries)
        {
            try
            {
                var (response, tokensUsed) = await GetChatGptResponseWithTokens(
                    Infrastructure.Services.AIPrompts.EvaluationSummary.SubjectSummaryPrompt.TaskDescription,
                    Infrastructure.Services.AIPrompts.EvaluationSummary.SubjectSummaryPrompt.GetUserPrompt(
                        period,
                        subject,
                        program,
                        professor,
                        finalAverageScore,
                        totalEvaluations,
                        cutAverageScores,
                        categoryScoresByCut,
                        evolutionNotes),
                    evaluationSessionId,
                    null,
                    "GenerateSubjectSummary");

                if (response.StartsWith("Error:"))
                {
                    _logger.LogError("Error from OpenAI API during subject summary generation: {Response}", response);
                    throw new Exception(response);
                }

                // Usar la respuesta tal cual sin truncar o rellenar
                var result = SummaryGenerationResult.Create(response, tokensUsed);
                if (result.IsError)
                {
                    return result.Errors;
                }

                return result.Value;
            }
            catch (TaskCanceledException tcex) when (currentAttempt < maxRetries - 1)
            {
                _logger.LogWarning(tcex, "Timeout generating subject summary (attempt {Attempt}/{MaxRetries}), retrying...", currentAttempt + 1, maxRetries);

                // Esperar antes de reintentar (exponential backoff con jitter)
                var delay = TimeSpan.FromSeconds(Math.Pow(2, currentAttempt + 1));
                var jitter = TimeSpan.FromMilliseconds(new Random().Next(0, 1000)); // Jitter para evitar picos
                await Task.Delay(delay + jitter, CancellationToken.None);

                currentAttempt++;
            }
            catch (Exception ex) when (currentAttempt < maxRetries - 1) // No capturar en el último intento
            {
                _logger.LogWarning(ex, "Error generating subject summary (attempt {Attempt}/{MaxRetries}), retrying...", currentAttempt + 1, maxRetries);

                // Esperar antes de reintentar (exponential backoff con jitter)
                var delay = TimeSpan.FromSeconds(Math.Pow(2, currentAttempt + 1));
                var jitter = TimeSpan.FromMilliseconds(new Random().Next(0, 1000)); // Jitter para evitar picos
                await Task.Delay(delay + jitter, CancellationToken.None);

                currentAttempt++;
            }
        }

        // Si todos los reintentos fallan, retornar un mensaje de error descriptivo
        _logger.LogError("All retry attempts for subject summary generation failed after {MaxRetries} attempts", maxRetries);
        return Error.Failure("OpenAI.SubjectSummaryGenerationFailure", "No se pudo generar el resumen de la asignatura debido a un problema persistente con el servicio de IA. Intente de nuevo más tarde.");
    }

    public Task<ErrorOr<EvaluationResult>> AnalyzeJustificationAsync(string justification, CancellationToken cancellationToken)
    {
        return Task.FromResult<ErrorOr<EvaluationResult>>(Error.Failure("NotImplemented", "This method is obsolete."));
    }
}

/// <summary>
/// Clase auxiliar para cache de respuestas de IA
/// </summary>
public class CachedResponse
{
    public string Response { get; }
    public DateTime Timestamp { get; }

    public CachedResponse(string response, DateTime timestamp)
    {
        Response = response;
        Timestamp = timestamp;
    }
}
