using Application.Abstractions.Messaging;

namespace Application.UseCase.ShiftSchedules.Commands.Create;

public record CreateShiftScheduleCommand(
    Guid ShiftId,
    Guid? CutId,
    int SubjectOrder,
    DateOnly ScheduledDate,
    TimeOnly ClassStartTime,
    TimeOnly ClassEndTime,
    int EvaluationSendMinutesBefore = 30
) : ICommand<Guid>;

