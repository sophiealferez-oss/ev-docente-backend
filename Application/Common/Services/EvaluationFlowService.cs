using Application.UseCase.Evaluations.GetNextEvaluationStep;
using Domain.Abstractions;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.DomainErrors;
using Microsoft.Extensions.Logging;
using static Domain.Entities.EvaluationSessions.EvaluationSessionStatus;

namespace Application.Common.Services;

/// <summary>
/// Servicio para manejar el flujo de evaluaciones docentes.
/// Determina el siguiente paso en una evaluación basándose en el estado actual.
/// </summary>
public class EvaluationFlowService : IEvaluationFlowService
{
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly IProfessorRepository _professorRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly ICutRepository _cutRepository;
    private readonly ICustomQuestionGeneratorService _customQuestionGeneratorService;
    private readonly IEvaluationSummaryService _evaluationSummaryService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<EvaluationFlowService> _logger;

    private const int ScoreThreshold = 2;

    public EvaluationFlowService(
        IBaseQuestionRepository baseQuestionRepository,
        IBaseQuestionAnswerRepository baseQuestionAnswerRepository,
        ICustomQuestionRepository customQuestionRepository,
        ICustomQuestionAnswerRepository customQuestionAnswerRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IStudentRepository studentRepository,
        IProfessorRepository professorRepository,
        IModuleRepository moduleRepository,
        ICutRepository cutRepository,
        ICustomQuestionGeneratorService customQuestionGeneratorService,
        IEvaluationSummaryService evaluationSummaryService,
        IUnitOfWork unitOfWork,
        ILogger<EvaluationFlowService> logger)
    {
        _baseQuestionRepository = baseQuestionRepository;
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _customQuestionRepository = customQuestionRepository;
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _studentRepository = studentRepository;
        _professorRepository = professorRepository;
        _moduleRepository = moduleRepository;
        _cutRepository = cutRepository;
        _customQuestionGeneratorService = customQuestionGeneratorService;
        _evaluationSummaryService = evaluationSummaryService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<EvaluationStepResponse>> GetWelcomeMessageAsync(
        EvaluationSession session, 
        CancellationToken cancellationToken)
    {
        // Try to use loaded navigation properties first, fallback to repository if null
        var studentName = session.StudentEnrollment?.Student?.FullName
            ?? (await _studentRepository.GetById(session.StudentId))?.FullName
            ?? "Estudiante";

        var professorName = session.ProfessorSubject?.Professor?.FullName
            ?? (await _professorRepository.GetById(session.ProfessorId))?.FullName
            ?? "Docente";

        var moduleNumber = session.StudentEnrollment?.Module?.ModuleNumber
            ?? (await _moduleRepository.GetByIdAsync(session.ModuleId, cancellationToken))?.ModuleNumber
            ?? 0;

        var subjectName = session.ModuleSubject?.Subject?.Name
            ?? session.StudentEnrollment?.ModuleSubject?.Subject?.Name
            ?? "Materia";

        var cut = session.Cut ?? await _cutRepository.GetByIdAsync(session.CutId, cancellationToken);
        var cutNumber = cut?.CutNumber ?? 1;

        _logger.LogInformation(
            "GetWelcomeMessageAsync - Student: {Student}, Professor: {Professor}, Module: {Module}, Subject: {Subject}, Cut: {Cut}",
            studentName, professorName, moduleNumber, subjectName, cutNumber);

        var firstQuestion = await _baseQuestionRepository.GetFirstAsync(cutNumber, cancellationToken);

        if (firstQuestion is null)
        {
            _logger.LogWarning("No base questions found for cut number {CutNumber}", cutNumber);
            return new EvaluationStepResponse(Completed, null, null, "No hay preguntas configuradas para este corte.", null, "text");
        }

        var totalQuestions = await _baseQuestionRepository.GetTotalCountByCutNumberAsync(cutNumber, cancellationToken);
        var formattedStatement = FormatQuestionStatement(firstQuestion.Statement.Value, cutNumber, firstQuestion.Order, 1, totalQuestions, firstQuestion.QuestionType);

        var inputType = firstQuestion.QuestionType == QuestionType.Text ? "text" : "score";

        // Cambiar el estado a IN_PROGRESS cuando se inicia la evaluación
        if (session.Status == Scheduled)
        {
            session.MarkAsInProgress();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        // Return just the first question, the welcome message was already sent in the template
        return new EvaluationStepResponse(InProgress, "Base", firstQuestion.Id.Value, formattedStatement, null, inputType);
    }

    public async Task<ErrorOr<EvaluationStepResponse>> GetNextUnansweredBaseQuestionAsync(
        EvaluationSessionId sessionId, 
        int cutNumber, 
        CancellationToken cancellationToken)
    {
        var answeredBaseQuestionIds = await _baseQuestionAnswerRepository.GetAnsweredIdsForSessionAsync(sessionId, cancellationToken);
        var nextBaseQuestion = await _baseQuestionRepository.GetNextUnansweredAsync(answeredBaseQuestionIds, cutNumber, cancellationToken);

        if (nextBaseQuestion is null)
        {
            // La evaluación está completa
            await _evaluationSummaryService.GenerateAndSaveSummaryAsync(sessionId, cancellationToken);

            var session = await _evaluationSessionRepository.GetByIdAsync(sessionId, cancellationToken);
            return new EvaluationStepResponse(Completed, null, null, null, null, null, session?.Summary?.Value);
        }

        var totalQuestions = await _baseQuestionRepository.GetTotalCountByCutNumberAsync(cutNumber, cancellationToken);
        var currentQuestionNumber = answeredBaseQuestionIds.Count + 1;
        var formattedStatement = FormatQuestionStatement(
            nextBaseQuestion.Statement.Value, 
            cutNumber, 
            nextBaseQuestion.Order, 
            currentQuestionNumber, 
            totalQuestions, 
            nextBaseQuestion.QuestionType);

        var inputType = nextBaseQuestion.QuestionType == QuestionType.Text ? "text" : "score";
        return new EvaluationStepResponse(InProgress, "Base", nextBaseQuestion.Id.Value, formattedStatement, null, inputType);
    }

    public async Task<ErrorOr<EvaluationStepResponse>> HandleLastBaseAnswerAsync(
        BaseQuestionAnswer lastBaseAnswer, 
        EvaluationSession session, 
        int cutNumber, 
        CancellationToken cancellationToken)
    {
        // Si la respuesta es de tipo texto, pasar directamente a la siguiente pregunta base
        if (lastBaseAnswer.Score == null && !string.IsNullOrWhiteSpace(lastBaseAnswer.StudentAnswer?.Value))
        {
            return await GetNextUnansweredBaseQuestionAsync(session.Id, cutNumber, cancellationToken);
        }

        // Si no hay score, pasar a la siguiente pregunta
        if (lastBaseAnswer.Score == null)
        {
            return await GetNextUnansweredBaseQuestionAsync(session.Id, cutNumber, cancellationToken);
        }

        // Solo generar custom questions si el score es <= 2
        if (lastBaseAnswer.Score.Value > ScoreThreshold)
        {
            return await GetNextUnansweredBaseQuestionAsync(session.Id, cutNumber, cancellationToken);
        }

        // Verificar si hay custom questions sin responder para esta base answer
        var nextUnansweredCustomQuestion = await _customQuestionRepository.GetNextUnansweredForBaseAnswerAsync(
            lastBaseAnswer.Id,
            session.Id,
            cancellationToken);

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

        // Generar una nueva custom question
        var customQuestionResult = await _customQuestionGeneratorService.GenerateCustomQuestionAsync(
            lastBaseAnswer, 
            session, 
            cancellationToken);

        if (customQuestionResult.IsError)
        {
            return customQuestionResult.Errors;
        }

        var customQuestion = customQuestionResult.Value;

        if (customQuestion != null)
        {
            return new EvaluationStepResponse(
                InProgress, 
                "Custom", 
                customQuestion.Id.Value, 
                customQuestion.StatementCustom.Value, 
                lastBaseAnswer.BaseQuestionId.Value, 
                "text");
        }

        // Si no se generó custom question, pasar a la siguiente base
        return await GetNextUnansweredBaseQuestionAsync(session.Id, cutNumber, cancellationToken);
    }

    public async Task<ErrorOr<EvaluationStepResponse>> HandleLastCustomAnswerAsync(
        CustomQuestionAnswer lastCustomAnswer, 
        int cutNumber, 
        CancellationToken cancellationToken)
    {
        var customQuestionOrigin = await _customQuestionRepository.GetByIdAsync(lastCustomAnswer.CustomQuestionId.Value, cancellationToken);
        if (customQuestionOrigin is null)
        {
            return Errors.CustomQuestion.NotFound;
        }

        var baseAnswerOrigin = await _baseQuestionAnswerRepository.GetById(customQuestionOrigin.BaseQuestionAnswerId);
        if (baseAnswerOrigin is null)
        {
            return Errors.BaseQuestionAnswer.NotFound;
        }

        var session = await _evaluationSessionRepository.GetByIdAsync(lastCustomAnswer.EvaluationSessionId, cancellationToken);
        if (session is null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        // Analizar la justificación de la respuesta
        var justificationAnalysis = await _customQuestionGeneratorService.AnalyzeJustificationAsync(
            lastCustomAnswer.StudentAnswer?.Value ?? "", 
            session.Id, 
            customQuestionOrigin.Id);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Si la justificación es suficiente (OK), pasar a la siguiente pregunta base
        if (!justificationAnalysis.IsError && justificationAnalysis.Value == "OK")
        {
            return await GetNextUnansweredBaseQuestionAsync(session.Id, cutNumber, cancellationToken);
        }

        // Verificar si hay custom questions sin responder
        var nextUnansweredCustomQuestion = await _customQuestionRepository.GetNextUnansweredForBaseAnswerAsync(
            baseAnswerOrigin.Id,
            session.Id,
            cancellationToken);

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

        // Generar pregunta de seguimiento si la justificación no fue suficiente
        var followUpResult = await _customQuestionGeneratorService.GenerateFollowUpQuestionAsync(
            baseAnswerOrigin,
            session,
            customQuestionOrigin.Id,
            cancellationToken);

        if (followUpResult.IsError)
        {
            return followUpResult.Errors;
        }

        var followUpQuestion = followUpResult.Value;

        if (followUpQuestion != null)
        {
            return new EvaluationStepResponse(
                InProgress, 
                "Custom", 
                followUpQuestion.Id.Value, 
                followUpQuestion.StatementCustom.Value, 
                baseAnswerOrigin.BaseQuestionId.Value, 
                "text");
        }

        // Si no se generó pregunta de seguimiento, pasar a la siguiente base
        return await GetNextUnansweredBaseQuestionAsync(session.Id, cutNumber, cancellationToken);
    }

    public string FormatQuestionStatement(
        string statement, 
        int cutNumber, 
        int questionOrder, 
        int currentQuestionNumber, 
        int totalQuestions, 
        QuestionType questionType)
    {
        // Si es una pregunta de texto (abierta), solo devolver el statement
        if (questionType == QuestionType.Text)
        {
            return statement;
        }

        // Obtener las opciones para esta pregunta
        var options = QuestionOptionsService.GetOptionsForQuestion(cutNumber, questionOrder);

        if (options.Length == 0)
        {
            return statement;
        }

        var optionsText = string.Join("\n", options);
        return $"{statement}\n\n{optionsText}";
    }
}
