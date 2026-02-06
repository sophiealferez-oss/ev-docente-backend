using Hangfire.Dashboard;
using System.Net.Http.Headers;
using System.Text;

namespace WebAPI.Filters;

/// <summary>
/// Filtro de autenticación básica para el Dashboard de Hangfire en producción.
/// Requiere las variables de entorno HANGFIRE_DASHBOARD_USER y HANGFIRE_DASHBOARD_PASSWORD
/// </summary>
public class HangfireBasicAuthFilter : IDashboardAuthorizationFilter
{
    private readonly string _username;
    private readonly string _password;

    public HangfireBasicAuthFilter()
    {
        _username = Environment.GetEnvironmentVariable("HANGFIRE_DASHBOARD_USER")
            ?? throw new InvalidOperationException(
                "HANGFIRE_DASHBOARD_USER environment variable must be set for production Hangfire dashboard.");
        _password = Environment.GetEnvironmentVariable("HANGFIRE_DASHBOARD_PASSWORD")
            ?? throw new InvalidOperationException(
                "HANGFIRE_DASHBOARD_PASSWORD environment variable must be set for production Hangfire dashboard.");
    }

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        
        // En desarrollo, permitir sin autenticación
        var env = httpContext.RequestServices.GetService<IWebHostEnvironment>();
        if (env?.IsDevelopment() == true)
        {
            return true;
        }

        var authHeader = httpContext.Request.Headers["Authorization"].ToString();
        
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Basic "))
        {
            SetUnauthorizedResponse(httpContext);
            return false;
        }

        try
        {
            var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
            var decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
            var parts = decodedCredentials.Split(':', 2);
            
            if (parts.Length == 2 && parts[0] == _username && parts[1] == _password)
            {
                return true;
            }
        }
        catch
        {
            // Invalid base64 encoding
        }

        SetUnauthorizedResponse(httpContext);
        return false;
    }

    private static void SetUnauthorizedResponse(HttpContext httpContext)
    {
        httpContext.Response.StatusCode = 401;
        httpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Hangfire Dashboard\"";
    }
}
