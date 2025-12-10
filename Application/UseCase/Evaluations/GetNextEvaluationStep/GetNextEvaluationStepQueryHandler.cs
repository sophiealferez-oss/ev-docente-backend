using Application.UseCase.Evaluations.GetNextEvaluationStep;
using Application.Common;
using Domain.Abstractions;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Students;
using Domain.Entities.Professors;
using Domain.DomainErrors;
using Microsoft.Extensions.Logging;
using static Domain.Entities.EvaluationSessions.EvaluationSessionStatus;

namespace Application.UseCase.Evaluations.GetNextEvaluationStep;

public sealed class GetNextEvaluationStepQueryHandler : IQueryHandler<GetNextEvaluationStepQuery, EvaluationStepResponse>
{
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly ISubjectRepository _subjectRepository; // No longer directly used
    private readonly ICutRepository _cutRepository;
    private readonly IOpenAIService _openAIService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetNextEvaluationStepQueryHandler> _logger;
    private readonly IAcademicProgressionService _academicProgressionService;

    private const int ScoreThreshold = 2; // Custom questions se generan solo cuando score <= 2
    private const int MaxCustomQuestions = 1;

    public GetNextEvaluationStepQueryHandler(
        IBaseQuestionRepository baseQuestionRepository,
        IBaseQuestionAnswerRepository baseQuestionAnswerRepository,
        ICustomQuestionRepository customQuestionRepository,
        ICustomQuestionAnswerRepository customQuestionAnswerRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IStudentRepository studentRepository,
        IProfessorRepository professorRepository,
        IModuleRepository moduleRepository,
        // ISubjectRepository subjectRepository, // No longer directly used
        ICutRepository cutRepository,
        IOpenAIService openAIService,
        IUnitOfWork unitOfWork,
        ILogger<GetNextEvaluationStepQueryHandler> logger,
        IAcademicProgressionService academicProgressionService)
    {
        _baseQuestionRepository = baseQuestionRepository;
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _customQuestionRepository = customQuestionRepository;
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _studentRepository = studentRepository;
        _professorRepository = professorRepository;
        _moduleRepository = moduleRepository;
        // _subjectRepository = subjectRepository; // No longer directly used
        _cutRepository = cutRepository;
        _openAIService = openAIService;
        _unitOfWork = unitOfWork;
        _logger = logger;
        _academicProgressionService = academicProgressionService;
    }

