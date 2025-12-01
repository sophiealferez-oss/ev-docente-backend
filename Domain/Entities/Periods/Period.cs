using Domain.Entities.Programs;
using Domain.Entities.Modules;
using Domain.Primitives;

namespace Domain.Entities.Periods;

public sealed class Period : AggregateRoot<PeriodId>
{
    public ProgramId ProgramId { get; private set; }
    public int PeriodNumber { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Program Program { get; private set; } = null!;
    public ICollection<Module> Modules { get; private set; } = new List<Module>();

    private Period() {
        ProgramId = default!;
    }

    public Period(PeriodId id, ProgramId programId, int periodNumber)
    : base(id)
    {
        ProgramId = programId;
        PeriodNumber = periodNumber;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(int periodNumber)
    {
        PeriodNumber = periodNumber;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}