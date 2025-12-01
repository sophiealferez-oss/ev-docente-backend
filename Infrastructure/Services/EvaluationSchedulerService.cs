using Domain.Abstractions;
using Domain.Entities.EvaluationSessions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static Domain.Entities.EvaluationSessions.EvaluationSessionStatus;

namespace Infrastructure.Services;

public class EvaluationSchedulerService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<EvaluationSchedulerService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1); // Verificar cada minuto

    public EvaluationSchedulerService(
        IServiceProvider serviceProvider,
        ILogger<EvaluationSchedulerService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("EvaluationSchedulerService started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessScheduledEvaluations(stoppingToken);
                await Task.Delay(_checkInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("EvaluationSchedulerService is stopping");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in EvaluationSchedulerService");
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken); // Esperar antes de reintentar
            }
        }

        _logger.LogInformation("EvaluationSchedulerService stopped");
    }

    private async Task ProcessScheduledEvaluations(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var evaluationSessionRepository = scope.ServiceProvider.GetRequiredService<IEvaluationSessionRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        // Obtener todas las sesiones programadas que están pendientes
        var now = DateTime.UtcNow;
        var scheduledSessions = await evaluationSessionRepository.GetScheduledSessions(now.AddMinutes(-5)); // Incluir un margen de 5 minutos

        foreach (var session in scheduledSessions)
        {
            if (session.ScheduledDateTime.HasValue &&
                session.ScheduledDateTime.Value <= now &&
                session.Status == Scheduled)
            {
                // Cambiar automáticamente el estado de SCHEDULED a IN_PROGRESS cuando llega la fecha programada
                session.MarkAsInProgress();
                _logger.LogInformation(
                    "Evaluation session {SessionId} changed from SCHEDULED to IN_PROGRESS. Scheduled: {ScheduledDateTime}",
                    session.Id.Value,
                    session.ScheduledDateTime.Value);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

