using Domain.DomainEvents.Subject;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Subjects.Events;

public class SubjectUpdatedEventHandler : INotificationHandler<SubjectUpdatedDomainEvent>
{
    private readonly ILogger<SubjectUpdatedEventHandler> _logger;

    public SubjectUpdatedEventHandler(ILogger<SubjectUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(SubjectUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de asignatura
            _logger.LogInformation("Subject updated: ID {SubjectId}, New Name: {Name}", 
                notification.Id, 
                notification.Name);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en evaluaciones activas
            // - Actualizar información en sistemas relacionados
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("SubjectUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing SubjectUpdatedDomainEvent for ID {SubjectId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}