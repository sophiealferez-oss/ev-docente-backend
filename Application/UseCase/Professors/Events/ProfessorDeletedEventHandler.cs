using Domain.DomainEvents.Professor;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Professors.Events;

public class ProfessorDeletedEventHandler : INotificationHandler<ProfessorDeletedDomainEvent>
{
    private readonly ILogger<ProfessorDeletedEventHandler> _logger;

    public ProfessorDeletedEventHandler(ILogger<ProfessorDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProfessorDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de profesor
            _logger.LogInformation("Professor deleted: ID {ProfessorId}, Name: {Name}", 
                notification.Id, 
                notification.FullName);

            // Aquí podríamos implementar lógica adicional como:
            // - Cancelar evaluaciones pendientes
            // - Reasignar materias si es necesario
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProfessorDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProfessorDeletedDomainEvent for ID {ProfessorId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}