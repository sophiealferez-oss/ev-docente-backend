using Domain.DomainEvents.Subject;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Subjects.Events;

public class SubjectDeletedEventHandler : INotificationHandler<SubjectDeletedDomainEvent>
{
    private readonly ILogger<SubjectDeletedEventHandler> _logger;

    public SubjectDeletedEventHandler(ILogger<SubjectDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(SubjectDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de asignatura
            _logger.LogInformation("Subject deleted: ID {SubjectId}, Name: {Name}", 
                notification.Id, 
                notification.Name);

            // Aquí podríamos implementar lógica adicional como:
            // - Cancelar evaluaciones pendientes
            // - Eliminar relaciones con profesores y estudiantes
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("SubjectDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing SubjectDeletedDomainEvent for ID {SubjectId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}