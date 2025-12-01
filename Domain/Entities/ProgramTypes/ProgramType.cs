using Domain.Primitives;

namespace Domain.Entities.ProgramTypes;

public sealed class ProgramType : AggregateRoot<ProgramTypeId>
{
    public string Code { get; private set; }
    
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    private ProgramType() { 
        Code = default!;
    }

    public ProgramType(ProgramTypeId id, string code)
    : base(id)
    {
        Code = code;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string code)
    {
        Code = code;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}