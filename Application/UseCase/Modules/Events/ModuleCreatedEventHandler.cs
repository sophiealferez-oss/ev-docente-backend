using Domain.DomainEvents.Module;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Modules.Events;

public class ModuleCreatedEventHandler : INotificationHandler<ModuleCreatedDomainEvent>
{
    private readonly ILogger<ModuleCreatedEventHandler> _logger;

    public ModuleCreatedEventHandler(ILogger<ModuleCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ModuleCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de módulo
            _logger.LogInformation("New module created: ID {ModuleId}, Number: {ModuleNumber}, Period: {PeriodId}", 
                notification.Id, 
                notification.ModuleNumber,
                notification.PeriodId);

            // Aquí podríamos implementar lógica adicional como:
            // - Configurar asignaturas base predeterminadas
            // - Enviar notificación a coordinadores
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ModuleCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ModuleCreatedDomainEvent for ID {ModuleId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}