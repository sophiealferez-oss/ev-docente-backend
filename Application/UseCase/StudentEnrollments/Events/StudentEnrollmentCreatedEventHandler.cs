using Domain.DomainEvents.StudentEnrollment;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.StudentEnrollments.Events;

public class StudentEnrollmentCreatedEventHandler : INotificationHandler<StudentEnrollmentCreatedDomainEvent>
{
    private readonly ILogger<StudentEnrollmentCreatedEventHandler> _logger;

    public StudentEnrollmentCreatedEventHandler(ILogger<StudentEnrollmentCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentEnrollmentCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de matrícula de estudiante
            _logger.LogInformation("New student enrollment created: ID {EnrollmentId}, Student: {StudentId}, Subject: {SubjectId}", 
                notification.Id, 
                notification.StudentId,
                notification.SubjectId);

            // Aquí podríamos implementar lógica adicional como:
            // - Enviar confirmación al estudiante
            // - Actualizar contador de estudiantes en la asignatura
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("StudentEnrollmentCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentEnrollmentCreatedDomainEvent for ID {EnrollmentId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}