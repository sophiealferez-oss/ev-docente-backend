using Domain.DomainEvents.ProgramType;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.ProgramTypes.Events;

public class ProgramTypeDeletedEventHandler : INotificationHandler<ProgramTypeDeletedDomainEvent>
{
    private readonly ILogger<ProgramTypeDeletedEventHandler> _logger;

    public ProgramTypeDeletedEventHandler(ILogger<ProgramTypeDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProgramTypeDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de eliminación de tipo de programa
            _logger.LogInformation("Program type deleted: ID {ProgramTypeId}, Code: {Code}", 
                notification.Id, 
                notification.Code);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar programas asociados
            // - Notificar sobre impacto en estructura académica
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProgramTypeDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProgramTypeDeletedDomainEvent for ID {ProgramTypeId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}