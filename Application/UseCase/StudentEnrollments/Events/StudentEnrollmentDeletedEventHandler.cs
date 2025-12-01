using Domain.DomainEvents.StudentEnrollment;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.StudentEnrollments.Events;

public class StudentEnrollmentDeletedEventHandler : INotificationHandler<StudentEnrollmentDeletedDomainEvent>
{
    private readonly ILogger<StudentEnrollmentDeletedEventHandler> _logger;

    public StudentEnrollmentDeletedEventHandler(ILogger<StudentEnrollmentDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentEnrollmentDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de matrícula de estudiante
            _logger.LogInformation("Student enrollment deleted: ID {EnrollmentId}, Student: {StudentId}", 
                notification.Id, 
                notification.StudentId);

            // Aquí podríamos implementar lógica adicional como:
            // - Cancelar sesiones de evaluación relacionadas
            // - Actualizar contadores
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("StudentEnrollmentDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentEnrollmentDeletedDomainEvent for ID {EnrollmentId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}