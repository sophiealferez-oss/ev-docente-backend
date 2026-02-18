namespace Domain.Abstractions;

public interface ITelegramService
{
    Task<ErrorOr<int>> SendTextMessageAsync(
        long chatId,
        string message,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<int>> SendInlineKeyboardAsync(
        long chatId,
        string text,
        List<List<(string Text, string CallbackData)>> keyboard,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<bool>> AnswerCallbackQueryAsync(
        string callbackQueryId,
        string? text = null,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<bool>> SetWebhookAsync(
        string url,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<bool>> DeleteWebhookAsync(
        CancellationToken cancellationToken = default);
}
