using Domain.DomainEvents.Subject;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Subjects.Events;

public class SubjectCreatedEventHandler : INotificationHandler<SubjectCreatedDomainEvent>
{
    private readonly ILogger<SubjectCreatedEventHandler> _logger;

    public SubjectCreatedEventHandler(ILogger<SubjectCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(SubjectCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de asignatura
            _logger.LogInformation("New subject created: ID {SubjectId}, Name: {Name}, Number: {SubjectNumber}, Module: {ModuleId}", 
                notification.Id, 
                notification.Name,
                notification.SubjectNumber,
                notification.ModuleId);

            // Aquí podríamos implementar lógica adicional como:
            // - Configurar preguntas base predeterminadas
            // - Enviar notificación a coordinadores
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("SubjectCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing SubjectCreatedDomainEvent for ID {SubjectId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}