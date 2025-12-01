using Domain.DomainEvents.ProfessorSubject;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.ProfessorSubjects.Events;

public class ProfessorSubjectCreatedEventHandler : INotificationHandler<ProfessorSubjectCreatedDomainEvent>
{
    private readonly ILogger<ProfessorSubjectCreatedEventHandler> _logger;

    public ProfessorSubjectCreatedEventHandler(ILogger<ProfessorSubjectCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProfessorSubjectCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de relación profesor-asignatura
            _logger.LogInformation("New professor-subject relation created: ID {RelationId}, Professor: {ProfessorId}, Subject: {SubjectId}", 
                notification.Id, 
                notification.ProfessorId,
                notification.SubjectId);

            // Aquí podríamos implementar lógica adicional como:
            // - Enviar notificación al profesor
            // - Actualizar carga académica del profesor
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProfessorSubjectCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProfessorSubjectCreatedDomainEvent for ID {RelationId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}