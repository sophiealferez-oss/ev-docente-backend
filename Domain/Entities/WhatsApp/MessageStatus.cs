namespace Domain.Entities.WhatsApp;

/// <summary>
/// Estado del mensaje de WhatsApp según Meta API
/// </summary>
public enum MessageStatus
{
    /// <summary>
    /// Mensaje en cola para enviar
    /// </summary>
    Queued,
    
    /// <summary>
    /// Mensaje enviado al servidor de Meta
    /// </summary>
    Sent,
    
    /// <summary>
    /// Mensaje entregado al dispositivo del usuario
    /// </summary>
    Delivered,
    
    /// <summary>
    /// Mensaje leído por el usuario
    /// </summary>
    Read,
    
    /// <summary>
    /// Error al enviar el mensaje
    /// </summary>
    Failed
}
