using Domain.Common.Time;
using Domain.Entities.Cuts;
using Domain.Entities.Shifts;
using Domain.Primitives;
using Domain.ValueObjects;

namespace Domain.Entities.ShiftSchedules;

public sealed class ShiftSchedule : AggregateRoot<ShiftScheduleId>
{
    public ShiftId ShiftId { get; private set; }
    public CutId CutId { get; private set; }
    public int SubjectOrder { get; private set; }
    public DateOnly ScheduledDate { get; private set; }
    public TimeOnly ClassStartTime { get; private set; }
    public TimeOnly ClassEndTime { get; private set; }
    public int EvaluationSendMinutesBefore { get; private set; }
    public bool IsDeleted { get; private set; }
    public bool IsClosed { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    public Shift Shift { get; private set; } = null!;
    public Cut Cut { get; private set; } = null!;

    private ShiftSchedule()
    {
        ShiftId = default!;
        CutId = default!;
    }

    public ShiftSchedule(
        ShiftScheduleId id,
        ShiftId shiftId,
        CutId cutId,
        int subjectOrder,
        DateOnly scheduledDate,
        TimeOnly classStartTime,
        TimeOnly classEndTime,
        int evaluationSendMinutesBefore = 10)
        : base(id)
    {
        if (subjectOrder < 1 || subjectOrder > 2)
        {
            throw new ArgumentException("SubjectOrder debe ser 1 o 2, ya que cada módulo tiene exactamente 2 materias.", nameof(subjectOrder));
        }

        if (evaluationSendMinutesBefore < 5 || evaluationSendMinutesBefore > 10)
        {
            throw new ArgumentException("EvaluationSendMinutesBefore debe estar entre 5 y 10 minutos.", nameof(evaluationSendMinutesBefore));
        }

        ShiftId = shiftId;
        CutId = cutId;
        SubjectOrder = subjectOrder;
        ScheduledDate = scheduledDate;
        ClassStartTime = classStartTime;
        ClassEndTime = classEndTime;
        EvaluationSendMinutesBefore = evaluationSendMinutesBefore;
        IsDeleted = false;
        IsClosed = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(
        DateOnly scheduledDate,
        int subjectOrder,
        TimeOnly classStartTime,
        TimeOnly classEndTime,
        int evaluationSendMinutesBefore,
        CutId? cutId = null)
    {
        if (subjectOrder < 1 || subjectOrder > 2)
        {
            throw new ArgumentException("SubjectOrder debe ser 1 o 2, ya que cada módulo tiene exactamente 2 materias.", nameof(subjectOrder));
        }

        if (evaluationSendMinutesBefore < 5 || evaluationSendMinutesBefore > 10)
        {
            throw new ArgumentException("EvaluationSendMinutesBefore debe estar entre 5 y 10 minutos.", nameof(evaluationSendMinutesBefore));
        }

        SubjectOrder = subjectOrder;
        ScheduledDate = scheduledDate;
        ClassStartTime = classStartTime;
        ClassEndTime = classEndTime;
        EvaluationSendMinutesBefore = evaluationSendMinutesBefore;
        if (cutId is not null)
        {
            CutId = cutId;
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    public void Close()
    {
        if (IsClosed)
        {
            return;
        }

        IsClosed = true;
        ClosedAt = DateTime.UtcNow;
    }

    public EvaluationScheduleWindow CalculateEvaluationWindow(DateTime? baseDateLocal = null)
    {
        var effectiveDate = baseDateLocal?.Date ?? ScheduledDate.ToDateTime(TimeOnly.MinValue);
        var referenceDate = DateTime.SpecifyKind(effectiveDate, DateTimeKind.Unspecified);

        var classStartLocal = BogotaTimeZoneHelper.ConvertUtcToLocal(ClassStartTime);
        var classEndLocal = BogotaTimeZoneHelper.ConvertUtcToLocal(ClassEndTime);

        var evaluationStartLocal = referenceDate.Add(
            classStartLocal
                .AddMinutes(-EvaluationSendMinutesBefore)
                .ToTimeSpan());

        var evaluationEndLocal = referenceDate.Add(classEndLocal.ToTimeSpan());

        var startUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(evaluationStartLocal);
        var endUtc = BogotaTimeZoneHelper.ConvertLocalToUtc(evaluationEndLocal);

        if (endUtc <= startUtc)
        {
            endUtc = startUtc.AddHours(1);
        }

        // Usar CreateUnsafe ya que la validación de endUtc > startUtc ya se hizo arriba
        return EvaluationScheduleWindow.CreateUnsafe(startUtc, endUtc);
    }
}

