using System.Text.Json.Serialization;

namespace Infrastructure.Services.WhatsApp.DTOs;

/// <summary>
/// Respuesta de Meta al enviar un mensaje
/// </summary>
public class SendMessageResponse
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = string.Empty;

    [JsonPropertyName("contacts")]
    public List<ResponseContact>? Contacts { get; set; }

    [JsonPropertyName("messages")]
    public List<ResponseMessage>? Messages { get; set; }
}

public class ResponseContact
{
    [JsonPropertyName("input")]
    public string Input { get; set; } = string.Empty;

    [JsonPropertyName("wa_id")]
    public string WaId { get; set; } = string.Empty;
}

public class ResponseMessage
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("message_status")]
    public string? MessageStatus { get; set; }
}

/// <summary>
/// Respuesta de error de Meta API
/// </summary>
public class MetaErrorResponse
{
    [JsonPropertyName("error")]
    public MetaError? Error { get; set; }
}

public class MetaError
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("error_subcode")]
    public int? ErrorSubcode { get; set; }

    [JsonPropertyName("error_data")]
    public MetaErrorData? ErrorData { get; set; }

    [JsonPropertyName("fbtrace_id")]
    public string? FbTraceId { get; set; }
}

public class MetaErrorData
{
    [JsonPropertyName("messaging_product")]
    public string? MessagingProduct { get; set; }

    [JsonPropertyName("details")]
    public string? Details { get; set; }
}
