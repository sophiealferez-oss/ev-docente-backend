namespace Application.Common.Services;

/// <summary>
/// Interfaz para las opciones de comandos de WhatsApp
/// </summary>
public interface IWhatsAppCommandOptions
{
    /// <summary>
    /// Verifica si un texto es un comando de inicio
    /// </summary>
    bool IsStartCommand(string text);
    
    /// <summary>
    /// Verifica si un texto es un comando de cancelación
    /// </summary>
    bool IsCancelCommand(string text);
    
    /// <summary>
    /// Verifica si un texto es un comando de ayuda
    /// </summary>
    bool IsHelpCommand(string text);
    
    /// <summary>
    /// Verifica si un texto es un comando de siguiente
    /// </summary>
    bool IsNextCommand(string text);
}
