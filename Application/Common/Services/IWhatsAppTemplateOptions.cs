namespace Application.Common.Services;

/// <summary>
/// Interfaz para las opciones de templates de WhatsApp
/// </summary>
public interface IWhatsAppTemplateOptions
{
    /// <summary>
    /// Nombre del template para recordatorio de evaluación
    /// </summary>
    string EvaluationReminder { get; }
    
    /// <summary>
    /// Nombre del template para notificación de cierre de corte
    /// </summary>
    string CutClosed { get; }
}
