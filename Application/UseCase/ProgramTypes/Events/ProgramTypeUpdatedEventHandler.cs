using Domain.DomainEvents.ProgramType;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.ProgramTypes.Events;

public class ProgramTypeUpdatedEventHandler : INotificationHandler<ProgramTypeUpdatedDomainEvent>
{
    private readonly ILogger<ProgramTypeUpdatedEventHandler> _logger;

    public ProgramTypeUpdatedEventHandler(ILogger<ProgramTypeUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProgramTypeUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            // Registrar métricas de actualización de tipo de programa
            _logger.LogInformation("Program type updated: ID {ProgramTypeId}, Code: {Code}", 
                notification.Id, 
                notification.Code);

            // Aquí podríamos implementar lógica adicional como:
            // - Verificar impacto en programas existentes
            // - Actualizar configuraciones relacionadas
            // - Registrar en sistema de auditoría
            
            stopwatch.Stop();
            _logger.LogInformation("ProgramTypeUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing ProgramTypeUpdatedDomainEvent for ID {ProgramTypeId}", notification.Id);
            return Task.CompletedTask;
        }
    }
}