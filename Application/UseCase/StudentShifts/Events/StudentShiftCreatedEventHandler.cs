using Domain.DomainEvents.StudentShift;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Diagnostics;

namespace Application.UseCase.StudentShifts.Events;

public class StudentShiftCreatedEventHandler : INotificationHandler<StudentShiftCreatedDomainEvent>
{
    private readonly ILogger<StudentShiftCreatedEventHandler> _logger;

    public StudentShiftCreatedEventHandler(ILogger<StudentShiftCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(StudentShiftCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            _logger.LogInformation("New student shift created: ID {StudentShiftId}, Student: {StudentId}, Shift: {ShiftId}", 
                notification.StudentShiftId.Value, 
                notification.StudentId,
                notification.ShiftId);
            
            stopwatch.Stop();
            _logger.LogInformation("StudentShiftCreatedEventHandler completed in {ElapsedMilliseconds}ms", stopwatch.ElapsedMilliseconds);
            
            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "Error processing StudentShiftCreatedDomainEvent for ID {StudentShiftId}", notification.StudentShiftId.Value);
            return Task.CompletedTask;
        }
    }
}

