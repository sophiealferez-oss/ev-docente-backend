using System.Security.Cryptography;
using System.Text;

namespace WebAPI.Filters;

/// <summary>
/// Middleware que valida la firma X-Hub-Signature-256 de los webhooks de Meta/WhatsApp.
/// Solo se aplica a POST /api/whatsapp/webhook.
/// Si WHATSAPP_APP_SECRET no está configurado, se omite la validación (con warning).
/// </summary>
public class WhatsAppSignatureValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string? _appSecret;
    private readonly ILogger<WhatsAppSignatureValidationMiddleware> _logger;

    public WhatsAppSignatureValidationMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<WhatsAppSignatureValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _appSecret = Environment.GetEnvironmentVariable("WHATSAPP_APP_SECRET")
            ?? configuration["WhatsApp:AppSecret"];

        if (string.IsNullOrEmpty(_appSecret))
        {
            _logger.LogWarning(
                "WHATSAPP_APP_SECRET is not configured. " +
                "Webhook signature validation is DISABLED. " +
                "Set WHATSAPP_APP_SECRET to enable signature verification.");
        }
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var method = context.Request.Method;

        // Solo validar POST al webhook de WhatsApp
        if (!method.Equals("POST", StringComparison.OrdinalIgnoreCase) ||
            !path.Equals("/api/whatsapp/webhook", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Si no hay secret configurado, dejar pasar con warning
        if (string.IsNullOrEmpty(_appSecret))
        {
            await _next(context);
            return;
        }

        // Leer el header de firma
        if (!context.Request.Headers.TryGetValue("X-Hub-Signature-256", out var signatureHeader))
        {
            _logger.LogWarning("WhatsApp webhook POST without X-Hub-Signature-256 header from {IP}",
                context.Connection.RemoteIpAddress);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Missing signature header" });
            return;
        }

        // Leer el body para calcular la firma
        context.Request.EnableBuffering();
        var body = await new StreamReader(context.Request.Body, Encoding.UTF8).ReadToEndAsync();
        context.Request.Body.Position = 0; // Rebobinar para que el controller pueda leerlo

        // Calcular HMAC-SHA256
        var expectedSignature = signatureHeader.ToString();
        var computedSignature = ComputeHmacSha256(body, _appSecret);

        if (!string.Equals(expectedSignature, $"sha256={computedSignature}", StringComparison.Ordinal))
        {
            _logger.LogWarning(
                "Invalid WhatsApp webhook signature from {IP}. Expected: sha256={Expected}, Got: {Got}",
                context.Connection.RemoteIpAddress, computedSignature, expectedSignature);

            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { error = "Invalid signature" });
            return;
        }

        await _next(context);
    }

    private static string ComputeHmacSha256(string payload, string secret)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(keyBytes);
        var hash = hmac.ComputeHash(payloadBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
