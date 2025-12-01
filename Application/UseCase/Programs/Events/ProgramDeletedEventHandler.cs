using Domain.DomainEvents.Program;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Programs.Events;

public class ProgramDeletedEventHandler : INotificationHandler<ProgramDeletedDomainEvent>
{
    private readonly ILogger<ProgramDeletedEventHandler> _logger;

    public ProgramDeletedEventHandler(ILogger<ProgramDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProgramDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de programa
            _logger.LogInformation("Program deleted: ID {ProgramId}, Name: {Name}", 
                notification.Id, 
                notification.Name);

            // Aquí podríamos implementar lógica adicional como:
            // - Cancelar inscripciones activas
            // - Notificar a estudiantes y profesores afectados
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProgramDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProgramDeletedDomainEvent for ID {ProgramId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}