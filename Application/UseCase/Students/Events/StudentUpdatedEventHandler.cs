using Domain.DomainEvents.Student;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Students.Events;

public class StudentUpdatedEventHandler : INotificationHandler<StudentUpdatedDomainEvent>
{
    private readonly ILogger<StudentUpdatedEventHandler> _logger;

    public StudentUpdatedEventHandler(ILogger<StudentUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de estudiante
            _logger.LogInformation("Student updated: ID {StudentId}, Document: {Document}, Phone: {PhoneNumber}", 
                notification.Id, 
                notification.Document,
                notification.PhoneNumber);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar si el cambio de datos afecta sesiones activas
            // - Actualizar información en sistemas externos
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("StudentUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentUpdatedDomainEvent for ID {StudentId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}