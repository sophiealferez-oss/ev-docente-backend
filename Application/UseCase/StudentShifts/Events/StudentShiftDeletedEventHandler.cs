using Domain.DomainEvents.StudentShift;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.StudentShifts.Events;

public class StudentShiftDeletedEventHandler : INotificationHandler<StudentShiftDeletedDomainEvent>
{
    private readonly ILogger<StudentShiftDeletedEventHandler> _logger;

    public StudentShiftDeletedEventHandler(ILogger<StudentShiftDeletedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentShiftDeletedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            _logger.LogInformation("Student shift deleted: ID {StudentShiftId}", notification.StudentShiftId.Value);
            
            stopwatch.Stop();
            _logger.LogInformation("StudentShiftDeletedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentShiftDeletedDomainEvent for ID {StudentShiftId}", notification.StudentShiftId.Value);
            return Task.CompletedTask;
        }
    }
}

