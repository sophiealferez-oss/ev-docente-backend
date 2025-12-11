using Application.UseCase.Evaluations.GetNextEvaluationStep;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.EvaluationSessions;
using ErrorOr;

namespace Application.Common.Services;

/// <summary>
/// Servicio para manejar el flujo de evaluaciones docentes.
/// Determina el siguiente paso en una evaluación basándose en el estado actual.
/// </summary>
public interface IEvaluationFlowService
{
    /// <summary>
    /// Obtiene el mensaje de bienvenida junto con la primera pregunta base
    /// </summary>
    Task<ErrorOr<EvaluationStepResponse>> GetWelcomeMessageAsync(
        EvaluationSession session, 
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene la siguiente pregunta base sin responder para la sesión
    /// </summary>
    Task<ErrorOr<EvaluationStepResponse>> GetNextUnansweredBaseQuestionAsync(
        EvaluationSessionId sessionId, 
        int cutNumber, 
        CancellationToken cancellationToken);

    /// <summary>
    /// Maneja el flujo cuando la última respuesta fue a una pregunta base
    /// </summary>
    Task<ErrorOr<EvaluationStepResponse>> HandleLastBaseAnswerAsync(
        BaseQuestionAnswer lastBaseAnswer, 
        EvaluationSession session, 
        int cutNumber, 
        CancellationToken cancellationToken);

    /// <summary>
    /// Maneja el flujo cuando la última respuesta fue a una pregunta custom
    /// </summary>
    Task<ErrorOr<EvaluationStepResponse>> HandleLastCustomAnswerAsync(
        CustomQuestionAnswer lastCustomAnswer, 
        int cutNumber, 
        CancellationToken cancellationToken);

    /// <summary>
    /// Formatea el enunciado de una pregunta con sus opciones
    /// </summary>
    string FormatQuestionStatement(
        string statement, 
        int cutNumber, 
        int questionOrder, 
        int currentQuestionNumber, 
        int totalQuestions, 
        Domain.Entities.BaseQuestions.QuestionType questionType);
}
