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
using System.Security.Cryptography;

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
    
    // Configuraciones cacheadas para evitar lecturas repetidas
    private readonly string _apiKey;
    private readonly string _model;
    private readonly string _baseUrl;
    private readonly int _cacheMinutes;
    private const int MaxCacheSize = 1000; // Límite máximo de entradas en cache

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
        
        // Cargar configuraciones una sola vez en el constructor
        _apiKey = configuration["OpenAISettings:ApiKey"] ?? string.Empty;
        _model = configuration["OpenAISettings:Model"] ?? "gpt-4o-mini";
        _baseUrl = configuration["OpenAISettings:BaseUrl"] ?? "https://api.openai.com/v1/chat/completions";
        _cacheMinutes = configuration.GetValue<int>("OpenAISettings:CacheMinutes", 30);
        
        // Configurar el Authorization header una sola vez (thread-safe en el constructor)
        if (!string.IsNullOrEmpty(_apiKey))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }
    }
    
    /// <summary>
    /// Genera una clave de cache determinista usando SHA256 en lugar de GetHashCode
    /// para evitar colisiones y garantizar consistencia entre ejecuciones.
    /// </summary>
    private static string GenerateCacheKey(string taskType, string taskDescription, string userPrompt)
    {
        var input = $"{taskType}_{taskDescription}_{userPrompt}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes)[..32]; // Primeros 32 caracteres del hash
    }
    
    /// <summary>
    /// Limpia entradas de cache expiradas o excedentes para prevenir memory leaks.
    /// </summary>
    private void CleanupCacheIfNeeded()
    {
        // Si el cache excede el límite, eliminar las entradas más antiguas
        if (_responseCache.Count > MaxCacheSize)
        {
            var expiredKeys = _responseCache
                .Where(kvp => DateTime.UtcNow.Subtract(kvp.Value.Timestamp).TotalMinutes > _cacheMinutes)
                .Select(kvp => kvp.Key)
                .ToList();
            
            foreach (var key in expiredKeys)
            {
                _responseCache.TryRemove(key, out _);
            }
            
            // Si aún excede el límite, eliminar las más antiguas hasta cumplir
            if (_responseCache.Count > MaxCacheSize)
            {
                var oldestKeys = _responseCache
                    .OrderBy(kvp => kvp.Value.Timestamp)
                    .Take(_responseCache.Count - MaxCacheSize + 100) // Eliminar 100 extra para no limpiar constantemente
                    .Select(kvp => kvp.Key)
                    .ToList();
                
                foreach (var key in oldestKeys)
                {
                    _responseCache.TryRemove(key, out _);
                }
            }
        }
    }

    private async Task<string> GetChatGptResponse(string taskDescription, string userPrompt, EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId, string taskType)
    {
        // Limpiar cache si es necesario para prevenir memory leaks
        CleanupCacheIfNeeded();
        
        // Crear una clave de cache determinista usando SHA256
        var cacheKey = GenerateCacheKey(taskType, taskDescription, userPrompt);

        // Intentar obtener de la cache primero
        if (_responseCache.TryGetValue(cacheKey, out var cached))
        {
            if (DateTime.UtcNow.Subtract(cached.Timestamp).TotalMinutes < _cacheMinutes)
            {
                _logger.LogDebug("Using cached response for key {CacheKey}", cacheKey);
                return cached.Response;
            }
            // Remover entrada expirada
            _responseCache.TryRemove(cacheKey, out _);
        }

        if (string.IsNullOrEmpty(_apiKey))
        {
            _logger.LogError("OpenAI API Key not configured");
            return "Error: API Key not configured.";
        }

        if (string.IsNullOrEmpty(_model))
        {
            _logger.LogError("OpenAI Model not configured");
            return "Error: Model not configured.";
        }

        // No modificar headers aquí - ya están configurados en el constructor (thread-safe)

        var requestBody = new CustomOpenAIRequest
        {
            Model = _model,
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

            var response = await _httpClient.PostAsync(_baseUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API error: {StatusCode} - {ErrorContent}", response.StatusCode, errorContent);

                // En caso de error, devolver un mensaje genérico para preguntas de seguimiento
                if (taskType == "ScoreAnalysis" || taskType == "QuestionGeneration")
                {
                    return "OK"; // Indicar que no se debe generar pregunta adicional
                }

                // Never expose raw error details to the client
                return "Error: El servicio de IA no está disponible temporalmente. Intente de nuevo más tarde.";
            }

            var result = await response.Content.ReadFromJsonAsync<CustomOpenAIResponse>();
            var responseContent = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "No response.";

            // Almacenar en cache para respuestas frecuentes ANTES de guardar en BD
            if (!string.IsNullOrWhiteSpace(responseContent) && !responseContent.StartsWith("Error:"))
            {
                _responseCache[cacheKey] = new CachedResponse(responseContent, DateTime.UtcNow);
            }

            // Logging de uso de IA se hace DESPUÉS de obtener la respuesta exitosa
            // El guardado en BD se delega al handler que llama a este servicio
            // para mantener la transaccionalidad correcta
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
                    
                    // Nota: El SaveChangesAsync se ejecuta aquí pero idealmente debería
                    // manejarse en el handler para mantener transaccionalidad
                    await _unitOfWork.SaveChangesAsync();
                }
                else
                {
                    // Log a warning but continue processing - the service should work even if the session doesn't exist
                    _logger.LogWarning("EvaluationSessionId {EvaluationSessionId} does not exist in database, skipping AI usage log creation",
                        evaluationSessionId?.Value);
                }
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
        // Limpiar cache si es necesario para prevenir memory leaks
        CleanupCacheIfNeeded();
        
        // Crear una clave de cache determinista usando SHA256
        var cacheKey = GenerateCacheKey(taskType, taskDescription, userPrompt);

        // Intentar obtener de la cache primero
        if (_responseCache.TryGetValue(cacheKey, out var cached))
        {
            if (DateTime.UtcNow.Subtract(cached.Timestamp).TotalMinutes < _cacheMinutes)
            {
                _logger.LogDebug("Using cached response for key {CacheKey}", cacheKey);
                return (cached.Response, 0); // No hay tokens en cache
            }
            // Remover entrada expirada
            _responseCache.TryRemove(cacheKey, out _);
        }

        if (string.IsNullOrEmpty(_apiKey))
        {
            _logger.LogError("OpenAI API Key not configured");
            return ("Error: API Key not configured.", 0);
        }

        if (string.IsNullOrEmpty(_model))
        {
            _logger.LogError("OpenAI Model not configured");
            return ("Error: Model not configured.", 0);
        }

        // No modificar headers aquí - ya están configurados en el constructor (thread-safe)

        var requestBody = new CustomOpenAIRequest
        {
            Model = _model,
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

            var response = await _httpClient.PostAsync(_baseUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API error: {StatusCode} - {ErrorContent}", response.StatusCode, errorContent);

                // En caso de error, devolver un mensaje genérico para preguntas de seguimiento
                if (taskType == "ScoreAnalysis" || taskType == "QuestionGeneration")
                {
                    return ("OK", 0); // Indicar que no se debe generar pregunta adicional
                }

                // Never expose raw error details to the client
                return ("Error: El servicio de IA no está disponible temporalmente. Intente de nuevo más tarde.", 0);
            }

            var result = await response.Content.ReadFromJsonAsync<CustomOpenAIResponse>();
            var responseContent = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "No response.";
            var totalTokens = result?.Usage?.TotalTokens ?? 0;

            // Almacenar en cache para respuestas frecuentes ANTES de guardar en BD
            if (!string.IsNullOrWhiteSpace(responseContent) && !responseContent.StartsWith("Error:"))
            {
                _responseCache[cacheKey] = new CachedResponse(responseContent, DateTime.UtcNow);
            }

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
                    
                    await _unitOfWork.SaveChangesAsync();
                }
                else
                {
                    // Log a warning but continue processing - the service should work even if the session doesn't exist
                    _logger.LogWarning("EvaluationSessionId {EvaluationSessionId} does not exist in database, skipping AI usage log creation",
                        evaluationSessionId?.Value);
                }
            }

            return (responseContent, totalTokens);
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

    /// <summary>
    /// Usa IA para hacer match semántico entre lo que escribe el estudiante y las materias disponibles.
    /// Retorna el nombre exacto de la materia que mejor coincide, o null si no hay match.
    /// </summary>
    public async Task<ErrorOr<string?>> MatchSubjectByName(string userInput, List<string> availableSubjects)
    {
        if (string.IsNullOrWhiteSpace(userInput) || availableSubjects.Count == 0)
            return (string?)null;

        var subjectList = string.Join("\n", availableSubjects.Select((s, i) => $"{i + 1}. {s}"));

        var systemPrompt = "Eres un asistente que hace matching semántico de nombres de materias universitarias. " +
            "El estudiante escribe el nombre de su materia de forma informal y debes encontrar la materia que mejor coincide de la lista. " +
            "RESPONDE ÚNICAMENTE con el nombre exacto de la materia de la lista que mejor coincida. " +
            "Si ninguna materia coincide razonablemente, responde EXACTAMENTE: NONE";

        var userPrompt = $"El estudiante escribió: \"{userInput}\"\n\nMaterias disponibles:\n{subjectList}\n\n" +
            "¿Cuál es la materia que mejor coincide? Responde SOLO con el nombre exacto de la lista.";

        try
        {
            if (string.IsNullOrEmpty(_apiKey) || string.IsNullOrEmpty(_model))
            {
                _logger.LogError("OpenAI not configured for subject matching");
                return (string?)null;
            }

            var requestBody = new CustomOpenAIRequest
            {
                Model = _model,
                Messages = new List<CustomMessage>
                {
                    new() { Role = "system", Content = systemPrompt },
                    new() { Role = "user", Content = userPrompt }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("OpenAI API error during subject matching: {StatusCode}", response.StatusCode);
                return (string?)null;
            }

            var result = await response.Content.ReadFromJsonAsync<CustomOpenAIResponse>();
            var matchResult = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "";

            // Remove quotes if present
            matchResult = matchResult.Trim('"', '\'', ' ', '\n', '\r');

            if (string.IsNullOrWhiteSpace(matchResult) || matchResult.Equals("NONE", StringComparison.OrdinalIgnoreCase))
                return (string?)null;

            // Verify the result is actually in our list
            var matched = availableSubjects.FirstOrDefault(s =>
                s.Equals(matchResult, StringComparison.OrdinalIgnoreCase));

            return matched;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during subject semantic matching");
            return (string?)null;
        }
    }

    public async Task<ErrorOr<string>> GenerateCongratulationEmail(
        string professorName,
        decimal averageScore,
        int totalEvaluations,
        string subjectNames,
        string programName,
        Dictionary<string, decimal>? categoryScores = null)
    {
        var categoryInfo = "";
        if (categoryScores != null && categoryScores.Count > 0)
        {
            categoryInfo = "\n\nPuntuaciones por categoría:\n" +
                string.Join("\n", categoryScores.Select(kv => $"- {kv.Key}: {kv.Value:F1}/5"));
        }

        var systemPrompt = @"Eres un asistente de la Universitaria de Colombia que redacta correos de felicitación para profesores destacados.
Genera un correo HTML profesional, cálido y motivador. El correo debe:
- Felicitar al profesor por su excelente desempeño según las evaluaciones docentes
- Mencionar sus puntuaciones y reconocer áreas fuertes
- Incluir un mensaje inspirador sobre el impacto positivo en los estudiantes
- Usar un tono institucional pero cercano
- Estar en español
- Usar colores institucionales: azul oscuro (#030568) y dorado (#facc15)
- Incluir el logo mental de 'Universitaria de Colombia'
- El HTML debe ser completo con estilos inline para compatibilidad con clientes de correo
- NO incluir firma personal, solo firma institucional";

        var userPrompt = $@"Genera un correo de felicitación para el siguiente profesor destacado:

Nombre: {professorName}
Programa: {programName}
Materias: {subjectNames}
Promedio general: {averageScore:F2}/5.0
Total de evaluaciones: {totalEvaluations}{categoryInfo}

El correo debe ser en formato HTML completo con estilos inline.";

        try
        {
            if (string.IsNullOrEmpty(_apiKey) || string.IsNullOrEmpty(_model))
            {
                return Error.Failure("OpenAI.NotConfigured", "OpenAI no está configurado.");
            }

            var requestBody = new CustomOpenAIRequest
            {
                Model = _model,
                Messages = new List<CustomMessage>
                {
                    new() { Role = "system", Content = systemPrompt },
                    new() { Role = "user", Content = userPrompt }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API error generating congratulation: {StatusCode} - {Body}",
                    response.StatusCode, errorBody);
                return Error.Failure("OpenAI.ApiError", $"Error de API OpenAI: {response.StatusCode}");
            }

            var result = await response.Content.ReadFromJsonAsync<CustomOpenAIResponse>();
            var emailHtml = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(emailHtml))
            {
                return Error.Failure("OpenAI.EmptyResponse", "OpenAI devolvió una respuesta vacía.");
            }

            _logger.LogInformation(
                "Congratulation email generated for professor {ProfessorName} ({AverageScore:F2}/5)",
                professorName, averageScore);

            return emailHtml;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating congratulation email for {ProfessorName}", professorName);
            return Error.Failure("OpenAI.Error", $"Error generando felicitación: {ex.Message}");
        }
    }

    public async Task<ErrorOr<string>> AnalyzeSentimentBatch(
        string professorName,
        string subjectName,
        List<string> studentResponses,
        decimal averageScore)
    {
        var responsesText = string.Join("\n", studentResponses.Select((r, i) => $"{i + 1}. {r}"));

        var systemPrompt = @"Eres un analista de sentimiento especializado en evaluaciones docentes universitarias.
Analiza las respuestas textuales de los estudiantes y genera un informe de sentimiento.

Responde SOLO en formato JSON con esta estructura:
{
  ""overallSentiment"": ""POSITIVO|NEUTRAL|NEGATIVO|MIXTO"",
  ""sentimentScore"": 0.0,
  ""positiveCount"": 0,
  ""neutralCount"": 0,
  ""negativeCount"": 0,
  ""keyThemes"": [
    {""theme"": ""tema"", ""sentiment"": ""POSITIVO|NEGATIVO|NEUTRAL"", ""frequency"": 0, ""examples"": [""ejemplo""]}
  ],
  ""strengths"": [""fortaleza identificada""],
  ""concerns"": [""preocupacion identificada""],
  ""alerts"": [
    {""level"": ""HIGH|MEDIUM|LOW"", ""message"": ""descripcion de la alerta""}
  ],
  ""summary"": ""Resumen ejecutivo del analisis de sentimiento en 2-3 oraciones""
}

Notas:
- sentimentScore: -1.0 (muy negativo) a 1.0 (muy positivo)
- alerts HIGH: problemas graves (acoso, discriminacion, incompetencia)
- alerts MEDIUM: patrones preocupantes recurrentes
- alerts LOW: areas de mejora menor
- Responde en espanol
- Responde SOLO con el JSON, sin markdown ni texto adicional.";

        var userPrompt = $@"Analiza el sentimiento de las siguientes respuestas de estudiantes:

Profesor: {professorName}
Materia: {subjectName}
Promedio numerico: {averageScore:F2}/5.0
Total de respuestas: {studentResponses.Count}

Respuestas de estudiantes:
{responsesText}";

        try
        {
            if (string.IsNullOrEmpty(_apiKey) || string.IsNullOrEmpty(_model))
            {
                return Error.Failure("OpenAI.NotConfigured", "OpenAI no está configurado.");
            }

            var requestBody = new CustomOpenAIRequest
            {
                Model = _model,
                Messages = new List<CustomMessage>
                {
                    new() { Role = "system", Content = systemPrompt },
                    new() { Role = "user", Content = userPrompt }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API error analyzing sentiment: {StatusCode} - {Body}",
                    response.StatusCode, errorBody);
                return Error.Failure("OpenAI.ApiError", $"Error de API OpenAI: {response.StatusCode}");
            }

            var result = await response.Content.ReadFromJsonAsync<CustomOpenAIResponse>();
            var analysis = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(analysis))
            {
                return Error.Failure("OpenAI.EmptyResponse", "OpenAI devolvió una respuesta vacía.");
            }

            _logger.LogInformation(
                "Sentiment analysis completed for professor {ProfessorName}, {ResponseCount} responses",
                professorName, studentResponses.Count);

            return analysis;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing sentiment for {ProfessorName}", professorName);
            return Error.Failure("OpenAI.Error", $"Error analizando sentimiento: {ex.Message}");
        }
    }

    public async Task<ErrorOr<string>> SuggestOptimalSchedule(
        string shiftName,
        string cutInfo,
        int totalStudents,
        List<string> subjectNames,
        List<string>? historicalPatterns = null)
    {
        var historyInfo = "";
        if (historicalPatterns != null && historicalPatterns.Count > 0)
        {
            historyInfo = "\n\nPatrones históricos de evaluaciones anteriores:\n" +
                string.Join("\n", historicalPatterns.Select(p => $"- {p}"));
        }

        var systemPrompt = @"Eres un asistente experto en planificación académica de la Universitaria de Colombia.
Tu trabajo es sugerir las mejores fechas y horarios para programar evaluaciones docentes.

Considera estos factores:
- Las evaluaciones se envían por WhatsApp minutos antes de la clase
- Es mejor evaluar cuando los estudiantes están más receptivos (no en fechas cercanas a parciales)
- Distribuir evaluaciones para no sobrecargar a estudiantes en un solo día
- Las materias del orden 1 deberían evaluarse antes que las del orden 2
- Evitar lunes (ausentismo más alto) y viernes (fatiga de fin de semana)
- Preferir martes a jueves como días óptimos
- La evaluación debe ocurrir dentro del periodo del corte activo
- Enviar la evaluación 5-10 minutos antes del inicio de clase

Responde en formato JSON con la siguiente estructura:
{
  ""suggestions"": [
    {
      ""subjectName"": ""Nombre de la materia"",
      ""subjectOrder"": 1,
      ""suggestedDate"": ""YYYY-MM-DD"",
      ""suggestedStartTime"": ""HH:MM"",
      ""suggestedEndTime"": ""HH:MM"",
      ""evaluationMinutesBefore"": 7,
      ""reasoning"": ""Explicación breve de por qué esta fecha/hora es óptima""
    }
  ],
  ""generalRecommendations"": ""Recomendaciones generales para el administrador""
}

Responde SOLO con el JSON, sin markdown ni texto adicional.";

        var userPrompt = $@"Sugiere las mejores fechas y horarios para programar evaluaciones docentes con los siguientes datos:

Jornada: {shiftName}
Información del corte: {cutInfo}
Total de estudiantes: {totalStudents}
Materias a evaluar: {string.Join(", ", subjectNames)}{historyInfo}

Genera sugerencias óptimas para cada materia, considerando buenas prácticas de evaluación docente.";

        try
        {
            if (string.IsNullOrEmpty(_apiKey) || string.IsNullOrEmpty(_model))
            {
                return Error.Failure("OpenAI.NotConfigured", "OpenAI no está configurado.");
            }

            var requestBody = new CustomOpenAIRequest
            {
                Model = _model,
                Messages = new List<CustomMessage>
                {
                    new() { Role = "system", Content = systemPrompt },
                    new() { Role = "user", Content = userPrompt }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                _logger.LogError("OpenAI API error suggesting schedule: {StatusCode} - {Body}",
                    response.StatusCode, errorBody);
                return Error.Failure("OpenAI.ApiError", $"Error de API OpenAI: {response.StatusCode}");
            }

            var result = await response.Content.ReadFromJsonAsync<CustomOpenAIResponse>();
            var suggestion = result?.Choices?.FirstOrDefault()?.Message?.Content?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(suggestion))
            {
                return Error.Failure("OpenAI.EmptyResponse", "OpenAI devolvió una respuesta vacía.");
            }

            _logger.LogInformation(
                "Schedule suggestion generated for shift {ShiftName}, cut {CutInfo}, {SubjectCount} subjects",
                shiftName, cutInfo, subjectNames.Count);

            return suggestion;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating schedule suggestion for shift {ShiftName}", shiftName);
            return Error.Failure("OpenAI.Error", $"Error generando sugerencia: {ex.Message}");
        }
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
