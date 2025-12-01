using Domain.DomainEvents.Professor;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Professors.Events;

public class ProfessorUpdatedEventHandler : INotificationHandler<ProfessorUpdatedDomainEvent>
{
    private readonly ILogger<ProfessorUpdatedEventHandler> _logger;

    public ProfessorUpdatedEventHandler(ILogger<ProfessorUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProfessorUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de profesor
            _logger.LogInformation("Professor updated: ID {ProfessorId}, Name: {Name}, Document: {Document}", 
                notification.Id, 
                notification.FullName,
                notification.Document);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en evaluaciones activas
            // - Actualizar información en sistemas externos
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProfessorUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProfessorUpdatedDomainEvent for ID {ProfessorId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}