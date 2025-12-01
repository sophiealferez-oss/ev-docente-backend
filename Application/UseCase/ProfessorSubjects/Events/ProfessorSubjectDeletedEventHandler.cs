using Domain.DomainEvents.ProfessorSubject;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.ProfessorSubjects.Events;

public class ProfessorSubjectDeletedEventHandler : INotificationHandler<ProfessorSubjectDeletedDomainEvent>
{
    private readonly ILogger<ProfessorSubjectDeletedEventHandler> _logger;

    public ProfessorSubjectDeletedEventHandler(ILogger<ProfessorSubjectDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProfessorSubjectDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de relación profesor-asignatura
            _logger.LogInformation("Professor-subject relation deleted: ID {RelationId}, Professor: {ProfessorId}, Subject: {SubjectId}", 
                notification.Id, 
                notification.ProfessorId,
                notification.SubjectId);

            // Aquí podríamos implementar lógica adicional como:
            // - Cancelar evaluaciones pendientes
            // - Actualizar carga académica del profesor
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProfessorSubjectDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProfessorSubjectDeletedDomainEvent for ID {RelationId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}