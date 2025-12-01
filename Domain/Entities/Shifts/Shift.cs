using Domain.Primitives;

namespace Domain.Entities.Shifts;

public sealed class Shift : AggregateRoot<ShiftId>
{
    public string Name { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    private Shift() {
        Name = default!;
    }

    public Shift(ShiftId id, string name)
    : base(id)
    {
        Name = name;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string name)
    {
        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}