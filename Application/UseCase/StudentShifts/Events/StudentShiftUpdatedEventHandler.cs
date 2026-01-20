using Domain.DomainEvents.StudentShift;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.StudentShifts.Events;

public class StudentShiftUpdatedEventHandler : INotificationHandler<StudentShiftUpdatedDomainEvent>
{
    private readonly ILogger<StudentShiftUpdatedEventHandler> _logger;

    public StudentShiftUpdatedEventHandler(ILogger<StudentShiftUpdatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentShiftUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            _logger.LogInformation("Student shift updated: ID {StudentShiftId}, Student: {StudentId}, Shift: {ShiftId}", 
                notification.StudentShiftId.Value, 
                notification.StudentId,
                notification.ShiftId);
            
            stopwatch.Stop();
            _logger.LogInformation("StudentShiftUpdatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentShiftUpdatedDomainEvent for ID {StudentShiftId}", notification.StudentShiftId.Value);
            return Task.CompletedTask;
        }
    }
}