    public async Task<ErrorOr<EvaluationStepResponse>> Handle(GetNextEvaluationStepQuery request, CancellationToken cancellationToken)
    {
        var session = await _evaluationSessionRepository.GetByIdAsync(new EvaluationSessionId(request.EvaluationSessionId), cancellationToken);
        if (session is null || session.StudentId.Value != request.StudentId)
        {
            return Errors.EvaluationSession.NotFound;
        }

        // Validar acceso a la evaluación (debe estar programada y en la fecha correcta)
        var accessValidation = session.ValidateAccess(DateTime.UtcNow);
        if (accessValidation.IsError)
        {
            // Guardar cambios si el estado cambió automáticamente
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return accessValidation.Errors;
        }

        // Obtener el número de corte de la sesión
        if (session.Cut == null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        var cutNumber = session.Cut.CutNumber;

        var lastBaseAnswer = await _baseQuestionAnswerRepository.GetLatestForSessionAsync(session.Id, cancellationToken);
        var lastCustomAnswer = await _customQuestionAnswerRepository.GetLatestForSessionAsync(session.Id, cancellationToken);

        if (lastBaseAnswer is null && lastCustomAnswer is null)
        {
            return await GetWelcomeMessage(session, cancellationToken);
        }

        if (lastBaseAnswer != null && (lastCustomAnswer == null || lastBaseAnswer.AnsweredAt > lastCustomAnswer.AnsweredAt))
        {
            return await HandleLastAnswerWasBase(lastBaseAnswer, session, cutNumber, cancellationToken);
        }

        if (lastCustomAnswer != null)
        {
            return await HandleLastAnswerWasCustom(lastCustomAnswer, cutNumber, cancellationToken);
        }

        return Errors.EvaluationSession.FlowError;
    }

    private async Task<ErrorOr<EvaluationStepResponse>> GetWelcomeMessage(EvaluationSession session, CancellationToken cancellationToken)
    {
        // Obtener los datos necesarios para el mensaje de bienvenida
        var student = await _studentRepository.GetById(session.StudentId);
        var professor = await _professorRepository.GetById(session.ProfessorId);
        var module = await _moduleRepository.GetByIdAsync(session.ModuleId, cancellationToken);
        var subject = session.ModuleSubject?.Subject; // Access Subject via ModuleSubject navigation property
        var cut = await _cutRepository.GetByIdAsync(session.CutId, cancellationToken);

        // Crear el mensaje de bienvenida con los placeholders
        var welcomeMessage = $"Bienvenido {student?.FullName ?? "Estudiante"}, usted está evaluando al docente {professor?.FullName ?? "Docente"} en el módulo {module?.ModuleNumber ?? 0}, materia {subject?.Name ?? "Materia"}, corte {cut?.CutNumber ?? 0}.";

        // Después del mensaje de bienvenida, devolver también la primera pregunta base
        var cutNumber = cut?.CutNumber ?? 1;
        var firstQuestion = await _baseQuestionRepository.GetFirstAsync(cutNumber, cancellationToken);

        if (firstQuestion is null)
        {
            return new EvaluationStepResponse(Completed, null, null, welcomeMessage, null, "text");
        }

        var totalQuestions = await _baseQuestionRepository.GetTotalCountByCutNumberAsync(cutNumber, cancellationToken);
        var formattedStatement = FormatQuestionStatement(firstQuestion.Statement.Value, cutNumber, firstQuestion.Order, 1, totalQuestions, firstQuestion.QuestionType);

        var inputType = firstQuestion.QuestionType == QuestionType.Text ? "text" : "score";

        // Combinar el mensaje de bienvenida con la primera pregunta
        var combinedMessage = $"{welcomeMessage}\n\n{formattedStatement}";

        // Cambiar el estado a IN_PROGRESS cuando se inicia la evaluación
        if (session.Status == Scheduled)
        {
            session.MarkAsInProgress();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return new EvaluationStepResponse(InProgress, "Base", firstQuestion.Id.Value, combinedMessage, null, inputType);
    }

    private async Task<ErrorOr<EvaluationStepResponse>> GetFirstBaseQuestion(int cutNumber, CancellationToken cancellationToken)
    {
        var firstQuestion = await _baseQuestionRepository.GetFirstAsync(cutNumber, cancellationToken);
        if (firstQuestion is null)
        {
            return new EvaluationStepResponse(Completed, null, null, null, null, null);
        }

        var totalQuestions = await _baseQuestionRepository.GetTotalCountByCutNumberAsync(cutNumber, cancellationToken);
        var formattedStatement = FormatQuestionStatement(firstQuestion.Statement.Value, cutNumber, firstQuestion.Order, 1, totalQuestions, firstQuestion.QuestionType);

        var inputType = firstQuestion.QuestionType == QuestionType.Text ? "text" : "score";
        return new EvaluationStepResponse(InProgress, "Base", firstQuestion.Id.Value, formattedStatement, null, inputType);
    }

    private async Task<ErrorOr<EvaluationStepResponse>> HandleLastAnswerWasBase(BaseQuestionAnswer lastBaseAnswer, EvaluationSession session, int cutNumber, CancellationToken cancellationToken)
    {
        // Si la respuesta es de tipo texto (pregunta abierta), pasar directamente a la siguiente pregunta base
        if (lastBaseAnswer.Score == null && !string.IsNullOrWhiteSpace(lastBaseAnswer.StudentAnswer?.Value))
        {
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        // Si no hay score, no deberíamos llegar aquí, pero por seguridad pasamos a la siguiente pregunta
        if (lastBaseAnswer.Score == null)
        {
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        // Solo generar custom questions si el score es <= 2 (enteros)
        if (lastBaseAnswer.Score.Value > ScoreThreshold)
        {
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        // Verificar si ya hay custom questions sin responder para esta base answer
        var nextUnansweredCustomQuestion = await _customQuestionRepository.GetNextUnansweredForBaseAnswerAsync(
            lastBaseAnswer.Id,
            session.Id,
            cancellationToken);

        // Si hay una custom question sin responder, devolverla
        if (nextUnansweredCustomQuestion != null)
        {
            return new EvaluationStepResponse(
                InProgress,
                "Custom",
                nextUnansweredCustomQuestion.Id.Value,
                nextUnansweredCustomQuestion.StatementCustom.Value,
                lastBaseAnswer.BaseQuestionId.Value,
                "text");
        }

        // Si no hay custom questions sin responder, verificar si ya se alcanzó el máximo
        var customQuestionsForBaseAnswerCount = await _customQuestionRepository.GetCountForBaseAnswerAsync(lastBaseAnswer.Id, cancellationToken);

        if (customQuestionsForBaseAnswerCount >= MaxCustomQuestions)
        {
            // Ya se alcanzó el máximo de preguntas custom, pasar a la siguiente pregunta base
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        // Generar una nueva custom question
        var baseQuestion = await _baseQuestionRepository.GetById(lastBaseAnswer.BaseQuestionId);
        if (baseQuestion is null) return Errors.BaseQuestion.NotFound;

        // Obtener solo las preguntas custom anteriores (sin respuestas) para evitar redundancias
        var allCustomQuestions = await _customQuestionRepository.GetAllForSessionAsync(session.Id, cancellationToken);
        var previousCustomQuestions = allCustomQuestions
            .Select(cq => cq.StatementCustom.Value)
            .ToList();

        var customQuestionStatementResult = await _openAIService.AnalyzeScoreAndGenerateQuestion(
            lastBaseAnswer.Score.Value,
            baseQuestion.Statement.Value,
            session.Id,
            null,
            lastBaseAnswer.StudentAnswer?.Value,
            previousCustomQuestions.Count > 0 ? previousCustomQuestions : null);

        // Guardar los logs de uso de IA en la base de datos
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (customQuestionStatementResult.IsError)
        {
            _logger.LogError("Error calling OpenAI service: {Errors}", string.Join(", ", customQuestionStatementResult.Errors.Select(e => e.Description)));

            // Si hay error con OpenAI, pasar a la siguiente pregunta base
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        var customQuestionStatement = customQuestionStatementResult.Value;

        if (customQuestionStatement == "OK")
        {
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        var newCustomQuestionResult = CustomQuestion.Create(
            new CustomQuestionId(Guid.NewGuid()),
            lastBaseAnswer.Id,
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

        return new EvaluationStepResponse(InProgress, "Custom", newCustomQuestion.Id.Value, newCustomQuestion.StatementCustom.Value, lastBaseAnswer.BaseQuestionId.Value, "text");
    }

    private async Task<ErrorOr<EvaluationStepResponse>> HandleLastAnswerWasCustom(CustomQuestionAnswer lastCustomAnswer, int cutNumber, CancellationToken cancellationToken)
    {
        var customQuestionOrigin = await _customQuestionRepository.GetByIdAsync(lastCustomAnswer.CustomQuestionId.Value, cancellationToken);
        if (customQuestionOrigin is null) return Errors.CustomQuestion.NotFound;

        var baseAnswerOrigin = await _baseQuestionAnswerRepository.GetById(customQuestionOrigin.BaseQuestionAnswerId);
        if (baseAnswerOrigin is null) return Errors.BaseQuestionAnswer.NotFound;

        var session = await _evaluationSessionRepository.GetByIdAsync(lastCustomAnswer.EvaluationSessionId, cancellationToken);
        if (session is null) return Errors.EvaluationSession.NotFound;

        // Analizar la justificación de la respuesta del estudiante
        var justificationAnalysisResult = await _openAIService.AnalyzeJustification(lastCustomAnswer.StudentAnswer?.Value ?? "", session.Id, customQuestionOrigin.Id);

        // Guardar los logs de uso de IA en la base de datos
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        string justificationAnalysis;
        if (justificationAnalysisResult.IsError)
        {
            _logger.LogError("Error calling OpenAI service for justification analysis: {Errors}", string.Join(", ", justificationAnalysisResult.Errors.Select(e => e.Description)));
            // Si hay error con OpenAI, asumir justificación válida para no interrumpir el flujo
            justificationAnalysis = "OK";
        }
        else
        {
            justificationAnalysis = justificationAnalysisResult.Value;
        }

        // Si la justificación es suficiente (OK), pasar a la siguiente pregunta base
        if (justificationAnalysis == "OK")
        {
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        // Si la justificación no es suficiente, verificar si hay custom questions sin responder
        var nextUnansweredCustomQuestion = await _customQuestionRepository.GetNextUnansweredForBaseAnswerAsync(
            baseAnswerOrigin.Id,
            session.Id,
            cancellationToken);

        // Si hay una custom question sin responder, devolverla
        if (nextUnansweredCustomQuestion != null)
        {
            return new EvaluationStepResponse(
                InProgress,
                "Custom",
                nextUnansweredCustomQuestion.Id.Value,
                nextUnansweredCustomQuestion.StatementCustom.Value,
                baseAnswerOrigin.BaseQuestionId.Value,
                "text");
        }

        // Si no hay custom questions sin responder, verificar si ya se alcanzó el máximo
        var customQuestionsForBaseAnswerCount = await _customQuestionRepository.GetCountForBaseAnswerAsync(baseAnswerOrigin.Id, cancellationToken);

        if (customQuestionsForBaseAnswerCount >= MaxCustomQuestions)
        {
            // Ya se alcanzó el máximo de preguntas custom, pasar a la siguiente pregunta base
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        // Generar una nueva custom question de seguimiento
        var baseQuestion = await _baseQuestionRepository.GetById(baseAnswerOrigin.BaseQuestionId);
        if (baseQuestion is null) return Errors.BaseQuestion.NotFound;

        var previousCustomQuestions = await _customQuestionRepository.GetByBaseAnswerIdAsync(baseAnswerOrigin.Id, cancellationToken);
        var previousCustomQuestionsStatements = previousCustomQuestions.Select(cq => cq.StatementCustom.Value).ToList();

        // Si no hay score, no deberíamos generar custom questions
        if (baseAnswerOrigin.Score == null)
        {
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        var newQuestionStatementResult = await _openAIService.GenerateFollowUpQuestion(
            baseAnswerOrigin.Score.Value,
            baseQuestion.Statement.Value,
            previousCustomQuestionsStatements,
            session.Id,
            customQuestionOrigin.Id,
            baseAnswerOrigin.StudentAnswer?.Value);

        // Guardar los logs de uso de IA en la base de datos
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (newQuestionStatementResult.IsError)
        {
            _logger.LogError("Error calling OpenAI service for follow-up question: {Errors}", string.Join(", ", newQuestionStatementResult.Errors.Select(e => e.Description)));

            // Si hay error con OpenAI, pasar a la siguiente pregunta base
            return await GetNextUnansweredBaseQuestion(session.Id, cutNumber, cancellationToken);
        }

        var newQuestionStatement = newQuestionStatementResult.Value;

        var newCustomQuestionResult = CustomQuestion.Create(
            new CustomQuestionId(Guid.NewGuid()),
            baseAnswerOrigin.Id,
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

        return new EvaluationStepResponse(InProgress, "Custom", newCustomQuestion.Id.Value, newCustomQuestion.StatementCustom.Value, baseAnswerOrigin.BaseQuestionId.Value, "text");
    }

    private async Task<ErrorOr<EvaluationStepResponse>> GetNextUnansweredBaseQuestion(EvaluationSessionId sessionId, int cutNumber, CancellationToken cancellationToken)
    {
        var answeredBaseQuestionIds = await _baseQuestionAnswerRepository.GetAnsweredIdsForSessionAsync(sessionId, cancellationToken);

        var nextBaseQuestion = await _baseQuestionRepository.GetNextUnansweredAsync(answeredBaseQuestionIds, cutNumber, cancellationToken);

        if (nextBaseQuestion is null)
        {
            // La evaluación está completa, generar y guardar el resumen y actualizar el estado
            await GenerateAndSaveSummary(sessionId, cancellationToken);

            // Obtener la sesión actualizada con el resumen
            var session = await _evaluationSessionRepository.GetByIdAsync(sessionId, cancellationToken);

            return new EvaluationStepResponse(Completed, null, null, null, null, null, session?.Summary?.Value);
        }

        var totalQuestions = await _baseQuestionRepository.GetTotalCountByCutNumberAsync(cutNumber, cancellationToken);
        var currentQuestionNumber = answeredBaseQuestionIds.Count + 1;
        var formattedStatement = FormatQuestionStatement(nextBaseQuestion.Statement.Value, cutNumber, nextBaseQuestion.Order, currentQuestionNumber, totalQuestions, nextBaseQuestion.QuestionType);

        var inputType = nextBaseQuestion.QuestionType == QuestionType.Text ? "text" : "score";
        return new EvaluationStepResponse(InProgress, "Base", nextBaseQuestion.Id.Value, formattedStatement, null, inputType);
    }

    private static string FormatQuestionStatement(string statement, int cutNumber, int questionOrder, int currentQuestionNumber, int totalQuestions, QuestionType questionType)
    {
        // Si es una pregunta de texto (abierta), solo devolver el statement sin opciones
        if (questionType == QuestionType.Text)
        {
            return statement;
        }

        // Obtener las opciones para esta pregunta
        var options = QuestionOptionsService.GetOptionsForQuestion(cutNumber, questionOrder);

        if (options.Length == 0)
        {
            // No hay opciones definidas, devolver solo el statement
            return statement;
        }

        // Formatear las opciones (sin números, solo el texto de cada opción, una por línea)
        var optionsText = string.Join("\n", options);

        // Retornar el formato: pregunta seguida de las opciones separadas por doble salto de línea
        return $"{statement}\n\n{optionsText}";
    }

    private async Task GenerateAndSaveSummary(EvaluationSessionId sessionId, CancellationToken cancellationToken)
    {
        // Obtener la sesión
        var session = await _evaluationSessionRepository.GetByIdAsync(sessionId, cancellationToken);
        if (session is null) return;

        // Si ya tiene un resumen, asegurar que el estado esté en COMPLETED y retornar
        if (!string.IsNullOrWhiteSpace(session.Summary?.Value))
        {
            if (session.Status != Completed)
            {
                session.UpdateStatus(Completed);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            return;
        }

        // Obtener todas las respuestas base y custom
        var baseAnswers = await _baseQuestionAnswerRepository.GetAllForSessionAsync(sessionId, cancellationToken);
        var customAnswers = await _customQuestionAnswerRepository.GetAllForSessionAsync(sessionId, cancellationToken);

        // Formatear las respuestas base
        var baseQuestionAnswersFormatted = new List<string>();
        foreach (var answer in baseAnswers)
        {
            var questionText = answer.BaseQuestion?.Statement.Value ?? "Pregunta base";

            // Construir la respuesta incluyendo score y/o texto según lo que esté disponible
            var formattedAnswer = questionText + ": ";

            // Si tiene score, incluir la calificación
            if (answer.Score != null)
            {
                formattedAnswer += $"Calificación {answer.Score.Value}/5";

                // Si también tiene respuesta de texto, agregarla
                if (!string.IsNullOrWhiteSpace(answer.StudentAnswer?.Value))
                {
                    formattedAnswer += $". Respuesta: {answer.StudentAnswer.Value}";
                }
            }
            // Si solo tiene StudentAnswer (pregunta de texto como sugerencias)
            else if (!string.IsNullOrWhiteSpace(answer.StudentAnswer?.Value))
            {
                formattedAnswer += answer.StudentAnswer.Value;
            }

            baseQuestionAnswersFormatted.Add(formattedAnswer);
        }

        // Formatear las respuestas custom
        var customQuestionAnswersFormatted = new List<string>();
        foreach (var answer in customAnswers)
        {
            var questionText = answer.CustomQuestion?.StatementCustom.Value ?? "Pregunta custom";
            if (!string.IsNullOrWhiteSpace(answer.StudentAnswer?.Value))
            {
                customQuestionAnswersFormatted.Add($"{questionText}: {answer.StudentAnswer.Value}");
            }
        }

        // Obtener el estudiante y el profesor para incluir en el resumen
        var student = await _studentRepository.GetById(session.StudentId);
        var professor = await _professorRepository.GetById(session.ProfessorId);

        var studentDocument = student?.Document ?? "";
        var professorName = professor?.FullName ?? "";

        // Generar el resumen usando IA
        var summaryResult = await _openAIService.GenerateEvaluationSummary(
            baseQuestionAnswersFormatted,
            customQuestionAnswersFormatted,
            sessionId,
            studentDocument,
            professorName);

        // Guardar los logs de uso de IA
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        string summary;
        if (summaryResult.IsError)
        {
            _logger.LogError("Error calling OpenAI service for evaluation summary: {Errors}", string.Join(", ", summaryResult.Errors.Select(e => e.Description)));

            // Si hay error con OpenAI, continuar sin resumen
            summary = "";
        }
        else
        {
            summary = summaryResult.Value;
        }

        // Verificar que el resumen no esté vacío
        if (string.IsNullOrWhiteSpace(summary))
        {
            _logger.LogWarning(
                "El resumen generado por IA está vacío para la sesión {SessionId}",
                sessionId.Value);
            // Continuar sin resumen
            session.UpdateStatus(EvaluationSessionStatus.Completed);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return;
        }

        // Calcular el prefijo que no cuenta en el límite de 350 caracteres
        // Usar expresión regular para encontrar el patrón del prefijo de manera flexible
        var prefixPattern = @"^El estudiante con el número de documento \d+ evaluó a .+? y opina que\s*";
        var regex = new System.Text.RegularExpressions.Regex(prefixPattern);
        var match = regex.Match(summary);

        string truncatedSummary;
        if (match.Success)
        {
            // El prefijo fue encontrado, extraer el contenido después del prefijo
            var prefixLength = match.Length;
            var prefix = summary.Substring(0, prefixLength);
            var contentAfterPrefix = summary.Substring(prefixLength);

            // El contenido real (después del prefijo) no debe exceder 350 caracteres
            if (contentAfterPrefix.Length > 350)
            {
                contentAfterPrefix = contentAfterPrefix.Substring(0, 347) + "...";
            }

            // Construir el resumen completo
            truncatedSummary = prefix + contentAfterPrefix;

            // Asegurar que el resumen completo no exceda 450 caracteres (límite de la base de datos)
            // Prefijo (~80 caracteres) + contenido (máximo 350 caracteres) = máximo 450 caracteres totales
            if (truncatedSummary.Length > 450)
            {
                var maxContentLength = Math.Max(0, 450 - prefixLength);
                if (maxContentLength > 0)
                {
                    contentAfterPrefix = contentAfterPrefix.Substring(0, Math.Min(maxContentLength - 3, contentAfterPrefix.Length - 3)) + "...";
                    truncatedSummary = prefix + contentAfterPrefix;
                }
                else
                {
                    // Si el prefijo es mayor a 450, truncar el prefijo mismo (caso extremo)
                    truncatedSummary = summary.Substring(0, 447) + "...";
                }
            }
        }
        else
        {
            // Si no tiene el prefijo esperado, verificar si tiene el prefijo exacto que esperamos
            var exactPrefix = $"El estudiante con el número de documento {studentDocument} evaluó a {professorName} y opina que";
            if (summary.StartsWith(exactPrefix))
            {
                var contentAfterPrefix = summary.Substring(exactPrefix.Length);
                if (contentAfterPrefix.Length > 350)
                {
                    contentAfterPrefix = contentAfterPrefix.Substring(0, 347) + "...";
                }

                truncatedSummary = exactPrefix + contentAfterPrefix;

                // Asegurar que el resumen completo no exceda 450 caracteres
                // Prefijo (~80 caracteres) + contenido (máximo 350 caracteres) = máximo 450 caracteres totales
                if (truncatedSummary.Length > 450)
                {
                    var maxContentLength = Math.Max(0, 450 - exactPrefix.Length);
                    if (maxContentLength > 0)
                    {
                        contentAfterPrefix = contentAfterPrefix.Substring(0, Math.Min(maxContentLength - 3, contentAfterPrefix.Length - 3)) + "...";
                        truncatedSummary = exactPrefix + contentAfterPrefix;
                    }
                    else
                    {
                        truncatedSummary = summary.Substring(0, 447) + "...";
                    }
                }
            }
            else
            {
                // Si no tiene el prefijo esperado, truncar a 450 caracteres totales
                truncatedSummary = summary.Length > 450
                    ? summary.Substring(0, 447) + "..."
                    : summary;
            }
        }

        // Actualizar la sesión con el resumen (truncado si es necesario)
        var updateSummaryResult = session.UpdateSummary(truncatedSummary);
        if (updateSummaryResult.IsError)
        {
            _logger.LogError(
                "Error al actualizar el resumen de la sesión {SessionId}: {Errors}. Resumen que se intentó guardar: {Summary}",
                sessionId.Value,
                string.Join(", ", updateSummaryResult.Errors.Select(e => e.Description)),
                truncatedSummary);
            // Continuar con el proceso aunque falle el resumen
        }

        // Actualizar el estado de la sesión a COMPLETED cuando se completa la evaluación
        if (session.Status != EvaluationSessionStatus.Completed)
        {
            session.UpdateStatus(EvaluationSessionStatus.Completed);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (updateSummaryResult.IsError)
        {
            _logger.LogWarning(
                "El resumen no se pudo guardar para la sesión {SessionId}, pero la evaluación se completó. Resumen generado: {Summary}",
                sessionId.Value,
                truncatedSummary);
        }
        else
        {
            _logger.LogInformation(
                "Resumen guardado exitosamente para la sesión {SessionId}. Longitud: {Length} caracteres",
                sessionId.Value,
                truncatedSummary.Length);
        }

        // Crear automáticamente la siguiente sesión de evaluación (siguiente corte o módulo)
        try
        {
            var nextSessionResult = await _academicProgressionService.GetOrCreateNextEvaluationSession(
                session.StudentId,
                session);

            if (nextSessionResult.IsError)
            {
                _logger.LogWarning(
                    "No se pudo crear la siguiente sesión de evaluación automáticamente para el estudiante {StudentId}. Error: {Error}",
                    session.StudentId.Value,
                    string.Join(", ", nextSessionResult.Errors.Select(e => e.Description)));
            }
            else
            {
                _logger.LogInformation(
                    "Siguiente sesión de evaluación creada automáticamente: {SessionId} para el estudiante {StudentId}",
                    nextSessionResult.Value.Id.Value,
                    session.StudentId.Value);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error al crear automáticamente la siguiente sesión de evaluación para el estudiante {StudentId}",
                session.StudentId.Value);
            // No lanzamos la excepción para no afectar el flujo principal
        }
    }

}
