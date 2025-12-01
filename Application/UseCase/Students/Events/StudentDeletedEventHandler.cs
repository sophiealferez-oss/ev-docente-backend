using Domain.DomainEvents.Student;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Students.Events;

public class StudentDeletedEventHandler : INotificationHandler<StudentDeletedDomainEvent>
{
    private readonly ILogger<StudentDeletedEventHandler> _logger;

    public StudentDeletedEventHandler(ILogger<StudentDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de estudiante
            _logger.LogInformation("Student deleted: ID {StudentId}", 
                notification.Id);

            // Aquí podríamos implementar lógica adicional como:
            // - Cancelar sesiones de evaluación pendientes
            // - Limpiar respuestas asociadas
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("StudentDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentDeletedDomainEvent for ID {StudentId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}