namespace Infrastructure.Services.Telegram;

public class TelegramOptions
{
    public const string SectionName = "Telegram";

    public string BotToken { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.telegram.org";
    public string? WebhookUrl { get; set; }

    public string GetApiUrl(string method) => $"{BaseUrl}/bot{BotToken}/{method}";

    public bool IsConfigured() => !string.IsNullOrEmpty(BotToken);
}
