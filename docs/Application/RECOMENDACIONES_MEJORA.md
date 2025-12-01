# Recomendaciones de Mejora para el Microservicio de Evaluación Docente

## Índice
1. [Resumen Ejecutivo](#resumen-ejecutivo)
2. [Problemas Críticos Identificados](#problemas-críticos-identificados)
3. [Recomendaciones por Capa](#recomendaciones-por-capa)
4. [Implementación de Mejoras](#implementación-de-mejoras)
5. [Validación de Cambios](#validación-de-cambios)

## Resumen Ejecutivo

El microservicio actual presenta problemas de rendimiento, escalabilidad y seguridad que requieren correcciones inmediatas para soportar la carga prevista de 3000 usuarios concurrentes. Este documento proporciona una guía detallada para implementar las mejoras necesarias.

## Problemas Críticos Identificados

### 1. Arquitectura y Diseño
- `GetNextEvaluationStepQueryHandler` tiene 420 líneas y viola el principio de responsabilidad única
- Clase `AIPersona` con 477 líneas y alta complejidad
- Falta de abstracciones comunes para operaciones repetitivas
- Mal manejo de concurrencia y sin protección contra operaciones duplicadas

### 2. Rendimiento y Escalabilidad
- Llamadas síncronas a OpenAI sin resiliencia
- Sin mecanismos de cache
- Sin configuración adecuada de connection pooling
- Falta de rate limiting

### 3. Seguridad
- Ausencia de autenticación y autorización
- Sin protección contra ataques de fuerza bruta
- Datos sensibles expuestos sin encriptación

### 4. Observabilidad
- Sin logging estructurado
- Ausencia de monitoreo de rendimiento
- No se rastrean adecuadamente los errores

## Recomendaciones por Capa

### Capa de Aplicación

#### 1. Refactorización de GetNextEvaluationStepQueryHandler

El archivo `Application/UseCase/Evaluations/GetNextEvaluationStep/GetNextEvaluationStepQueryHandler.cs` requiere una división funcional:

**Problema:** La clase tiene 420 líneas y maneja múltiples responsabilidades.

**Solución:** Dividir en servicios especializados:

```csharp
// Nuevo servicio para manejar la lógica de preguntas base
public interface IBaseQuestionEvaluationService
{
    Task<ErrorOr<EvaluationStepResponse>> HandleBaseQuestionAsync(BaseQuestionAnswer lastBaseAnswer, EvaluationSession session, int cutNumber, CancellationToken cancellationToken);
    Task<ErrorOr<EvaluationStepResponse>> GetFirstBaseQuestion(int cutNumber, CancellationToken cancellationToken);
    Task<ErrorOr<EvaluationStepResponse>> GetNextUnansweredBaseQuestion(EvaluationSessionId sessionId, int cutNumber, CancellationToken cancellationToken);
}

// Nuevo servicio para manejar la lógica de preguntas custom
public interface ICustomQuestionEvaluationService
{
    Task<ErrorOr<EvaluationStepResponse>> HandleCustomQuestionAsync(CustomQuestionAnswer lastCustomAnswer, int cutNumber, CancellationToken cancellationToken);
    Task<ErrorOr<EvaluationStepResponse>> GetNextUnansweredCustomQuestion(BaseQuestionAnswer baseAnswer, EvaluationSession session, CancellationToken cancellationToken);
}

// Nuevo servicio para generación de resúmenes
public interface IEvaluationSummaryService
{
    Task GenerateAndSaveSummary(EvaluationSessionId sessionId, CancellationToken cancellationToken);
}
```

#### 2. Abstracciones Comunes

Crear servicios base para operaciones CRUD comunes:

```csharp
// Servicio base para operaciones CRUD
public interface IBaseService<T, TId>
{
    Task<ErrorOr<T>> GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    Task<ErrorOr<IEnumerable<T>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ErrorOr<TId>> CreateAsync(T entity, CancellationToken cancellationToken = default);
    Task<ErrorOr<TId>> UpdateAsync(TId id, T entity, CancellationToken cancellationToken = default);
    Task<ErrorOr<TId>> DeleteAsync(TId id, CancellationToken cancellationToken = default);
}
```

#### 3. Validación de Concurrencia

Agregar control de concurrencia optimista en entidades críticas:

```csharp
// En las entidades de dominio
public class BaseQuestionAnswer : AggregateRoot<BaseQuestionAnswerId>
{
    // ... propiedades existentes ...
    public int ConcurrencyToken { get; private set; } // Añadir propiedad para control de concurrencia
    
    public void UpdateScore(decimal score)
    {
        // Validar que no haya otra operación concurrente
        // ...
    }
}
```

### Capa de Dominio

#### 1. Validaciones de Negocio

Agregar validaciones de negocio más robustas:

```csharp
// En la entidad BaseQuestionAnswer
public class BaseQuestionAnswer : AggregateRoot<BaseQuestionAnswerId>
{
    private decimal? _score;
    private string _studentAnswer;

    public decimal? Score 
    { 
        get => _score; 
        private set
        {
            if (value.HasValue && (value < 1 || value > 5))
                throw new ArgumentException("El score debe estar entre 1 y 5");
            _score = value;
        }
    }

    public string StudentAnswer 
    { 
        get => _studentAnswer; 
        private set
        {
            if (!string.IsNullOrEmpty(value) && value.Length > 1000)
                throw new ArgumentException("La respuesta del estudiante no puede exceder los 1000 caracteres");
            _studentAnswer = value;
        }
    }

    public static ErrorOr<BaseQuestionAnswer> Create(
        BaseQuestionAnswerId id,
        EvaluationSessionId evaluationSessionId,
        BaseQuestionId baseQuestionId,
        decimal? score,
        string studentAnswer)
    {
        var errors = new List<Error>();

        if (score.HasValue && (score < 1 || score > 5))
            errors.Add(Errors.BaseQuestionAnswer.InvalidScore);

        if (!string.IsNullOrEmpty(studentAnswer) && studentAnswer.Length > 1000)
            errors.Add(Errors.BaseQuestionAnswer.AnswerTooLong);

        if (errors.Any())
            return errors;

        var baseQuestionAnswer = new BaseQuestionAnswer(id, evaluationSessionId, baseQuestionId, score, studentAnswer);
        return baseQuestionAnswer;
    }
}
```

#### 2. Value Objects

Crear Value Objects para mejorar la calidad del código:

```csharp
public class Score : ValueObject
{
    public decimal Value { get; }

    public static ErrorOr<Score> Create(decimal value)
    {
        if (value < 1 || value > 5)
            return Errors.BaseQuestionAnswer.InvalidScore;

        return new Score(value);
    }

    private Score(decimal value)
    {
        Value = value;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}

public class StudentAnswerText : ValueObject
{
    public string Value { get; }

    public static ErrorOr<StudentAnswerText> Create(string value)
    {
        if (string.IsNullOrEmpty(value))
            return new StudentAnswerText(string.Empty);

        if (value.Length > 1000)
            return Errors.BaseQuestionAnswer.AnswerTooLong;

        return new StudentAnswerText(value);
    }

    private StudentAnswerText(string value)
    {
        Value = value ?? string.Empty;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
```

### Capa de Infraestructura

#### 1. Implementar Resiliencia para OpenAI

Modificar `Infrastructure/Services/OpenAIService.cs` para incluir resiliencia:

```csharp
public sealed class OpenAIService : IOpenAIService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenAIService> _logger;
    private readonly IServiceProvider _serviceProvider; // Para guardar logs de IA

    public OpenAIService(HttpClient httpClient, ILogger<OpenAIService> logger, IServiceProvider serviceProvider)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _httpClient.Timeout = TimeSpan.FromSeconds(30); // Añadir timeout
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public async Task<string> AnalyzeScoreAndGenerateQuestion(
        decimal score,
        string baseQuestionStatement,
        EvaluationSessionId evaluationSessionId,
        CustomQuestionId? customQuestionId,
        string? studentAnswer,
        List<string>? previousQuestions)
    {
        // Implementar retry con backoff exponencial
        var retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    _logger.LogWarning($"Reintento {retryCount} para AnalyzeScoreAndGenerateQuestion después de {timespan} segundos");
                });

        var circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .CircuitBreakerAsync(
                durationOfBreak: TimeSpan.FromMinutes(1),
                onBreak: (outcome, breakDelay) =>
                {
                    _logger.LogError("Circuit breaker abierto - no se intentará más hasta que se restablezca");
                },
                onReset: () => _logger.LogInformation("Circuit breaker ha sido restablecido"));

        return await retryPolicy.WrapAsync(circuitBreakerPolicy).ExecuteAsync(async () =>
        {
            try
            {
                // Lógica original aquí
                var response = await CallOpenAIApiAsync(/* parámetros */);
                
                // Guardar log de uso de IA
                await SaveAiUsageLog(evaluationSessionId, customQuestionId, "ScoreAnalysis", 
                    /* input tokens */, /* output tokens */, response.Model);
                
                return response.Content;
            }
            catch (TaskCanceledException) when (_httpClient.Timeout != null)
            {
                _logger.LogError("Tiempo de espera agotado para AnalyzeScoreAndGenerateQuestion");
                throw new TimeoutException("La llamada a OpenAI excedió el tiempo de espera.");
            }
        });
    }

    private async Task SaveAiUsageLog(EvaluationSessionId evaluationSessionId, CustomQuestionId? customQuestionId, 
        string taskType, int inputTokens, int outputTokens, string modelUsed)
    {
        using var scope = _serviceProvider.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var aiUsageLogRepository = scope.ServiceProvider.GetRequiredService<IAiUsageLogRepository>();
        
        var log = new AiUsageLog(
            new AiUsageLogId(Guid.NewGuid()),
            evaluationSessionId,
            customQuestionId,
            DateTime.UtcNow,
            taskType,
            modelUsed,
            inputTokens,
            outputTokens,
            0, // CacheReadTokens
            0, // CacheWriteTokens
            inputTokens + outputTokens // TotalTokens
        );
        
        aiUsageLogRepository.Add(log);
        await unitOfWork.SaveChangesAsync();
    }
}
```

#### 2. Refactorizar AIPersona

Dividir la clase `Infrastructure/Services/AIPersona.cs` en servicios más pequeños:

```csharp
// Servicio para análisis de scores
public interface IScoreAnalysisService
{
    Task<string> AnalyzeScoreAsync(decimal score, string baseQuestionStatement, string? studentAnswer);
}

// Servicio para generación de preguntas
public interface IQuestionGenerationService
{
    Task<string> GenerateCustomQuestionAsync(decimal score, string baseQuestionStatement, 
        List<string>? previousQuestions, string? studentAnswer);
}

// Servicio para análisis de justificaciones
public interface IJustificationAnalysisService
{
    Task<string> AnalyzeJustificationAsync(string justification);
}

// Servicio para generación de resúmenes
public interface ISummaryGenerationService
{
    Task<string> GenerateSummaryAsync(List<string> baseAnswers, List<string> customAnswers);
}
```

#### 3. Configuración de Connection Pooling

Actualizar `Infrastructure/DependencyInjection.cs`:

```csharp
public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("Database");

    services.AddDbContext<EvaluacionDocenteDbContext>(options =>
    {
        options.UseNpgsql(connectionString, npgsqlOptions =>
        {
            npgsqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
            npgsqlOptions.CommandTimeout(30); // 30 segundos de timeout para comandos
        });
    }, ServiceLifetime.Scoped);

    // Configurar pooling de conexiones
    services.AddDbContextPool<EvaluacionDocenteDbContext>(options =>
    {
        options.UseNpgsql(connectionString, npgsqlOptions =>
        {
            npgsqlOptions.MaxPoolSize(100); // Tamaño máximo del pool
            npgsqlOptions.MinPoolSize(10);  // Tamaño mínimo del pool
            npgsqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
            npgsqlOptions.CommandTimeout(30);
        });
    });

    // Configurar HttpClient con resiliencia
    services.AddHttpClient<IOpenAIService, OpenAIService>(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(30);
        client.BaseAddress = new Uri("https://api.openai.com/");
    })
    .AddPolicyHandler(GetRetryPolicy())
    .AddPolicyHandler(GetCircuitBreakerPolicy());

    return services;
}

private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .WaitAndRetryAsync(
            retryCount: 3,
            sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
}

private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
{
    return HttpPolicyExtensions
        .HandleTransientHttpError()
        .CircuitBreakerAsync(
            durationOfBreak: TimeSpan.FromMinutes(1),
            onBreak: (outcome, duration) => 
            {
                Console.WriteLine($"Circuit breaker abierto por {duration} segundos");
            },
            onReset: () => 
            {
                Console.WriteLine("Circuit breaker cerrado, llamadas normales");
            });
}
```

### Capa de Presentación (WebAPI)

#### 1. Implementar Autenticación y Autorización

Actualizar `WebAPI/Program.cs`:

```csharp
// Añadir servicios de autenticación
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
        
    // Políticas específicas
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("StudentOnly", policy => policy.RequireClaim("Role", "Student"));
});
```

#### 2. Implementar Rate Limiting

Añadir rate limiting a `WebAPI/Program.cs`:

```csharp
// Añadir rate limiting
builder.Services.AddRateLimiter(_ => _
    .AddFixedWindowLimiter(policyName: "fixed", options =>
    {
        options.Window = TimeSpan.FromMinutes(1);
        options.PermitLimit = 20; // 20 solicitudes por minuto por cliente
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        options.QueueLimit = 2;
    }));
```

#### 3. Mejorar el Manejo de Errores

Crear un middleware de manejo de errores global:

```csharp
// Nuevo archivo: WebAPI/Middleware/ErrorHandlingMiddleware.cs
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocurrió un error no manejado: {Path}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            TimeoutException => StatusCodes.Status408RequestTimeout,
            _ => StatusCodes.Status500InternalServerError
        };

        var response = new
        {
            error = new
            {
                message = exception.Message,
                type = exception.GetType().Name,
                timestamp = DateTime.UtcNow
            }
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
```

## Implementación de Mejoras

### Paso 1: Mejoras en la Capa de Aplicación

1. Crear los servicios especializados para dividir la lógica de `GetNextEvaluationStepQueryHandler`
2. Implementar las interfaces base para operaciones comunes
3. Agregar control de concurrencia a las entidades

### Paso 2: Mejoras en la Capa de Dominio

1. Implementar Value Objects para conceptos comunes
2. Añadir validaciones de negocio más robustas
3. Mejorar los métodos de creación con validación de errores

### Paso 3: Mejoras en la Capa de Infraestructura

1. Implementar resiliencia en el servicio de OpenAI
2. Dividir la clase AIPersona en servicios especializados
3. Configurar adecuadamente el connection pooling

### Paso 4: Mejoras en la Capa de Presentación

1. Implementar autenticación y autorización
2. Añadir rate limiting
3. Crear middleware de manejo de errores

## Validación de Cambios

### Pruebas Unitarias
- Asegurar que todas las pruebas unitarias pasen después de las modificaciones
- Añadir pruebas para las nuevas funcionalidades de resiliencia
- Verificar que los controles de concurrencia funcionen correctamente

### Pruebas de Integración
- Probar la funcionalidad completa del flujo de evaluación
- Verificar que las políticas de resiliencia funcionen correctamente
- Validar que la autorización funcione como se espera

### Pruebas de Carga
- Ejecutar pruebas de carga para verificar que el sistema soporte 3000 usuarios concurrentes
- Verificar que las métricas de rendimiento estén dentro de los límites aceptables
- Asegurar que no haya memory leaks ni problemas de concurrencia

### Validación de Seguridad
- Verificar que todos los endpoints requieran autenticación donde sea necesario
- Validar que las políticas de autorización se apliquen correctamente
- Probar que el rate limiting funciona como se espera

## Conclusión

La implementación de estas mejoras abordará los problemas críticos de rendimiento, escalabilidad y seguridad del sistema actual. La división de responsabilidades, la implementación de patrones de resiliencia y la mejora de la seguridad proporcionarán una base más sólida para el soporte de la carga prevista de usuarios concurrentes.