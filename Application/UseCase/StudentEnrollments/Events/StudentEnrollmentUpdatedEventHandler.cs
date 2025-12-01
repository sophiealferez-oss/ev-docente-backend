using Domain.DomainEvents.StudentEnrollment;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.StudentEnrollments.Events;

public class StudentEnrollmentUpdatedEventHandler : INotificationHandler<StudentEnrollmentUpdatedDomainEvent>
{
    private readonly ILogger<StudentEnrollmentUpdatedEventHandler> _logger;

    public StudentEnrollmentUpdatedEventHandler(ILogger<StudentEnrollmentUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentEnrollmentUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de matrícula de estudiante
            _logger.LogInformation("Student enrollment updated: ID {EnrollmentId}, Student: {StudentId}, Status: {IsActive}", 
                notification.Id, 
                notification.StudentId,
                notification.IsActive);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en sesiones de evaluación
            // - Actualizar estado en sistemas relacionados
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("StudentEnrollmentUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentEnrollmentUpdatedDomainEvent for ID {EnrollmentId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}