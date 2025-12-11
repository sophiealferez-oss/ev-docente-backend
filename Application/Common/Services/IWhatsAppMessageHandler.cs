using Domain.Entities.Students;
using Domain.Entities.WhatsApp;

namespace Application.Common.Services;

/// <summary>
/// Servicio para manejar el flujo de conversación de WhatsApp
/// </summary>
public interface IWhatsAppMessageHandler
{
    /// <summary>
    /// Procesa un mensaje entrante y determina la respuesta apropiada
    /// </summary>
    /// <param name="conversation">Estado actual de la conversación</param>
    /// <param name="student">Estudiante asociado</param>
    /// <param name="messageContent">Contenido del mensaje</param>
    /// <param name="messageType">Tipo de mensaje</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Mensaje de respuesta a enviar al usuario</returns>
    Task<ErrorOr<string>> HandleIncomingMessageAsync(
        WhatsAppConversation conversation,
        Student student,
        string messageContent,
        MessageType messageType,
        CancellationToken cancellationToken = default);
}
