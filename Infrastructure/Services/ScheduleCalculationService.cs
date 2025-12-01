using Domain.Abstractions;
using Domain.Common.Time;
using Domain.Entities.ShiftSchedules;
using Domain.Entities.Shifts;
using Domain.Entities.Cuts;
using Domain.Entities.Periods;
using Domain.Entities.Students;
using Domain.ValueObjects;

namespace Infrastructure.Services;

public class ScheduleCalculationService : IScheduleCalculationService
{
    private readonly IShiftScheduleRepository _shiftScheduleRepository;

    public ScheduleCalculationService(IShiftScheduleRepository shiftScheduleRepository)
    {
        _shiftScheduleRepository = shiftScheduleRepository;
    }

    public async Task<EvaluationScheduleWindow?> CalculateEvaluationDateTime(
        StudentId studentId,
        ShiftId shiftId,
        int subjectOrder,
        Cut cut,
        Period period)
    {
        return await CalculateEvaluationDateTime(studentId, shiftId, subjectOrder, cut, period, null);
    }

    public async Task<EvaluationScheduleWindow?> CalculateEvaluationDateTime(
        StudentId studentId,
        ShiftId shiftId,
        int subjectOrder,
        Cut cut,
        Period period,
        DateTime? baseDate)
    {
        DateTime targetDate;

        if (baseDate.HasValue)
        {
            var baseLocalDate = ToBogotaDate(baseDate.Value);
            targetDate = AddBusinessDays(baseLocalDate, 7);
        }
        else
        {
            int baseDayOffset = (cut.CutNumber - 1) * 7;
            var periodStartLocalDate = ToBogotaDate(period.CreatedAt);
            targetDate = AddBusinessDays(periodStartLocalDate, baseDayOffset);
        }

        var scheduledDate = DateOnly.FromDateTime(targetDate);

        // Obtener el horario configurado para la jornada, orden y fecha calculada
        var shiftSchedule = await _shiftScheduleRepository.GetByShiftIdAndSubjectOrder(shiftId, subjectOrder, scheduledDate);

        if (shiftSchedule == null)
        {
            return null; // No hay horario configurado
        }

        var evaluationWindow = shiftSchedule.CalculateEvaluationWindow(targetDate);

        return evaluationWindow;
    }

    public DateTime AddBusinessDays(DateTime startDate, int days)
    {
        if (days == 0) return startDate;

        var localStartDate = startDate.Kind == DateTimeKind.Utc
            ? BogotaTimeZoneHelper.ConvertUtcToLocal(startDate).Date
            : startDate.Date;

        DateTime currentDate = DateTime.SpecifyKind(localStartDate, DateTimeKind.Unspecified);
        int daysAdded = 0;

        while (daysAdded < days)
        {
            currentDate = currentDate.AddDays(1);

            // Saltar sábados (DayOfWeek.Saturday = 6) y domingos (DayOfWeek.Sunday = 0)
            if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
            {
                daysAdded++;
            }
        }

        return currentDate;
    }

    private static DateTime ToBogotaDate(DateTime dateTime)
    {
        DateTime utcDateTime = dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,
            DateTimeKind.Local => dateTime.ToUniversalTime(),
            _ => BogotaTimeZoneHelper.EnsureUtc(dateTime)
        };

        var localDate = BogotaTimeZoneHelper.ConvertUtcToLocal(utcDateTime).Date;
        return DateTime.SpecifyKind(localDate, DateTimeKind.Unspecified);
    }
}

