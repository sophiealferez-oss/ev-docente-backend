using Domain.Entities.ShiftSchedules;
using Domain.Entities.Shifts;
using Domain.Entities.Cuts;
using Domain.Entities.Periods;
using Domain.Entities.Students;
using Domain.ValueObjects;

namespace Domain.Abstractions;

public interface IScheduleCalculationService
{
    Task<EvaluationScheduleWindow?> CalculateEvaluationDateTime(
        StudentId studentId,
        ShiftId shiftId,
        int subjectOrder,
        Cut cut,
        Period period);

    Task<EvaluationScheduleWindow?> CalculateEvaluationDateTime(
        StudentId studentId,
        ShiftId shiftId,
        int subjectOrder,
        Cut cut,
        Period period,
        DateTime? baseDate);

    DateTime AddBusinessDays(DateTime startDate, int days);
}

