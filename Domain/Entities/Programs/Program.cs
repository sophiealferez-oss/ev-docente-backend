using Domain.Entities.ProgramTypes;
using Domain.Entities.Periods;
using Domain.Primitives;

namespace Domain.Entities.Programs;

public sealed class Program : AggregateRoot<ProgramId>
{
    public ProgramTypeId ProgramTypeId { get; private set; }
    public string Name { get; private set; }
    public int TotalPeriods { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public ProgramType ProgramType { get; private set; } = null!;
    public ICollection<Period> Periods { get; private set; } = new List<Period>();

    private Program() {
        ProgramTypeId = default!;
        Name = default!;
    }

    public Program(ProgramId id, ProgramTypeId programTypeId, string name, int totalPeriods)
    : base(id)
    {
        ProgramTypeId = programTypeId;
        Name = name;
        TotalPeriods = totalPeriods;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(ProgramTypeId programTypeId, string name, int totalPeriods)
    {
        ProgramTypeId = programTypeId;
        Name = name;
        TotalPeriods = totalPeriods;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}