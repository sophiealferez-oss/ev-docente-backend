using Application.Common.Services;

namespace Infrastructure.Services.WhatsApp;

// Nota: TemplateOptions implementa IWhatsAppTemplateOptions
// Nota: CommandOptions implementa IWhatsAppCommandOptions

/// <summary>
/// Opciones de configuración para WhatsApp Business API
/// </summary>
public class WhatsAppOptions
{
    public const string SectionName = "WhatsApp";

    /// <summary>
    /// ID del número de teléfono de Meta (Phone Number ID)
    /// </summary>
    public string PhoneNumberId { get; set; } = string.Empty;

    /// <summary>
    /// ID de la cuenta de negocio de Meta (Business Account ID)
    /// </summary>
    public string BusinessAccountId { get; set; } = string.Empty;

    /// <summary>
    /// Token de acceso de Meta (Access Token)
    /// </summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Token de verificación del webhook
    /// </summary>
    public string WebhookVerifyToken { get; set; } = string.Empty;

    /// <summary>
    /// Versión de la API de Meta (ej: v21.0)
    /// </summary>
    public string ApiVersion { get; set; } = "v21.0";

    /// <summary>
    /// URL base de la API de Meta
    /// </summary>
    public string BaseUrl { get; set; } = "https://graph.facebook.com";

    /// <summary>
    /// Código de país por defecto (Colombia: 57)
    /// </summary>
    public string DefaultCountryCode { get; set; } = "57";

    /// <summary>
    /// Configuración de rate limiting
    /// </summary>
    public RateLimitOptions RateLimit { get; set; } = new();

    /// <summary>
    /// Nombres de los templates
    /// </summary>
    public TemplateOptions Templates { get; set; } = new();

    /// <summary>
    /// Comandos reconocidos por el bot
    /// </summary>
    public CommandOptions Commands { get; set; } = new();

    /// <summary>
    /// Construye la URL completa para enviar mensajes
    /// </summary>
    public string GetMessagesUrl() => $"{BaseUrl}/{ApiVersion}/{PhoneNumberId}/messages";

    /// <summary>
    /// Verifica si la configuración está completa
    /// </summary>
    public bool IsConfigured() =>
        !string.IsNullOrEmpty(PhoneNumberId) &&
        !string.IsNullOrEmpty(AccessToken) &&
        !string.IsNullOrEmpty(WebhookVerifyToken);
}

public class RateLimitOptions
{
    /// <summary>
    /// Mensajes por segundo (Meta permite ~80, recomendado: 50)
    /// </summary>
    public int MessagesPerSecond { get; set; } = 50;

    /// <summary>
    /// Máximo de requests concurrentes
    /// </summary>
    public int MaxConcurrentRequests { get; set; } = 10;

    /// <summary>
    /// Delay en segundos entre reintentos
    /// </summary>
    public int RetryDelaySeconds { get; set; } = 2;

    /// <summary>
    /// Máximo de reintentos
    /// </summary>
    public int MaxRetries { get; set; } = 3;
}

public class TemplateOptions : IWhatsAppTemplateOptions
{
    /// <summary>
    /// Nombre del template para recordatorio de evaluación
    /// </summary>
    public string EvaluationReminder { get; set; } = "evaluation_reminder_es";

    /// <summary>
    /// Nombre del template para notificación de cierre de corte
    /// </summary>
    public string CutClosed { get; set; } = "cut_closed_es";
}

public class CommandOptions : IWhatsAppCommandOptions
{
    /// <summary>
    /// Comandos para iniciar evaluación
    /// </summary>
    public string[] Start { get; set; } = new[] { "INICIAR", "1", "EMPEZAR", "SI" };

    /// <summary>
    /// Comandos para cancelar
    /// </summary>
    public string[] Cancel { get; set; } = new[] { "CANCELAR", "SALIR", "PARAR" };

    /// <summary>
    /// Comandos para ayuda
    /// </summary>
    public string[] Help { get; set; } = new[] { "AYUDA", "HELP", "?" };

    /// <summary>
    /// Comandos para siguiente evaluación
    /// </summary>
    public string[] Next { get; set; } = new[] { "SIGUIENTE", "NEXT", "OTRA" };

    /// <summary>
    /// Verifica si un texto es un comando de inicio
    /// </summary>
    public bool IsStartCommand(string text) =>
        Start.Any(cmd => cmd.Equals(text?.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Verifica si un texto es un comando de cancelación
    /// </summary>
    public bool IsCancelCommand(string text) =>
        Cancel.Any(cmd => cmd.Equals(text?.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Verifica si un texto es un comando de ayuda
    /// </summary>
    public bool IsHelpCommand(string text) =>
        Help.Any(cmd => cmd.Equals(text?.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Verifica si un texto es un comando de siguiente
    /// </summary>
    public bool IsNextCommand(string text) =>
        Next.Any(cmd => cmd.Equals(text?.Trim(), StringComparison.OrdinalIgnoreCase));
}
