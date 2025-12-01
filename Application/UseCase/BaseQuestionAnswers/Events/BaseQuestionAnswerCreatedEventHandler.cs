
using Application.UseCase.CustomQuestions.Commands.Create;
using Domain.Abstractions;
using Domain.DomainEvents.BaseQuestionAnswer;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.BaseQuestions;
using Domain.Entities.CustomQuestions;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Application.UseCase.BaseQuestionAnswers.Events;

public class BaseQuestionAnswerCreatedEventHandler : INotificationHandler<BaseQuestionAnswerCreatedDomainEvent>
{
    private readonly IBaseQuestionAnswerRepository _baseQuestionAnswerRepository;
    private readonly IBaseQuestionRepository _baseQuestionRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly IOpenAIService _openAIService;
    private readonly ISender _sender;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<BaseQuestionAnswerCreatedEventHandler> _logger;

    public BaseQuestionAnswerCreatedEventHandler(
        IBaseQuestionAnswerRepository baseQuestionAnswerRepository,
        IBaseQuestionRepository baseQuestionRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        ICustomQuestionAnswerRepository customQuestionAnswerRepository,
        ICustomQuestionRepository customQuestionRepository,
        IOpenAIService openAIService,
        ISender sender,
        IUnitOfWork unitOfWork,
        ILogger<BaseQuestionAnswerCreatedEventHandler> logger)
    {
        _baseQuestionAnswerRepository = baseQuestionAnswerRepository;
        _baseQuestionRepository = baseQuestionRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _customQuestionRepository = customQuestionRepository;
        _openAIService = openAIService;
        _sender = sender;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Handle(BaseQuestionAnswerCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var baseQuestionAnswer = await _baseQuestionAnswerRepository.GetById(notification.BaseQuestionAnswerId);
            if (baseQuestionAnswer is null)
            {
                _logger.LogWarning("BaseQuestionAnswer with ID {BaseQuestionAnswerId} not found", notification.BaseQuestionAnswerId);
                return;
            }

            var evaluationSession = await _evaluationSessionRepository.GetByIdAsync(baseQuestionAnswer.EvaluationSessionId, cancellationToken);
            if (evaluationSession is null)
            {
                _logger.LogWarning("EvaluationSession with ID {EvaluationSessionId} not found", baseQuestionAnswer.EvaluationSessionId);
                return;
            }

            // Registrar métrica de negocio para el score promedio
            if (baseQuestionAnswer.Score != null)
            {
                _logger.LogInformation("BaseQuestionAnswer created with Score {Score} for session {SessionId}",
                    baseQuestionAnswer.Score.Value, baseQuestionAnswer.EvaluationSessionId);
            }

            // Solo activar IA si hay un score y es <= 2 (enteros, no para preguntas abiertas)
            if (baseQuestionAnswer.Score != null && baseQuestionAnswer.Score.Value <= 2)
            {
                var baseQuestion = await _baseQuestionRepository.GetById(baseQuestionAnswer.BaseQuestionId);
                if (baseQuestion is null)
                {
                    _logger.LogWarning("BaseQuestion with ID {BaseQuestionId} not found", baseQuestionAnswer.BaseQuestionId);
                    return;
                }

                var scoreValue = baseQuestionAnswer.Score.Value;

                // Obtener solo las preguntas custom anteriores (sin respuestas) para evitar redundancias
                var allCustomQuestions = await _customQuestionRepository.GetAllForSessionAsync(baseQuestionAnswer.EvaluationSessionId, cancellationToken);
                var previousCustomQuestions = allCustomQuestions
                    .Select(cq => cq.StatementCustom)
                    .ToList();

                var openAIResponseResult = await _openAIService.AnalyzeScoreAndGenerateQuestion(
                    scoreValue,
                    baseQuestion.Statement.Value,
                    baseQuestionAnswer.EvaluationSessionId,
                    null,
                    baseQuestionAnswer.StudentAnswer?.Value,
                    previousCustomQuestions.Count > 0 ? previousCustomQuestions.Select(p => p.Value).ToList() : null);

                // Guardar los logs de uso de IA en la base de datos
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                if (openAIResponseResult.IsError)
                {
                    _logger.LogError("Error calling OpenAI service: {Errors}", string.Join(", ", openAIResponseResult.Errors.Select(e => e.Description)));
                }
                else
                {
                    var openAIResponse = openAIResponseResult.Value;

                    if (openAIResponse != "OK" && !string.IsNullOrWhiteSpace(openAIResponse))
                    {
                        var createCustomQuestionCommand = new CreateCustomQuestionCommand(
                            baseQuestionAnswer.Id.Value,
                            baseQuestionAnswer.EvaluationSessionId,
                            evaluationSession.ProfessorId.Value,
                            openAIResponse
                        );

                        await _sender.Send(createCustomQuestionCommand, cancellationToken);

                        _logger.LogInformation("Custom question created for low score {Score} in session {SessionId}",
                            scoreValue, baseQuestionAnswer.EvaluationSessionId);
                    }
                }
            }

            stopwatch.Stop();
            _logger.LogInformation("BaseQuestionAnswerCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing BaseQuestionAnswerCreatedDomainEvent for ID {BaseQuestionAnswerId}", notification.BaseQuestionAnswerId);
            // Aquí podríamos implementar lógica de reintento o notificación de error crítico
        }
    }
}
