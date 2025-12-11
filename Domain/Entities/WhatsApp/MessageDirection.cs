namespace Domain.Entities.WhatsApp;

/// <summary>
/// Dirección del mensaje de WhatsApp
/// </summary>
public enum MessageDirection
{
    /// <summary>
    /// Mensaje entrante (del usuario al bot)
    /// </summary>
    Inbound,
    
    /// <summary>
    /// Mensaje saliente (del bot al usuario)
    /// </summary>
    Outbound
}
