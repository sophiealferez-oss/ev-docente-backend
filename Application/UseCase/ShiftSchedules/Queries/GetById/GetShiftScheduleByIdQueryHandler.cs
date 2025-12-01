using Domain.Abstractions;
using Domain.Common.Time;
using Domain.Entities.ShiftSchedules;
using ErrorOr;
using MediatR;

namespace Application.UseCase.ShiftSchedules.Queries.GetById;

public class GetShiftScheduleByIdQueryHandler : IRequestHandler<GetShiftScheduleByIdQuery, ErrorOr<ShiftScheduleResponse>>
{
    private readonly IShiftScheduleRepository _shiftScheduleRepository;

    public GetShiftScheduleByIdQueryHandler(IShiftScheduleRepository shiftScheduleRepository)
    {
        _shiftScheduleRepository = shiftScheduleRepository;
    }

    public async Task<ErrorOr<ShiftScheduleResponse>> Handle(GetShiftScheduleByIdQuery request, CancellationToken cancellationToken)
    {
        var shiftSchedule = await _shiftScheduleRepository.GetById(new ShiftScheduleId(request.Id));

        if (shiftSchedule == null || shiftSchedule.IsDeleted)
        {
            return Error.NotFound("ShiftSchedule.NotFound", "Horario no encontrado.");
        }

        var startLocal = BogotaTimeZoneHelper.ConvertUtcToLocal(shiftSchedule.ClassStartTime);
        var endLocal = BogotaTimeZoneHelper.ConvertUtcToLocal(shiftSchedule.ClassEndTime);

        return new ShiftScheduleResponse(
            shiftSchedule.Id.Value,
            shiftSchedule.ShiftId.Value,
            shiftSchedule.Shift?.Name ?? string.Empty,
            shiftSchedule.CutId.Value,
            shiftSchedule.Cut?.CutNumber ?? 0,
            shiftSchedule.SubjectOrder,
            shiftSchedule.ScheduledDate,
            startLocal,
            endLocal,
            shiftSchedule.EvaluationSendMinutesBefore,
            shiftSchedule.IsClosed,
            shiftSchedule.CreatedAt,
            shiftSchedule.ClosedAt
        );
    }
}

