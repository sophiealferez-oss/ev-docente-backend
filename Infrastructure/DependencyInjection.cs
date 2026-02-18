using Application.Common.Services;
using Infrastructure.Services;
using Infrastructure.Services.WhatsApp;
using Infrastructure.Services.Telegram;
using Microsoft.Extensions.Logging;
using System.Net;
using Polly;
using Polly.Extensions.Http;
using Npgsql;
using Domain.Entities.Professors;
using Domain.Entities.WhatsApp;
using Domain.Entities.Telegram;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ✅ Agregar persistencia (DbContext + repositorios)
        services.AddPersistence(configuration);

        // ✅ Configurar HttpClient con timeout, retry y circuit breaker para OpenAI
        services.AddHttpClient<IOpenAIService, OpenAIService>(client =>
        {
            client.Timeout = TimeSpan.FromMinutes(2); // Aumentar timeout a 2 minutos para llamadas a OpenAI
            client.BaseAddress = new Uri("https://api.openai.com");
            client.DefaultRequestHeaders.Add("User-Agent", "EvaluacionDocente/1.0");
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            MaxConnectionsPerServer = 20, // Limitar conexiones simultáneas por servidor
        })
        .AddPolicyHandler(GetRetryPolicy()) // Retry policy para resiliencia
        .AddPolicyHandler(GetCircuitBreakerPolicy()) // Circuit breaker para estabilidad
        .AddPolicyHandler(GetTimeoutPolicy()); // Timeout policy para manejo específico de tiempos de espera

        services.AddScoped<IOpenAIService, OpenAIService>();

        // Servicio de email
        services.Configure<EmailOptions>(configuration.GetSection("Email"));
        services.AddScoped<IEmailService, EmailService>();

        // Servicios de programación y automatización
        services.AddScoped<IScheduleCalculationService, ScheduleCalculationService>();
        services.AddScoped<IAcademicProgressionService, AcademicProgressionService>();
        services.AddHostedService<EvaluationSchedulerService>();

        // ✅ Configurar WhatsApp Business API
        services.AddWhatsApp(configuration);

        // ✅ Configurar Telegram Bot API
        services.AddTelegram(configuration);

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return Policy
            .HandleResult<HttpResponseMessage>(r =>
                r.StatusCode == HttpStatusCode.TooManyRequests ||
                r.StatusCode == HttpStatusCode.ServiceUnavailable ||
                r.StatusCode == HttpStatusCode.InternalServerError)
            .Or<TaskCanceledException>() // Timeout
            .Or<HttpRequestException>() // Errores de red
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), // Exponential backoff: 2s, 4s, 8s
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.OpenAI");
                    logger.LogWarning("[OpenAI] Retry {RetryCount} after {Delay}s - Status: {Status}",
                        retryCount, timespan.TotalSeconds, outcome.Result?.StatusCode);
                });
    }

    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return Policy
            .HandleResult<HttpResponseMessage>(r =>
                r.StatusCode == HttpStatusCode.TooManyRequests ||
                r.StatusCode == HttpStatusCode.ServiceUnavailable ||
                r.StatusCode == HttpStatusCode.InternalServerError)
            .Or<TaskCanceledException>()
            .Or<HttpRequestException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 3, // Número de fallos permitidos antes de abrir el circuito
                durationOfBreak: TimeSpan.FromMinutes(1), // Abrir el circuito por 1 minuto
                onBreak: (outcome, timespan) =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.OpenAI");
                    logger.LogWarning("[OpenAI] Circuit breaker OPEN - {Reason}",
                        outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString());
                },
                onReset: () =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.OpenAI");
                    logger.LogInformation("[OpenAI] Circuit breaker RESET - back to normal operation");
                });
    }

    private static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy()
    {
        return Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromMinutes(1.5)); // Timeout de 1.5 minutos para peticiones individuales
    }

    /// <summary>
    /// Configura los servicios de WhatsApp Business API
    /// </summary>
    private static IServiceCollection AddWhatsApp(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configurar opciones de WhatsApp desde appsettings.json
        services.Configure<WhatsAppOptions>(configuration.GetSection(WhatsAppOptions.SectionName));

        // Configurar HttpClient para WhatsApp con Polly
        services.AddHttpClient<IWhatsAppService, MetaWhatsAppService>((serviceProvider, client) =>
        {
            var options = configuration.GetSection(WhatsAppOptions.SectionName).Get<WhatsAppOptions>();
            
            client.Timeout = TimeSpan.FromSeconds(30);
            client.BaseAddress = new Uri(options?.BaseUrl ?? "https://graph.facebook.com");
            client.DefaultRequestHeaders.Add("User-Agent", "EvaluacionDocente-WhatsApp/1.0");
            
            // Agregar token de autorización
            if (!string.IsNullOrEmpty(options?.AccessToken))
            {
                client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", options.AccessToken);
                
                // Log para verificar que el token se está configurando
                var logger = serviceProvider.GetService<ILogger<MetaWhatsAppService>>();
                logger?.LogInformation("WhatsApp HttpClient configurado con token (primeros 20 chars): {TokenPrefix}...", 
                    options.AccessToken.Length > 20 ? options.AccessToken[..20] : options.AccessToken);
                logger?.LogInformation("WhatsApp PhoneNumberId: {PhoneNumberId}", options.PhoneNumberId);
            }
            else
            {
                var logger = serviceProvider.GetService<ILogger<MetaWhatsAppService>>();
                logger?.LogWarning("WhatsApp AccessToken está vacío! Verifica las variables de entorno.");
            }
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            MaxConnectionsPerServer = 10,
        })
        .AddPolicyHandler(GetWhatsAppRetryPolicy())
        .AddPolicyHandler(GetWhatsAppCircuitBreakerPolicy());

        services.AddScoped<IWhatsAppService, MetaWhatsAppService>();

        // Registrar opciones de comandos como interfaz
        services.AddSingleton<IWhatsAppCommandOptions>(sp =>
        {
            var options = configuration.GetSection(WhatsAppOptions.SectionName).Get<WhatsAppOptions>();
            return options?.Commands ?? new CommandOptions();
        });

        // Registrar opciones de templates como interfaz
        services.AddSingleton<IWhatsAppTemplateOptions>(sp =>
        {
            var options = configuration.GetSection(WhatsAppOptions.SectionName).Get<WhatsAppOptions>();
            return options?.Templates ?? new TemplateOptions();
        });

        // Registrar el handler de mensajes
        services.AddScoped<IWhatsAppMessageHandler, WhatsAppMessageHandler>();

        return services;
    }

    /// <summary>
    /// Policy de retry específica para WhatsApp (más agresiva que OpenAI)
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetWhatsAppRetryPolicy()
    {
        return Policy
            .HandleResult<HttpResponseMessage>(r =>
                r.StatusCode == HttpStatusCode.TooManyRequests ||
                r.StatusCode == HttpStatusCode.ServiceUnavailable ||
                r.StatusCode == HttpStatusCode.InternalServerError ||
                r.StatusCode == HttpStatusCode.BadGateway ||
                r.StatusCode == HttpStatusCode.GatewayTimeout)
            .Or<TaskCanceledException>()
            .Or<HttpRequestException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)), // 2s, 4s, 8s
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.WhatsApp");
                    logger.LogWarning("[WhatsApp] Retry {RetryCount} after {Delay}s - Status: {Status}",
                        retryCount, timespan.TotalSeconds, outcome.Result?.StatusCode);
                });
    }

    /// <summary>
    /// Circuit breaker específico para WhatsApp
    /// </summary>
    private static IAsyncPolicy<HttpResponseMessage> GetWhatsAppCircuitBreakerPolicy()
    {
        return Policy
            .HandleResult<HttpResponseMessage>(r =>
                r.StatusCode == HttpStatusCode.TooManyRequests ||
                r.StatusCode == HttpStatusCode.ServiceUnavailable ||
                r.StatusCode == HttpStatusCode.InternalServerError)
            .Or<TaskCanceledException>()
            .Or<HttpRequestException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5, // 5 fallos antes de abrir
                durationOfBreak: TimeSpan.FromSeconds(60), // Abrir por 60 segundos
                onBreak: (outcome, timespan) =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.WhatsApp");
                    logger.LogWarning("[WhatsApp] Circuit breaker OPEN - {Reason}",
                        outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString());
                },
                onReset: () =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.WhatsApp");
                    logger.LogInformation("[WhatsApp] Circuit breaker RESET - back to normal");
                },
                onHalfOpen: () =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.WhatsApp");
                    logger.LogInformation("[WhatsApp] Circuit breaker HALF-OPEN - testing...");
                });
    }

    private static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        // Permitir override desde variable de entorno DATABASE_CONNECTION_STRING
        var envConnectionString = Environment.GetEnvironmentVariable("DATABASE_CONNECTION_STRING");
        if (!string.IsNullOrEmpty(envConnectionString))
        {
            connectionString = envConnectionString;
        }

        // Configurar connection pooling en la connection string para mejor escalabilidad
        // Max Pool Size: máximo de conexiones en el pool (ajustar según carga esperada)
        // Min Pool Size: mínimo de conexiones siempre disponibles
        // Command Timeout: timeout para comandos SQL (30 segundos)
        if (!string.IsNullOrEmpty(connectionString))
        {
            var connectionStringBuilder = new Npgsql.NpgsqlConnectionStringBuilder(connectionString)
            {
                MaxPoolSize = 100, // Máximo 100 conexiones en el pool
                MinPoolSize = 10,  // Mínimo 10 conexiones siempre disponibles
                CommandTimeout = 30 // Timeout de 30 segundos para comandos SQL
            };
            connectionString = connectionStringBuilder.ConnectionString;
        }

        services.AddDbContext<EvaluacionDocenteDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                // Habilitar retry automático para errores transitorios de red/conexión
                npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);
                
                // Timeout para comandos SQL
                npgsqlOptions.CommandTimeout(30);
            }));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IProgramTypeRepository, ProgramTypeRepository>();
        services.AddScoped<IProgramRepository, ProgramRepository>();
        services.AddScoped<IPeriodRepository, PeriodRepository>();
        services.AddScoped<IModuleRepository, ModuleRepository>();
        services.AddScoped<ISubjectRepository, SubjectRepository>();
        services.AddScoped<IShiftRepository, ShiftRepository>();
        services.AddScoped<IStudentShiftRepository, StudentShiftRepository>();
        services.AddScoped<IProfessorRepository, ProfessorRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IProfessorSubjectRepository, ProfessorSubjectRepository>();
        services.AddScoped<IModuleSubjectRepository, ModuleSubjectRepository>();
        services.AddScoped<ICutRepository, CutRepository>();
        services.AddScoped<IBaseQuestionRepository, BaseQuestionRepository>();
        services.AddScoped<IStudentEnrollmentRepository, StudentEnrollmentRepository>();
        services.AddScoped<IEvaluationSessionRepository, EvaluationSessionRepository>();
        services.AddScoped<IBaseQuestionAnswerRepository, BaseQuestionAnswerRepository>();
        services.AddScoped<ICustomQuestionRepository, CustomQuestionRepository>();
        services.AddScoped<ICustomQuestionAnswerRepository, CustomQuestionAnswerRepository>();
        services.AddScoped<IAiUsageLogRepository, AiUsageLogRepository>();
        services.AddScoped<IShiftScheduleRepository, ShiftScheduleRepository>();
        services.AddScoped<ICutSummaryRepository, CutSummaryRepository>();
        services.AddScoped<ISubjectSummaryRepository, SubjectSummaryRepository>();
        services.AddScoped<IProfessorShiftRepository, ProfessorShiftRepository>();
        
        // WhatsApp repositories
        services.AddScoped<IWhatsAppMessageRepository, WhatsAppMessageRepository>();
        services.AddScoped<IWhatsAppConversationRepository, WhatsAppConversationRepository>();

        // Telegram repositories
        services.AddScoped<ITelegramMessageRepository, TelegramMessageRepository>();
        services.AddScoped<ITelegramConversationRepository, TelegramConversationRepository>();

        return services;
    }

    /// <summary>
    /// Configura los servicios de Telegram Bot API
    /// </summary>
    private static IServiceCollection AddTelegram(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<TelegramOptions>(configuration.GetSection(TelegramOptions.SectionName));

        services.AddHttpClient<ITelegramService, TelegramBotService>((serviceProvider, client) =>
        {
            var options = configuration.GetSection(TelegramOptions.SectionName).Get<TelegramOptions>();

            client.Timeout = TimeSpan.FromSeconds(30);
            client.BaseAddress = new Uri(options?.BaseUrl ?? "https://api.telegram.org");
            client.DefaultRequestHeaders.Add("User-Agent", "EvaluacionDocente-Telegram/1.0");

            var logger = serviceProvider.GetService<ILogger<TelegramBotService>>();
            if (!string.IsNullOrEmpty(options?.BotToken))
            {
                logger?.LogInformation("Telegram Bot configurado con token (length: {Length})", options.BotToken.Length);
            }
            else
            {
                logger?.LogWarning("Telegram BotToken está vacío! Verifica TELEGRAM_BOT_TOKEN.");
            }
        })
        .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
        {
            MaxConnectionsPerServer = 10,
        })
        .AddPolicyHandler(GetTelegramRetryPolicy())
        .AddPolicyHandler(GetTelegramCircuitBreakerPolicy());

        services.AddScoped<ITelegramService, TelegramBotService>();
        services.AddScoped<ITelegramMessageHandler, TelegramMessageHandler>();

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetTelegramRetryPolicy()
    {
        return Policy
            .HandleResult<HttpResponseMessage>(r =>
                r.StatusCode == HttpStatusCode.TooManyRequests ||
                r.StatusCode == HttpStatusCode.ServiceUnavailable ||
                r.StatusCode == HttpStatusCode.InternalServerError ||
                r.StatusCode == HttpStatusCode.BadGateway ||
                r.StatusCode == HttpStatusCode.GatewayTimeout)
            .Or<TaskCanceledException>()
            .Or<HttpRequestException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.Telegram");
                    logger.LogWarning("[Telegram] Retry {RetryCount} after {Delay}s - Status: {Status}",
                        retryCount, timespan.TotalSeconds, outcome.Result?.StatusCode);
                });
    }

    private static IAsyncPolicy<HttpResponseMessage> GetTelegramCircuitBreakerPolicy()
    {
        return Policy
            .HandleResult<HttpResponseMessage>(r =>
                r.StatusCode == HttpStatusCode.TooManyRequests ||
                r.StatusCode == HttpStatusCode.ServiceUnavailable ||
                r.StatusCode == HttpStatusCode.InternalServerError)
            .Or<TaskCanceledException>()
            .Or<HttpRequestException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(60),
                onBreak: (outcome, timespan) =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.Telegram");
                    logger.LogWarning("[Telegram] Circuit breaker OPEN - {Reason}",
                        outcome.Exception?.Message ?? outcome.Result?.StatusCode.ToString());
                },
                onReset: () =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.Telegram");
                    logger.LogInformation("[Telegram] Circuit breaker RESET - back to normal");
                },
                onHalfOpen: () =>
                {
                    var logger = LoggerFactory.Create(b => b.AddConsole()).CreateLogger("Polly.Telegram");
                    logger.LogInformation("[Telegram] Circuit breaker HALF-OPEN - testing...");
                });
    }
}
