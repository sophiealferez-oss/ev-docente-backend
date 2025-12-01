using Domain.DomainEvents.Program;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Programs.Events;

public class ProgramUpdatedEventHandler : INotificationHandler<ProgramUpdatedDomainEvent>
{
    private readonly ILogger<ProgramUpdatedEventHandler> _logger;

    public ProgramUpdatedEventHandler(ILogger<ProgramUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProgramUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de programa
            _logger.LogInformation("Program updated: ID {ProgramId}, Name: {Name}", 
                notification.Id, 
                notification.Name);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en estudiantes inscritos
            // - Actualizar información en sistemas relacionados
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProgramUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProgramUpdatedDomainEvent for ID {ProgramId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}