using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Domain.Abstractions;
using Domain.DomainErrors;
using ErrorOr;
using Infrastructure.Services.WhatsApp.DTOs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services.WhatsApp;

/// <summary>
/// Implementación del servicio de WhatsApp usando Meta Cloud API
/// </summary>
public class MetaWhatsAppService : IWhatsAppService
{
    private readonly HttpClient _httpClient;
    private readonly WhatsAppOptions _options;
    private readonly ILogger<MetaWhatsAppService> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    private static readonly Regex PhoneNumberRegex = new(@"^\d{10,15}$", RegexOptions.Compiled);

    public MetaWhatsAppService(
        HttpClient httpClient,
        IOptions<WhatsAppOptions> options,
        ILogger<MetaWhatsAppService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = null, // Usar los nombres exactos de JsonPropertyName
            WriteIndented = false,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    public async Task<ErrorOr<string>> SendTextMessageAsync(
        string phoneNumber,
        string message,
        CancellationToken cancellationToken = default)
    {
        if (!IsValidPhoneNumber(phoneNumber))
        {
            return Errors.WhatsApp.InvalidPhoneNumberFormat(phoneNumber);
        }

        var normalizedPhone = NormalizePhoneNumber(phoneNumber);
        
        var request = new SendTextMessageRequest
        {
            To = normalizedPhone,
            Text = new TextContent { Body = message }
        };

        return await SendMessageAsync(request, cancellationToken);
    }

    public async Task<ErrorOr<string>> SendTemplateMessageAsync(
        string phoneNumber,
        string templateName,
        Dictionary<string, string>? parameters = null,
        string languageCode = "es",
        CancellationToken cancellationToken = default)
    {
        if (!IsValidPhoneNumber(phoneNumber))
        {
            return Errors.WhatsApp.InvalidPhoneNumberFormat(phoneNumber);
        }

        var normalizedPhone = NormalizePhoneNumber(phoneNumber);
        
        var request = new SendTemplateMessageRequest
        {
            To = normalizedPhone,
            Template = new TemplateContent
            {
                Name = templateName,
                Language = new TemplateLanguage { Code = languageCode },
                Components = BuildTemplateComponents(parameters)
            }
        };

        return await SendMessageAsync(request, cancellationToken);
    }

    public async Task<ErrorOr<string>> SendInteractiveButtonsAsync(
        string phoneNumber,
        string bodyText,
        List<(string Id, string Title)> buttons,
        string? headerText = null,
        string? footerText = null,
        CancellationToken cancellationToken = default)
    {
        if (!IsValidPhoneNumber(phoneNumber))
        {
            return Errors.WhatsApp.InvalidPhoneNumberFormat(phoneNumber);
        }

        if (buttons.Count == 0 || buttons.Count > 3)
        {
            return Error.Validation("WhatsApp.InvalidButtonCount", "Se requieren entre 1 y 3 botones.");
        }

        var normalizedPhone = NormalizePhoneNumber(phoneNumber);
        
        var request = new SendInteractiveButtonsRequest
        {
            To = normalizedPhone,
            Interactive = new InteractiveContent
            {
                Type = "button",
                Header = !string.IsNullOrEmpty(headerText) 
                    ? new InteractiveHeader { Text = headerText } 
                    : null,
                Body = new InteractiveBody { Text = bodyText },
                Footer = !string.IsNullOrEmpty(footerText) 
                    ? new InteractiveFooter { Text = footerText } 
                    : null,
                Action = new InteractiveAction
                {
                    Buttons = buttons.Select(b => new InteractiveButton
                    {
                        Reply = new InteractiveButtonReply
                        {
                            Id = b.Id,
                            Title = b.Title.Length > 20 ? b.Title[..20] : b.Title // Meta limita a 20 chars
                        }
                    }).ToList()
                }
            }
        };

        return await SendMessageAsync(request, cancellationToken);
    }

    public async Task<ErrorOr<Success>> MarkMessageAsReadAsync(
        string messageId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(messageId))
        {
            return Error.Validation("WhatsApp.MessageIdRequired", "El ID del mensaje es requerido.");
        }

        var request = new MarkAsReadRequest { MessageId = messageId };
        
        try
        {
            var url = _options.GetMessagesUrl();
            
            // Crear request con Authorization header explícito
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Content = new StringContent(
                JsonSerializer.Serialize(request, _jsonOptions),
                Encoding.UTF8,
                "application/json");
            httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.AccessToken);

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogDebug("Mensaje {MessageId} marcado como leído", messageId);
                return Result.Success;
            }

            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning(
                "Error al marcar mensaje como leído: {StatusCode} - {Error}",
                response.StatusCode,
                errorContent);

