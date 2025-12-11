using Domain.Abstractions;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.DomainErrors;
using ErrorOr;
using Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Application.UseCase.Evaluations.AnswerCustomQuestion;

internal sealed class AnswerCustomQuestionCommandHandler : ICommandHandler<AnswerCustomQuestionCommand, Guid>
{
    private readonly ICustomQuestionAnswerRepository _customQuestionAnswerRepository;
    private readonly ICustomQuestionRepository _customQuestionRepository;
    private readonly IEvaluationSessionRepository _evaluationSessionRepository;
    private readonly IOpenAIService _openAIService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AnswerCustomQuestionCommandHandler> _logger;

    public AnswerCustomQuestionCommandHandler(
        ICustomQuestionAnswerRepository customQuestionAnswerRepository,
        ICustomQuestionRepository customQuestionRepository,
        IEvaluationSessionRepository evaluationSessionRepository,
        IOpenAIService openAIService,
        IUnitOfWork unitOfWork,
        ILogger<AnswerCustomQuestionCommandHandler> logger)
    {
        _customQuestionAnswerRepository = customQuestionAnswerRepository;
        _customQuestionRepository = customQuestionRepository;
        _evaluationSessionRepository = evaluationSessionRepository;
        _openAIService = openAIService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ErrorOr<Guid>> Handle(AnswerCustomQuestionCommand request, CancellationToken cancellationToken)
    {
        var evaluationSessionId = new EvaluationSessionId(request.EvaluationSessionId);
        var customQuestionId = new CustomQuestionId(request.CustomQuestionId);

        // Validar que la evaluación session existe
        var evaluationSession = await _evaluationSessionRepository.GetByIdAsync(evaluationSessionId, cancellationToken);
        if (evaluationSession is null)
        {
            return Errors.EvaluationSession.NotFound;
        }

        // Validar que la custom question existe
        var customQuestion = await _customQuestionRepository.GetByIdAsync(customQuestionId, cancellationToken);
        if (customQuestion is null)
        {
            return Errors.CustomQuestion.NotFound;
        }

        // Validar que no se pueda responder la misma custom question dos veces en la misma sesión
        var alreadyExists = await _customQuestionAnswerRepository.AlreadyExists(evaluationSessionId, customQuestionId);
        if (alreadyExists)
        {
            return Errors.CustomQuestionAnswer.AlreadyExists;
        }

        // Validar que la respuesta tenga sentido usando IA
        if (!string.IsNullOrWhiteSpace(request.StudentAnswer))
        {
            var justificationAnalysisResult = await _openAIService.AnalyzeJustification(
                request.StudentAnswer,
                evaluationSessionId,
                customQuestionId);

            // Nota: El log de uso de IA se guarda dentro del OpenAIService
            // No hacemos SaveChangesAsync aquí para evitar guardar datos si la respuesta es inválida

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

            // Si la respuesta no tiene sentido (FOLLOW_UP), devolver error
            // Nota: Los logs de IA ya se guardaron en el OpenAIService
            if (justificationAnalysis == "FOLLOW_UP")
            {
                return Errors.CustomQuestionAnswer.InvalidAnswer;
            }
        }

        // Crear la entidad usando el método de fábrica
        var answerResult = CustomQuestionAnswer.Create(
            new CustomQuestionAnswerId(Guid.NewGuid()),
            evaluationSessionId,
            customQuestionId,
            request.StudentAnswer);

        if (answerResult.IsError)
        {
            return answerResult.Errors;
        }

        var answer = answerResult.Value;

        _customQuestionAnswerRepository.Add(answer);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return answer.Id.Value;
    }
}