using System.Text.Json.Serialization;

namespace Infrastructure.Services.WhatsApp.DTOs;

/// <summary>
/// Request para enviar un mensaje de texto simple
/// </summary>
public class SendTextMessageRequest
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = "whatsapp";

    [JsonPropertyName("recipient_type")]
    public string RecipientType { get; set; } = "individual";

    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    [JsonPropertyName("text")]
    public TextContent Text { get; set; } = new();
}

public class TextContent
{
    [JsonPropertyName("preview_url")]
    public bool PreviewUrl { get; set; } = false;

    [JsonPropertyName("body")]
    public string Body { get; set; } = string.Empty;
}

/// <summary>
/// Request para enviar un mensaje de template
/// </summary>
public class SendTemplateMessageRequest
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = "whatsapp";

    [JsonPropertyName("recipient_type")]
    public string RecipientType { get; set; } = "individual";

    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "template";

    [JsonPropertyName("template")]
    public TemplateContent Template { get; set; } = new();
}

public class TemplateContent
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public TemplateLanguage Language { get; set; } = new();

    [JsonPropertyName("components")]
    public List<TemplateComponent>? Components { get; set; }
}

public class TemplateLanguage
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "es";
}

public class TemplateComponent
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("parameters")]
    public List<TemplateParameter>? Parameters { get; set; }
}

public class TemplateParameter
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

/// <summary>
/// Request para enviar un mensaje interactivo con botones
/// </summary>
public class SendInteractiveButtonsRequest
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = "whatsapp";

    [JsonPropertyName("recipient_type")]
    public string RecipientType { get; set; } = "individual";

    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "interactive";

    [JsonPropertyName("interactive")]
    public InteractiveContent Interactive { get; set; } = new();
}

public class InteractiveContent
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "button";

    [JsonPropertyName("header")]
    public InteractiveHeader? Header { get; set; }

    [JsonPropertyName("body")]
    public InteractiveBody Body { get; set; } = new();

    [JsonPropertyName("footer")]
    public InteractiveFooter? Footer { get; set; }

    [JsonPropertyName("action")]
    public InteractiveAction Action { get; set; } = new();
}

public class InteractiveHeader
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

public class InteractiveBody
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}

public class InteractiveFooter
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}

public class InteractiveAction
{
    [JsonPropertyName("buttons")]
    public List<InteractiveButton>? Buttons { get; set; }
}

public class InteractiveButton
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "reply";

    [JsonPropertyName("reply")]
    public InteractiveButtonReply Reply { get; set; } = new();
}

public class InteractiveButtonReply
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
}

/// <summary>
/// Request para marcar un mensaje como leído
/// </summary>
public class MarkAsReadRequest
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = "whatsapp";

    [JsonPropertyName("status")]
    public string Status { get; set; } = "read";

    [JsonPropertyName("message_id")]
    public string MessageId { get; set; } = string.Empty;
}