            return Errors.WhatsApp.MetaApiError;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción al marcar mensaje {MessageId} como leído", messageId);
            return Errors.WhatsApp.MetaApiError;
        }
    }

    public bool IsValidPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        var normalized = phoneNumber.Replace(" ", "").Replace("-", "").Replace("+", "");
        return PhoneNumberRegex.IsMatch(normalized);
    }

    public string NormalizePhoneNumber(string phoneNumber)
    {
        var normalized = phoneNumber.Replace(" ", "").Replace("-", "").Replace("+", "");

        // Si tiene 10 dígitos (Colombia sin código), agregar 57
        if (normalized.Length == 10)
        {
            normalized = _options.DefaultCountryCode + normalized;
        }

        return normalized;
    }

    private async Task<ErrorOr<string>> SendMessageAsync<T>(T request, CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            var url = _options.GetMessagesUrl();
            var jsonContent = JsonSerializer.Serialize(request, _jsonOptions);
            
            _logger.LogInformation("Enviando mensaje a Meta API: {Url}", url);
            _logger.LogInformation("Request JSON: {Json}", jsonContent);

            // Crear request con Authorization header explícito
            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            httpRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.AccessToken);

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var result = JsonSerializer.Deserialize<SendMessageResponse>(responseContent, _jsonOptions);
                var messageId = result?.Messages?.FirstOrDefault()?.Id;

                if (!string.IsNullOrEmpty(messageId))
                {
                    _logger.LogInformation("Mensaje enviado exitosamente. ID: {MessageId}", messageId);
                    return messageId;
                }

                _logger.LogWarning("Respuesta exitosa pero sin ID de mensaje: {Response}", responseContent);
                return Errors.WhatsApp.SendFailed;
            }

            // Parsear error de Meta
            var errorResponse = JsonSerializer.Deserialize<MetaErrorResponse>(responseContent, _jsonOptions);
            var errorMessage = errorResponse?.Error?.Message ?? "Error desconocido";
            var errorCode = errorResponse?.Error?.Code.ToString() ?? "UNKNOWN";

            _logger.LogError(
                "Error de Meta API: {StatusCode} - Code: {ErrorCode} - Message: {ErrorMessage}",
                response.StatusCode,
                errorCode,
                errorMessage);

            // Manejar rate limiting
            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                return Errors.WhatsApp.RateLimitExceeded;
            }

            return Errors.WhatsApp.MetaApiErrorWithCode(errorCode, errorMessage);
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("Timeout al enviar mensaje a WhatsApp");
            return Errors.WhatsApp.SendFailedWithDetails("Timeout al conectar con Meta API");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de red al enviar mensaje a WhatsApp");
            return Errors.WhatsApp.SendFailedWithDetails($"Error de red: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Excepción inesperada al enviar mensaje a WhatsApp");
            return Errors.WhatsApp.SendFailedWithDetails(ex.Message);
        }
    }

    private List<TemplateComponent>? BuildTemplateComponents(Dictionary<string, string>? parameters)
    {
        if (parameters == null || parameters.Count == 0)
        {
            _logger.LogWarning("No parameters provided for template");
            return null;
        }

        _logger.LogInformation("Raw parameters received: {Params}", 
            string.Join(", ", parameters.Select(p => $"[{p.Key}]={p.Value}")));

        // Ordenar parámetros por clave numérica para garantizar el orden correcto
        // Meta espera los parámetros en orden: {{1}}, {{2}}, {{3}}, etc.
        var bodyParams = parameters
            .Where(p => !string.IsNullOrEmpty(p.Value)) // Filtrar valores vacíos
            .OrderBy(p => int.TryParse(p.Key, out var num) ? num : int.MaxValue)
            .Select(p => new TemplateParameter { Type = "text", Text = p.Value })
            .ToList();

        if (bodyParams.Count == 0)
        {
            _logger.LogWarning("All parameters were empty or null");
            return null;
        }

        _logger.LogInformation("Template parameters built ({Count}): {Params}", 
            bodyParams.Count,
            string.Join(", ", bodyParams.Select((p, i) => $"[{i+1}]={p.Text}")));

        return new List<TemplateComponent>
        {
            new TemplateComponent
            {
                Type = "body",
                Parameters = bodyParams
            }
        };
    }
}
