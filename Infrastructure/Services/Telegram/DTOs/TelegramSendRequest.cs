using System.Text.Json.Serialization;

namespace Infrastructure.Services.Telegram.DTOs;

public class SendTelegramTextRequest
{
    [JsonPropertyName("chat_id")]
    public long ChatId { get; set; }

    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("parse_mode")]
    public string? ParseMode { get; set; } = "HTML";
}

public class SendTelegramInlineKeyboardRequest
{
    [JsonPropertyName("chat_id")]
    public long ChatId { get; set; }

    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("parse_mode")]
    public string? ParseMode { get; set; } = "HTML";

    [JsonPropertyName("reply_markup")]
    public InlineKeyboardMarkup ReplyMarkup { get; set; } = new();
}

public class InlineKeyboardMarkup
{
    [JsonPropertyName("inline_keyboard")]
    public List<List<InlineKeyboardButton>> InlineKeyboard { get; set; } = new();
}

public class InlineKeyboardButton
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("callback_data")]
    public string CallbackData { get; set; } = string.Empty;
}

public class SetWebhookRequest
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("allowed_updates")]
    public List<string>? AllowedUpdates { get; set; } = new() { "message", "callback_query" };
}

public class AnswerCallbackQueryRequest
{
    [JsonPropertyName("callback_query_id")]
    public string CallbackQueryId { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}
