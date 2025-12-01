using Domain.Abstractions;
using Domain.Common.Querying;
using Domain.Common.Time;
using ErrorOr;
using MediatR;

namespace Application.UseCase.ShiftSchedules.Queries.GetAll;

using Domain.Common.Querying;

public class GetAllShiftSchedulesQueryHandler : IRequestHandler<GetAllShiftSchedulesQuery, ErrorOr<PaginatedList<ShiftScheduleResponse>>>
{
    private readonly IShiftScheduleRepository _shiftScheduleRepository;

    public GetAllShiftSchedulesQueryHandler(IShiftScheduleRepository shiftScheduleRepository)
    {
        _shiftScheduleRepository = shiftScheduleRepository;
    }

    public async Task<ErrorOr<PaginatedList<ShiftScheduleResponse>>> Handle(GetAllShiftSchedulesQuery request, CancellationToken cancellationToken)
    {
        var schedules = await _shiftScheduleRepository.GetAllActive();

        var totalCount = schedules.Count();
        var pagedSchedules = schedules
            .Skip((request.Pagination.Page - 1) * request.Pagination.PageSize)
            .Take(request.Pagination.PageSize)
            .Select(ss =>
            {
                var startLocal = BogotaTimeZoneHelper.ConvertUtcToLocal(ss.ClassStartTime);
                var endLocal = BogotaTimeZoneHelper.ConvertUtcToLocal(ss.ClassEndTime);

                return new ShiftScheduleResponse(
                    ss.Id.Value,
                    ss.ShiftId.Value,
                    ss.Shift?.Name ?? string.Empty,
                    ss.CutId.Value,
                    ss.Cut?.CutNumber ?? 0,
                    ss.SubjectOrder,
                    ss.ScheduledDate,
                    startLocal,
                    endLocal,
                    ss.EvaluationSendMinutesBefore,
                    ss.IsClosed,
                    ss.CreatedAt,
                    ss.ClosedAt);
            })
            .ToList();

        var pagedResult = new PaginatedList<ShiftScheduleResponse>(
            pagedSchedules,
            totalCount,
            request.Pagination.Page,
            request.Pagination.PageSize);

        return pagedResult;
    }
}

