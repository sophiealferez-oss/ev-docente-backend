using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using ErrorOr;

namespace Application.Common.Services;

/// <summary>
/// Servicio para generar preguntas personalizadas usando IA.
/// Se encarga de la generación y gestión de custom questions basadas en respuestas con scores bajos.
/// </summary>
public interface ICustomQuestionGeneratorService
{
    /// <summary>
    /// Genera una nueva pregunta custom basada en una respuesta base con score bajo
    /// </summary>
    /// <param name="baseAnswer">La respuesta base que originó la necesidad de profundizar</param>
    /// <param name="session">La sesión de evaluación actual</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>La pregunta custom creada o null si se debe continuar con la siguiente pregunta base</returns>
    Task<ErrorOr<CustomQuestion?>> GenerateCustomQuestionAsync(
        BaseQuestionAnswer baseAnswer,
        EvaluationSession session,
        CancellationToken cancellationToken);

    /// <summary>
    /// Genera una pregunta de seguimiento cuando la justificación no fue suficiente
    /// </summary>
    /// <param name="baseAnswer">La respuesta base original</param>
    /// <param name="session">La sesión de evaluación actual</param>
    /// <param name="previousCustomQuestionId">ID de la pregunta custom anterior</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>La pregunta de seguimiento creada o null si se debe continuar</returns>
    Task<ErrorOr<CustomQuestion?>> GenerateFollowUpQuestionAsync(
        BaseQuestionAnswer baseAnswer,
        EvaluationSession session,
        CustomQuestionId previousCustomQuestionId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Analiza si una respuesta a una pregunta custom es suficiente
    /// </summary>
    /// <param name="studentAnswer">La respuesta del estudiante</param>
    /// <param name="sessionId">ID de la sesión</param>
    /// <param name="customQuestionId">ID de la pregunta custom</param>
    /// <returns>"OK" si la respuesta es suficiente, "FOLLOW_UP" si se necesita más información</returns>
    Task<ErrorOr<string>> AnalyzeJustificationAsync(
        string studentAnswer,
        EvaluationSessionId sessionId,
        CustomQuestionId customQuestionId);
}
