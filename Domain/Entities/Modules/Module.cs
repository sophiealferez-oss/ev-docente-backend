using Domain.Entities.Periods;
using Domain.Entities.Subjects;
using Domain.Primitives;

namespace Domain.Entities.Modules;

public sealed class Module : AggregateRoot<ModuleId>
{
    public PeriodId PeriodId { get; private set; }
    public int ModuleNumber { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Period Period { get; private set; } = null!;
    public ICollection<Subject> Subjects { get; private set; } = new List<Subject>();

    private Module() {
        PeriodId = default!;
    }

    public Module(ModuleId id, PeriodId periodId, int moduleNumber)
    : base(id)
    {
        PeriodId = periodId;
        ModuleNumber = moduleNumber;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(int moduleNumber)
    {
        ModuleNumber = moduleNumber;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}