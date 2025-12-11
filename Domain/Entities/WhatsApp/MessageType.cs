namespace Domain.Entities.WhatsApp;

/// <summary>
/// Tipo de mensaje de WhatsApp
/// </summary>
public enum MessageType
{
    /// <summary>
    /// Mensaje de texto simple
    /// </summary>
    Text,
    
    /// <summary>
    /// Mensaje de template (plantilla aprobada por Meta)
    /// </summary>
    Template,
    
    /// <summary>
    /// Mensaje interactivo (botones, listas)
    /// </summary>
    Interactive,
    
    /// <summary>
    /// Respuesta a botón interactivo
    /// </summary>
    Button,
    
    /// <summary>
    /// Imagen
    /// </summary>
    Image,
    
    /// <summary>
    /// Documento
    /// </summary>
    Document,
    
    /// <summary>
    /// Desconocido o no soportado
    /// </summary>
    Unknown
}
