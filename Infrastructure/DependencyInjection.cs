using Infrastructure.Services;
using Microsoft.Extensions.Http;
using System.Net;
using Polly;
using Polly.Extensions.Http;
using Npgsql;
using Domain.Entities.Professors;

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

        // Servicios de programación y automatización
        services.AddScoped<IScheduleCalculationService, ScheduleCalculationService>();
        services.AddScoped<IAcademicProgressionService, AcademicProgressionService>();
        services.AddHostedService<EvaluationSchedulerService>();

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
                    // Log retry attempts
                    Console.WriteLine($"Retry {retryCount} after {timespan.TotalSeconds}s");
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
                    // Log cuando el circuito se abre
                    Console.WriteLine($"Circuit breaker opened due to: {outcome.Exception?.Message}");
                },
                onReset: () =>
                {
                    // Log cuando el circuito se cierra
                    Console.WriteLine("Circuit breaker reset - back to normal operation");
                });
    }

    private static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy()
    {
        return Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromMinutes(1.5)); // Timeout de 1.5 minutos para peticiones individuales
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

        return services;
    }
}
