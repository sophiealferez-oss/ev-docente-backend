using Application;
using Hangfire;
using Hangfire.Dashboard;
using Hangfire.PostgreSql;
using Infrastructure;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using WebAPI.Filters;
using WebAPI.Json;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// Load environment variables with custom mapping
// ============================================
// OpenAI Configuration
var openAiApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
var openAiModel = Environment.GetEnvironmentVariable("OPENAI_MODEL");
var openAiCacheEnabled = Environment.GetEnvironmentVariable("OPENAI_CACHE_ENABLED");

if (!string.IsNullOrEmpty(openAiApiKey))
    builder.Configuration["OpenAISettings:ApiKey"] = openAiApiKey;
if (!string.IsNullOrEmpty(openAiModel))
    builder.Configuration["OpenAISettings:Model"] = openAiModel;
if (!string.IsNullOrEmpty(openAiCacheEnabled))
    builder.Configuration["OpenAISettings:CacheEnabled"] = openAiCacheEnabled;

// Application Configuration
var databaseAutoMigrate = Environment.GetEnvironmentVariable("DATABASE_AUTO_MIGRATE");
var swaggerEnabled = Environment.GetEnvironmentVariable("SWAGGER_ENABLED");
var useHttpsRedirectionEnv = Environment.GetEnvironmentVariable("USE_HTTPS_REDIRECTION");

if (!string.IsNullOrEmpty(databaseAutoMigrate))
    builder.Configuration["Database:AutoMigrate"] = databaseAutoMigrate;
if (!string.IsNullOrEmpty(swaggerEnabled))
    builder.Configuration["Swagger:Enabled"] = swaggerEnabled;
if (!string.IsNullOrEmpty(useHttpsRedirectionEnv))
    builder.Configuration["UseHttpsRedirection"] = useHttpsRedirectionEnv;

// WhatsApp Configuration
var whatsappPhoneNumberId = Environment.GetEnvironmentVariable("WHATSAPP_PHONE_NUMBER_ID");
var whatsappBusinessAccountId = Environment.GetEnvironmentVariable("WHATSAPP_BUSINESS_ACCOUNT_ID");
var whatsappAccessToken = Environment.GetEnvironmentVariable("WHATSAPP_ACCESS_TOKEN");
var whatsappWebhookVerifyToken = Environment.GetEnvironmentVariable("WHATSAPP_WEBHOOK_VERIFY_TOKEN");

if (!string.IsNullOrEmpty(whatsappPhoneNumberId))
    builder.Configuration["WhatsApp:PhoneNumberId"] = whatsappPhoneNumberId;
if (!string.IsNullOrEmpty(whatsappBusinessAccountId))
    builder.Configuration["WhatsApp:BusinessAccountId"] = whatsappBusinessAccountId;
if (!string.IsNullOrEmpty(whatsappAccessToken))
    builder.Configuration["WhatsApp:AccessToken"] = whatsappAccessToken;
if (!string.IsNullOrEmpty(whatsappWebhookVerifyToken))
    builder.Configuration["WhatsApp:WebhookVerifyToken"] = whatsappWebhookVerifyToken;

// Hangfire Configuration
var hangfireDashboardEnabled = Environment.GetEnvironmentVariable("HANGFIRE_DASHBOARD_ENABLED");
if (!string.IsNullOrEmpty(hangfireDashboardEnabled))
    builder.Configuration["Hangfire:DashboardEnabled"] = hangfireDashboardEnabled;

// Security Configuration - API Key
var apiKey = Environment.GetEnvironmentVariable("API_KEY");
if (!string.IsNullOrEmpty(apiKey))
    builder.Configuration["Security:ApiKey"] = apiKey;

// WhatsApp Webhook Signature Secret (App Secret from Meta)
var whatsappAppSecret = Environment.GetEnvironmentVariable("WHATSAPP_APP_SECRET");
if (!string.IsNullOrEmpty(whatsappAppSecret))
    builder.Configuration["WhatsApp:AppSecret"] = whatsappAppSecret;

// Telegram Configuration
var telegramBotToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN");
var telegramWebhookUrl = Environment.GetEnvironmentVariable("TELEGRAM_WEBHOOK_URL");

if (!string.IsNullOrEmpty(telegramBotToken))
    builder.Configuration["Telegram:BotToken"] = telegramBotToken;
if (!string.IsNullOrEmpty(telegramWebhookUrl))
    builder.Configuration["Telegram:WebhookUrl"] = telegramWebhookUrl;

// CORS Configuration - comma-separated list
var corsAllowedOrigins = Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS");

// Add services to the container.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ============================================
// Hangfire Configuration for Background Jobs
// ============================================
var hangfireConnectionString = Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING") 
    ?? builder.Configuration.GetConnectionString("Database");

