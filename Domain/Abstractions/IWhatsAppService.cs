using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;

namespace Domain.Abstractions;

/// <summary>
/// Servicio para enviar mensajes a través de WhatsApp Business API (Meta Cloud API)
/// </summary>
public interface IWhatsAppService
{
    /// <summary>
    /// Envía un mensaje de texto simple
    /// </summary>
    /// <param name="phoneNumber">Número de teléfono del destinatario (formato internacional)</param>
    /// <param name="message">Contenido del mensaje</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>ID del mensaje en Meta (wamid) o error</returns>
    Task<ErrorOr<string>> SendTextMessageAsync(
        string phoneNumber, 
        string message, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Envía un mensaje de template (plantilla aprobada por Meta)
    /// </summary>
    /// <param name="phoneNumber">Número de teléfono del destinatario</param>
    /// <param name="templateName">Nombre del template</param>
    /// <param name="parameters">Parámetros del template</param>
    /// <param name="languageCode">Código de idioma (default: es)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>ID del mensaje en Meta (wamid) o error</returns>
    Task<ErrorOr<string>> SendTemplateMessageAsync(
        string phoneNumber, 
        string templateName, 
        Dictionary<string, string>? parameters = null,
        string languageCode = "es",
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Envía un mensaje interactivo con botones
    /// </summary>
    /// <param name="phoneNumber">Número de teléfono del destinatario</param>
    /// <param name="bodyText">Texto del cuerpo del mensaje</param>
    /// <param name="buttons">Lista de botones (máximo 3)</param>
    /// <param name="headerText">Texto del encabezado (opcional)</param>
    /// <param name="footerText">Texto del pie (opcional)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>ID del mensaje en Meta (wamid) o error</returns>
    Task<ErrorOr<string>> SendInteractiveButtonsAsync(
        string phoneNumber,
        string bodyText,
        List<(string Id, string Title)> buttons,
        string? headerText = null,
        string? footerText = null,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Marca un mensaje como leído
    /// </summary>
    /// <param name="messageId">ID del mensaje de Meta (wamid)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Success o error</returns>
    Task<ErrorOr<Success>> MarkMessageAsReadAsync(
        string messageId, 
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Verifica si un número de teléfono es válido para WhatsApp
    /// </summary>
    /// <param name="phoneNumber">Número de teléfono a validar</param>
    /// <returns>True si el formato es válido</returns>
    bool IsValidPhoneNumber(string phoneNumber);
    
    /// <summary>
    /// Normaliza un número de teléfono al formato internacional requerido por Meta
    /// </summary>
    /// <param name="phoneNumber">Número de teléfono a normalizar</param>
    /// <returns>Número normalizado (sin + y con código de país)</returns>
    string NormalizePhoneNumber(string phoneNumber);
}
