using Application.Common;
using Application.Common.Services;
using Domain.Abstractions;
using Domain.Entities.EvaluationSessions;
using Domain.DomainErrors;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.Evaluations.GetNextEvaluationStep;

/// <summary>
/// Handler para determinar el siguiente paso en una evaluación docente.
/// Delegando la lógica principal a servicios especializados para mejor mantenibilidad.
/// </summary>
public sealed class GetNextEvaluationStepQueryHandler : IQueryHandler<GetNextEvaluationStepQuery, EvaluationStepResponse>
{
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly IEvaluationFlowService _evaluationFlowService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GetNextEvaluationStepQueryHandler> _logger;

    public GetNextEvaluationStepQueryHandler(
        IEvaluationSessionRepository evaluationSessionRepository,
        IBaseQuestionAnswerRepository baseQuestionAnswerRepository,
        ICustomQuestionAnswerRepository customQuestionAnswerRepository,
        IEvaluationFlowService evaluationFlowService,
        IUnitOfWork unitOfWork,
        ILogger<GetNextEvaluationStepQueryHandler> logger)
    {
        _evaluationSessionRepository = evaluationSessionRepository;
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _evaluationFlowService = evaluationFlowService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<EvaluationStepResponse>> Handle(
        GetNextEvaluationStepQuery request, 
        CancellationToken cancellationToken)
    {
        // 1. Validar que la sesión existe y pertenece al estudiante
        var session = await _evaluationSessionRepository.GetByIdAsync(
            new EvaluationSessionId(request.EvaluationSessionId), 
            cancellationToken);

        if (session is null || session.StudentId.Value != request.StudentId)
        {
            return Errors.EvaluationSession.NotFound;
        }

        // 2. Validar acceso a la evaluación (debe estar programada y en la fecha correcta)
        var accessValidation = session.ValidateAccess(DateTime.UtcNow);
        if (accessValidation.IsError)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return accessValidation.Errors;
        }

        // 3. Obtener el número de corte de la sesión
        if (session.Cut == null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        var cutNumber = session.Cut.CutNumber;

        // 4. Obtener las últimas respuestas para determinar el estado actual
        var lastBaseAnswer = await _baseQuestionAnswerRepository.GetLatestForSessionAsync(session.Id, cancellationToken);
        var lastCustomAnswer = await _customQuestionAnswerRepository.GetLatestForSessionAsync(session.Id, cancellationToken);

        // 5. Determinar el siguiente paso basado en el estado actual
        return await DetermineNextStepAsync(session, lastBaseAnswer, lastCustomAnswer, cutNumber, cancellationToken);
    }

    private async Task<ErrorOr<EvaluationStepResponse>> DetermineNextStepAsync(
        EvaluationSession session,
        Domain.Entities.BaseQuestionAnswers.BaseQuestionAnswer? lastBaseAnswer,
        Domain.Entities.CustomQuestionAnswers.CustomQuestionAnswer? lastCustomAnswer,
        int cutNumber,
        CancellationToken cancellationToken)
    {
        // Caso 1: No hay respuestas aún - Mostrar mensaje de bienvenida
        if (lastBaseAnswer is null && lastCustomAnswer is null)
        {
            return await _evaluationFlowService.GetWelcomeMessageAsync(session, cancellationToken);
        }

        // Caso 2: La última respuesta fue a una pregunta base
        if (lastBaseAnswer != null && (lastCustomAnswer == null || lastBaseAnswer.AnsweredAt > lastCustomAnswer.AnsweredAt))
        {
            return await _evaluationFlowService.HandleLastBaseAnswerAsync(
                lastBaseAnswer, 
                session, 
                cutNumber, 
                cancellationToken);
        }

        // Caso 3: La última respuesta fue a una pregunta custom
        if (lastCustomAnswer != null)
        {
            return await _evaluationFlowService.HandleLastCustomAnswerAsync(
                lastCustomAnswer, 
                cutNumber, 
                cancellationToken);
        }

        // Caso por defecto: Error en el flujo
        _logger.LogError(
            "Error en el flujo de evaluación para la sesión {SessionId}. Estado inconsistente.",
            session.Id.Value);

        return Errors.EvaluationSession.FlowError;
    }
}
