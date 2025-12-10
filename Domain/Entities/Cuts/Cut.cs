using Domain.Entities.ModuleSubjects;
using Domain.Primitives;

namespace Domain.Entities.Cuts;

public sealed class Cut : AggregateRoot<CutId>
{
    public ModuleSubjectId ModuleSubjectId { get; private set; }
    public int CutNumber { get; private set; }
    public int DurationInDays { get; private set; }
    public bool IsDeleted { get; private set; }
    public string Status { get; private set; }
    public bool IsActive => Status == CutStatuses.Active;
    public DateTime? ActiveFrom { get; private set; }
    public DateTime? ActiveUntil { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public DateTime? ActivatedAt { get; private set; }
    public DateTime? FinalizedAt { get; private set; }

    public ModuleSubject ModuleSubject { get; private set; } = null!;

    private Cut() {
        ModuleSubjectId = default!;
        Status = CutStatuses.Pending;
    }

    public Cut(CutId id, ModuleSubjectId moduleSubjectId, int cutNumber, int durationInDays = 7)
    : base(id)
    {
        ModuleSubjectId = moduleSubjectId;
        CutNumber = cutNumber;
        DurationInDays = durationInDays;
        IsDeleted = false;
        Status = CutStatuses.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(int cutNumber, int? durationInDays = null)
    {
        CutNumber = cutNumber;
        if (durationInDays.HasValue)
        {
            DurationInDays = durationInDays.Value;
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate(DateTime? activeFromUtc = null, DateTime? activeUntilUtc = null)
    {
        Status = CutStatuses.Active;
        ActiveFrom = activeFromUtc ?? DateTime.UtcNow;
        ActiveUntil = activeUntilUtc;
        ActivatedAt = DateTime.UtcNow;
        FinalizedAt = null;
    }

    public void FinalizeCut(DateTime? finalizedAtUtc = null)
    {
        Status = CutStatuses.Closed;
        FinalizedAt = finalizedAtUtc ?? DateTime.UtcNow;
        ActiveUntil = FinalizedAt;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}