if (!string.IsNullOrEmpty(hangfireConnectionString))
{
    builder.Services.AddHangfire(config => config
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UsePostgreSqlStorage(options => options
            .UseNpgsqlConnection(hangfireConnectionString)));

    builder.Services.AddHangfireServer(options =>
    {
        options.WorkerCount = Environment.ProcessorCount * 2; // Ajustar según carga
        options.Queues = new[] { "whatsapp", "default", "low" };
    });
}

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.Converters.Add(new StronglyTypedIdJsonConverterFactory());
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Health checks
builder.Services.AddHealthChecks();

// Rate Limiting configuration
builder.Services.AddRateLimiter(options =>
{
    // Global rate limit: 100 requests per minute per IP
    options.AddFixedWindowLimiter("global", limiterOptions =>
    {
        limiterOptions.PermitLimit = 100;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 10;
    });

    // More restrictive limit for ChatGPT endpoints: 10 requests per minute per IP
    options.AddFixedWindowLimiter("chatgpt", limiterOptions =>
    {
        limiterOptions.PermitLimit = 10;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 2;
    });

    // Response when rate limit is exceeded
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.Headers.RetryAfter = "60";
        
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            error = "Demasiadas solicitudes. Por favor, espere un momento antes de intentar de nuevo.",
            retryAfterSeconds = 60
        }, cancellationToken);
    };

    // Use IP address as the partition key
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 100,
            Window = TimeSpan.FromMinutes(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 10
        });
    });
});

// CORS configuration - supports environment variable CORS_ALLOWED_ORIGINS (comma-separated)
string[] allowedOrigins;
if (!string.IsNullOrEmpty(corsAllowedOrigins))
{
    allowedOrigins = corsAllowedOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
else
{
    allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
        ?? new[] { "http://localhost:5173" };
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedOrigins",
        policy =>
        {
            policy.WithOrigins(allowedOrigins)
                  .WithHeaders("Content-Type", "Authorization", "X-Requested-With", "Accept", "X-Api-Key")
                  .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS");
        });
});

var app = builder.Build();

// Apply migrations automatically in Docker/Production
var autoMigrate = builder.Configuration.GetValue<bool>("Database:AutoMigrate", true);
if (autoMigrate)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<EvaluacionDocenteDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        // Check if using a relational database (not InMemory for tests)
        if (dbContext.Database.IsRelational())
        {
            logger.LogInformation("Applying database migrations...");
            await dbContext.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully.");
        }
        else
        {
            logger.LogInformation("Using non-relational database, ensuring database is created...");
            await dbContext.Database.EnsureCreatedAsync();
            logger.LogInformation("Database created successfully.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        throw;
    }
}

// Configure the HTTP request pipeline.
var enableSwagger = builder.Configuration.GetValue<bool>("Swagger:Enabled", false);
if (app.Environment.IsDevelopment() || enableSwagger)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ============================================
// Hangfire Dashboard (only in Development or with HANGFIRE_DASHBOARD_ENABLED=true)
// ============================================
var enableHangfireDashboard = builder.Configuration.GetValue<bool>("Hangfire:DashboardEnabled", false) 
    || app.Environment.IsDevelopment();
var hangfireDashboardPath = builder.Configuration.GetValue<string>("Hangfire:DashboardPath") ?? "/hangfire";

if (enableHangfireDashboard && !string.IsNullOrEmpty(hangfireConnectionString))
{
    app.UseHangfireDashboard(hangfireDashboardPath, new DashboardOptions
    {
        // En producción, agregar autenticación al dashboard
        Authorization = app.Environment.IsDevelopment() 
            ? Array.Empty<IDashboardAuthorizationFilter>() 
            : new[] { new HangfireBasicAuthFilter() },
        DashboardTitle = "Evaluación Docente - Background Jobs",
        DisplayStorageConnectionString = false
    });
    
    // ============================================
    // Configure recurring jobs for WhatsApp
    // ============================================
    RecurringJob.AddOrUpdate<Infrastructure.BackgroundJobs.ConversationCleanupJob>(
        "cleanup-expired-conversations",
        job => job.ExecuteAsync(CancellationToken.None),
        Cron.Hourly, // Ejecutar cada hora
        new RecurringJobOptions { TimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota") });
}

// Only use HTTPS redirection if not in Docker/container environment
var useHttpsRedirection = builder.Configuration.GetValue<bool>("UseHttpsRedirection", false);
if (useHttpsRedirection)
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowedOrigins");

// WhatsApp webhook signature validation (must be before API key middleware)
app.UseMiddleware<WhatsAppSignatureValidationMiddleware>();

// API Key authentication middleware
app.UseMiddleware<ApiKeyAuthMiddleware>();

// Rate limiting middleware
app.UseRateLimiter();

app.UseAuthorization();

// Health check endpoint
app.MapHealthChecks("/health");

app.MapControllers();

app.Run();

// Make Program class visible for integration tests
public partial class Program { }
