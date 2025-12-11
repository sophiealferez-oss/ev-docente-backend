using Domain.Entities.EvaluationSessions;
using ErrorOr;

namespace Application.Common.Services;

/// <summary>
/// Servicio para generar y gestionar resúmenes de evaluación
/// </summary>
public interface IEvaluationSummaryService
{
    /// <summary>
    /// Genera y guarda el resumen de una sesión de evaluación completada
    /// </summary>
    Task GenerateAndSaveSummaryAsync(EvaluationSessionId sessionId, CancellationToken cancellationToken);

    /// <summary>
    /// Formatea las respuestas de la evaluación para generar el resumen
    /// </summary>
    Task<(List<string> BaseAnswers, List<string> CustomAnswers)> FormatAnswersForSummaryAsync(
        EvaluationSessionId sessionId, 
        CancellationToken cancellationToken);

    /// <summary>
    /// Trunca el resumen según las reglas de negocio (máximo 450 caracteres totales, 350 de contenido)
    /// </summary>
    string TruncateSummary(string summary, string studentDocument, string professorName);
}
