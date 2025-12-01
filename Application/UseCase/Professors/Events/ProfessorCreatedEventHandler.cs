using Domain.DomainEvents.Professor;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.Professors.Events;

public class ProfessorCreatedEventHandler : INotificationHandler<ProfessorCreatedDomainEvent>
{
    private readonly ILogger<ProfessorCreatedEventHandler> _logger;

    public ProfessorCreatedEventHandler(ILogger<ProfessorCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProfessorCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de creación de profesor
            _logger.LogInformation("New professor created: ID {ProfessorId}, Name: {Name}, Document: {Document}", 
                notification.Id, 
                notification.FullName,
                notification.Document);

            // Aquí podríamos implementar lógica adicional como:
            // - Enviar mensaje de bienvenida
            // - Asociar al turno correspondiente
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProfessorCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProfessorCreatedDomainEvent for ID {ProfessorId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}