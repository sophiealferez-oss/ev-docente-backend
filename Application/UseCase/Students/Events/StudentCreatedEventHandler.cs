using Domain.DomainEvents.Student;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Students.Events;

public class StudentCreatedEventHandler : INotificationHandler<StudentCreatedDomainEvent>
{
    private readonly ILogger<StudentCreatedEventHandler> _logger;

    public StudentCreatedEventHandler(ILogger<StudentCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de estudiante
            _logger.LogInformation("New student created: ID {StudentId}, Document: {Document}, Phone: {PhoneNumber}", 
                notification.Id, 
                notification.Document,
                notification.PhoneNumber);

            // Aquí podríamos implementar lógica adicional como:
            // - Enviar mensaje de bienvenida
            // - Inicializar perfil de estudiante
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("StudentCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentCreatedDomainEvent for ID {StudentId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}