using Domain.DomainEvents.ProgramType;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.ProgramTypes.Events;

public class ProgramTypeCreatedEventHandler : INotificationHandler<ProgramTypeCreatedDomainEvent>
{
    private readonly ILogger<ProgramTypeCreatedEventHandler> _logger;

    public ProgramTypeCreatedEventHandler(ILogger<ProgramTypeCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProgramTypeCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de tipo de programa
            _logger.LogInformation("New program type created: ID {ProgramTypeId}, Code: {Code}", 
                notification.Id, 
                notification.Code);

            // Aquí podríamos implementar lógica adicional como:
            // - Enviar notificación a administradores
            // - Configurar parámetros iniciales
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProgramTypeCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProgramTypeCreatedDomainEvent for ID {ProgramTypeId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}