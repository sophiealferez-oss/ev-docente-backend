using Application.Abstractions.Messaging;

namespace Application.UseCase.ShiftSchedules.Commands.Update;

public record UpdateShiftScheduleCommand(
    Guid Id,
    Guid? CutId,
    int SubjectOrder,
    DateOnly ScheduledDate,
    TimeOnly ClassStartTime,
    TimeOnly ClassEndTime,
    int EvaluationSendMinutesBefore
) : ICommand<Success>;

