namespace WebAPI.Filters;

/// <summary>
/// Filtro de autenticación por API Key.
/// Requiere la variable de entorno API_KEY.
/// Los endpoints de WhatsApp webhook y health se excluyen de la autenticación.
/// </summary>
public class ApiKeyAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _apiKey;
    private readonly ILogger<ApiKeyAuthMiddleware> _logger;
    private const string ApiKeyHeaderName = "X-Api-Key";

    private static readonly HashSet<string> ExcludedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health",
        "/api/whatsapp/webhook",
        "/api/telegram/webhook",
    };

    public ApiKeyAuthMiddleware(
        RequestDelegate next,
        IConfiguration configuration,
        ILogger<ApiKeyAuthMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _apiKey = Environment.GetEnvironmentVariable("API_KEY")
            ?? configuration["Security:ApiKey"]
            ?? throw new InvalidOperationException(
                "API_KEY environment variable or Security:ApiKey configuration is required. " +
                "Set API_KEY environment variable to secure the API.");
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Excluir rutas que no requieren autenticación
        if (IsExcludedPath(path))
        {
            await _next(context);
            return;
        }

        // Permitir Swagger en desarrollo
        if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Permitir Hangfire (tiene su propia autenticación)
        if (path.StartsWith("/hangfire", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var providedKey))
        {
            _logger.LogWarning("API request without API key from {IP} to {Path}",
                context.Connection.RemoteIpAddress, path);

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "API Key is required",
                status = 401,
                detail = $"Provide a valid API key in the '{ApiKeyHeaderName}' header."
            });
            return;
        }

        if (!string.Equals(providedKey, _apiKey, StringComparison.Ordinal))
        {
            _logger.LogWarning("Invalid API key attempt from {IP} to {Path}",
                context.Connection.RemoteIpAddress, path);

            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                title = "Invalid API Key",
                status = 403
            });
            return;
        }

        await _next(context);
    }

    private static bool IsExcludedPath(string path)
    {
        foreach (var excluded in ExcludedPaths)
        {
            if (path.Equals(excluded, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }
}
