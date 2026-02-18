using System.Text;
using System.Text.Json;
using Domain.Abstractions;
using Domain.DomainErrors;
using ErrorOr;
using Infrastructure.Services.Telegram.DTOs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services.Telegram;

public class TelegramBotService : ITelegramService
{
    private readonly HttpClient _httpClient;
    private readonly TelegramOptions _options;
    private readonly ILogger<TelegramBotService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public TelegramBotService(
        HttpClient httpClient,
        IOptions<TelegramOptions> options,
        ILogger<TelegramBotService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = null,
            WriteIndented = false,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    public async Task<ErrorOr<int>> SendTextMessageAsync(
        long chatId,
        string message,
        CancellationToken cancellationToken = default)
    {
        var request = new SendTelegramTextRequest
        {
            ChatId = chatId,
            Text = message,
            ParseMode = "HTML"
        };

        return await SendRequestAsync<TelegramSentMessage>("sendMessage", request, cancellationToken)
            .ContinueWith(t =>
            {
                var result = t.Result;
                return result.IsError ? result.Errors : (ErrorOr<int>)result.Value.MessageId;
            }, cancellationToken);
    }

    public async Task<ErrorOr<int>> SendInlineKeyboardAsync(
        long chatId,
        string text,
        List<List<(string Text, string CallbackData)>> keyboard,
        CancellationToken cancellationToken = default)
    {
        var request = new SendTelegramInlineKeyboardRequest
        {
            ChatId = chatId,
            Text = text,
            ParseMode = "HTML",
            ReplyMarkup = new InlineKeyboardMarkup
            {
                InlineKeyboard = keyboard.Select(row =>
                    row.Select(btn => new InlineKeyboardButton
                    {
                        Text = btn.Text,
                        CallbackData = btn.CallbackData
                    }).ToList()
                ).ToList()
            }
        };

        return await SendRequestAsync<TelegramSentMessage>("sendMessage", request, cancellationToken)
            .ContinueWith(t =>
            {
                var result = t.Result;
                return result.IsError ? result.Errors : (ErrorOr<int>)result.Value.MessageId;
            }, cancellationToken);
    }

    public async Task<ErrorOr<bool>> AnswerCallbackQueryAsync(
        string callbackQueryId,
        string? text = null,
        CancellationToken cancellationToken = default)
    {
        var request = new AnswerCallbackQueryRequest
        {
            CallbackQueryId = callbackQueryId,
            Text = text
        };

        var result = await SendRequestAsync<bool>("answerCallbackQuery", request, cancellationToken);
        return result.IsError ? result.Errors : result.Value;
    }

    public async Task<ErrorOr<bool>> SetWebhookAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        var request = new SetWebhookRequest
        {
            Url = url,
            AllowedUpdates = new List<string> { "message", "callback_query" }
        };

        var result = await SendRequestAsync<bool>("setWebhook", request, cancellationToken);
        return result.IsError ? result.Errors : result.Value;
    }

    public async Task<ErrorOr<bool>> DeleteWebhookAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await SendRequestAsync<bool>("deleteWebhook", new { }, cancellationToken);
        return result.IsError ? result.Errors : result.Value;
    }

    private async Task<ErrorOr<T>> SendRequestAsync<T>(
        string method, object request, CancellationToken cancellationToken)
    {
        try
        {
            var url = _options.GetApiUrl(method);
            var jsonContent = JsonSerializer.Serialize(request, _jsonOptions);

            _logger.LogInformation("Telegram API call: {Method} - {Url}", method, url);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            var apiResponse = JsonSerializer.Deserialize<TelegramApiResponse<T>>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (apiResponse?.Ok == true && apiResponse.Result != null)
            {
                _logger.LogInformation("Telegram API {Method} success", method);
                return apiResponse.Result;
            }

            var errorMsg = apiResponse?.Description ?? "Error desconocido";
            var errorCode = apiResponse?.ErrorCode?.ToString() ?? "UNKNOWN";

            _logger.LogError("Telegram API error: {Method} - {Code}: {Message}", method, errorCode, errorMsg);
            return Errors.Telegram.ApiErrorWithCode(errorCode, errorMsg);
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("Timeout calling Telegram API: {Method}", method);
            return Errors.Telegram.SendFailedWithDetails("Timeout al conectar con Telegram API");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error calling Telegram API: {Method}", method);
            return Errors.Telegram.SendFailedWithDetails($"Error de red: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calling Telegram API: {Method}", method);
            return Errors.Telegram.SendFailedWithDetails(ex.Message);
        }
    }
}
