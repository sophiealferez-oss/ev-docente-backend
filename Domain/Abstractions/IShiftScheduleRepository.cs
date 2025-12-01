using Domain.Entities.ShiftSchedules;

namespace Domain.Abstractions;

public interface IShiftScheduleRepository : IRepository<ShiftSchedule, ShiftScheduleId>
{
    Task<ShiftSchedule?> GetById(ShiftScheduleId id);
    Task<IEnumerable<ShiftSchedule>> GetByShiftId(Domain.Entities.Shifts.ShiftId shiftId);
    Task<ShiftSchedule?> GetByShiftIdAndSubjectOrder(
        Domain.Entities.Shifts.ShiftId shiftId,
        int subjectOrder,
        DateOnly scheduledDate);
    Task<IEnumerable<ShiftSchedule>> GetAllActive();
    Task<IEnumerable<ShiftSchedule>> GetOverlappingSchedules(
        Domain.Entities.Shifts.ShiftId shiftId,
        DateOnly scheduledDate,
        TimeOnly startTime,
        TimeOnly endTime,
        ShiftScheduleId? excludeId = null);
    Task<ShiftSchedule?> GetDuplicateTimeSchedule(
        Domain.Entities.Shifts.ShiftId shiftId,
        DateOnly scheduledDate,
        TimeOnly startTime,
        TimeOnly endTime,
        ShiftScheduleId? excludeId = null);
    Task<ShiftSchedule?> GetByShiftIdAndSubjectOrderAndCutId(
        Domain.Entities.Shifts.ShiftId shiftId,
        int subjectOrder,
        Domain.Entities.Cuts.CutId cutId);
}

