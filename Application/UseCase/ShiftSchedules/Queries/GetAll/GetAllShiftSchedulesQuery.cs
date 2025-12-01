using Application.Abstractions.Messaging;
using Domain.Common.Querying;

namespace Application.UseCase.ShiftSchedules.Queries.GetAll;

public record GetAllShiftSchedulesQuery(
    PaginationParameters Pagination
) : IQuery<PaginatedList<ShiftScheduleResponse>>;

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

