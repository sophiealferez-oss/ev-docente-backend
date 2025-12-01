using Application.Abstractions.Messaging;

namespace Application.UseCase.ShiftSchedules.Queries.GetById;

public record GetShiftScheduleByIdQuery(
    Guid Id
) : IQuery<ShiftScheduleResponse>;

public record ShiftScheduleResponse(
    Guid Id,
    Guid ShiftId,
    string ShiftName,
    Guid CutId,
    int CutNumber,
    int SubjectOrder,
    DateOnly ScheduledDate,
    TimeOnly ClassStartTime,
    TimeOnly ClassEndTime,
    int EvaluationSendMinutesBefore,
    bool IsClosed,
    DateTime CreatedAt,
    DateTime? ClosedAt
);

