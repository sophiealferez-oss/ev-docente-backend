using Domain.DomainEvents.Program;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Programs.Events;

public class ProgramCreatedEventHandler : INotificationHandler<ProgramCreatedDomainEvent>
{
    private readonly ILogger<ProgramCreatedEventHandler> _logger;

    public ProgramCreatedEventHandler(ILogger<ProgramCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProgramCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de programa
            _logger.LogInformation("New program created: ID {ProgramId}, Name: {Name}", 
                notification.Id, 
                notification.Name);

            // Aquí podríamos implementar lógica adicional como:
            // - Configurar estructura base del programa (periodos, módulos)
            // - Enviar notificación a coordinadores
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProgramCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProgramCreatedDomainEvent for ID {ProgramId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}