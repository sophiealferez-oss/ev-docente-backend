using Domain.Entities.ShiftSchedules;
using Domain.Entities.Shifts;
using Infrastructure.Persistence.Repositories.Common;
using Domain.Specifications;
using Domain.Extensions;
using System.Linq.Expressions;

namespace Infrastructure.Persistence.Repositories;

public class ShiftScheduleRepository : Repository<ShiftSchedule, ShiftScheduleId>, IShiftScheduleRepository
{
    public ShiftScheduleRepository(EvaluacionDocenteDbContext context) : base(context)
    {
    }

    public async Task<ShiftSchedule?> GetById(ShiftScheduleId id)
    {
        var spec = new BaseSpecification<ShiftSchedule>(ss => ss.Id == id && !ss.IsDeleted);
        spec.AddInclude(ss => ss.Shift);
        spec.AddInclude(ss => ss.Cut);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<IEnumerable<ShiftSchedule>> GetByShiftId(ShiftId shiftId)
    {
        var spec = new BaseSpecification<ShiftSchedule>(ss => ss.ShiftId == shiftId && !ss.IsDeleted);
        spec.AddInclude(ss => ss.Shift);
        spec.AddInclude(ss => ss.Cut);
        spec.AddOrderBy(ss => ss.SubjectOrder);
        return await FindAsync(spec);
    }

    public async Task<ShiftSchedule?> GetByShiftIdAndSubjectOrder(ShiftId shiftId, int subjectOrder, DateOnly scheduledDate)
    {
        var spec = new BaseSpecification<ShiftSchedule>(ss =>
            ss.ShiftId == shiftId &&
            ss.SubjectOrder == subjectOrder &&
            ss.ScheduledDate == scheduledDate &&
            !ss.IsDeleted);
        spec.AddInclude(ss => ss.Shift);
        spec.AddInclude(ss => ss.Cut);
        return await FirstOrDefaultAsync(spec);
    }

    public async Task<IEnumerable<ShiftSchedule>> GetAllActive()
    {
        var spec = new BaseSpecification<ShiftSchedule>(ss => !ss.IsDeleted);
        spec.AddInclude(ss => ss.Shift);
        spec.AddInclude(ss => ss.Cut);
        spec.AddOrderBy(ss => ss.ShiftId);
        return await FindAsync(spec);
    }

    public async Task<IEnumerable<ShiftSchedule>> GetOverlappingSchedules(ShiftId shiftId, DateOnly scheduledDate, TimeOnly startTime, TimeOnly endTime, ShiftScheduleId? excludeId = null)
    {
        Expression<Func<ShiftSchedule, bool>> predicate = ss =>
            ss.ShiftId == shiftId &&
            ss.ScheduledDate == scheduledDate &&
            !ss.IsDeleted &&
            (
                (ss.ClassStartTime <= startTime && ss.ClassEndTime > startTime) ||
                (ss.ClassStartTime < endTime && ss.ClassEndTime >= endTime) ||
                (ss.ClassStartTime >= startTime && ss.ClassEndTime <= endTime)
            );

        if (excludeId is { } idToExclude)
        {
            predicate = predicate.And(ss => ss.Id != idToExclude);
        }

        var spec = new BaseSpecification<ShiftSchedule>(predicate);
        spec.AddInclude(ss => ss.Shift);
        spec.AddInclude(ss => ss.Cut);
        spec.AddOrderBy(ss => ss.SubjectOrder);

        return await FindAsync(spec);
    }

    public async Task<ShiftSchedule?> GetDuplicateTimeSchedule(ShiftId shiftId, DateOnly scheduledDate, TimeOnly startTime, TimeOnly endTime, ShiftScheduleId? excludeId = null)
    {
        Expression<Func<ShiftSchedule, bool>> predicate = ss =>
            ss.ShiftId == shiftId &&
            ss.ScheduledDate == scheduledDate &&
            !ss.IsDeleted &&
            ss.ClassStartTime == startTime &&
            ss.ClassEndTime == endTime;

        if (excludeId is { } idToExclude)
        {
            predicate = predicate.And(ss => ss.Id != idToExclude);
        }

        var spec = new BaseSpecification<ShiftSchedule>(predicate);
        spec.AddInclude(ss => ss.Shift);
        spec.AddInclude(ss => ss.Cut);

        return await FirstOrDefaultAsync(spec);
    }

    public async Task<ShiftSchedule?> GetByShiftIdAndSubjectOrderAndCutId(ShiftId shiftId, int subjectOrder, Domain.Entities.Cuts.CutId cutId)
    {
        var spec = new BaseSpecification<ShiftSchedule>(ss =>
            ss.ShiftId == shiftId &&
            ss.SubjectOrder == subjectOrder &&
            ss.CutId == cutId &&
            !ss.IsDeleted);
        spec.AddInclude(ss => ss.Shift);
        spec.AddInclude(ss => ss.Cut);
        return await FirstOrDefaultAsync(spec);
    }
}

