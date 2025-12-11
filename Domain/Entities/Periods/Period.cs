using Domain.Entities.Programs;
using Domain.Entities.Modules;
using Domain.Primitives;
using ErrorOr;

namespace Domain.Entities.Periods;

public sealed class Period : AggregateRoot<PeriodId>
{
    public const int MinPeriodNumber = 1;
    
    public ProgramId ProgramId { get; private set; }
    public int PeriodNumber { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Program Program { get; private set; } = null!;
    public ICollection<Module> Modules { get; private set; } = new List<Module>();

    /// <summary>
    /// Constructor privado para EF Core
    /// </summary>
    private Period() {
        ProgramId = default!;
    }

    /// <summary>
    /// Constructor público que valida invariantes.
    /// Nota: Se mantiene público para compatibilidad con código existente,
    /// pero se recomienda usar el factory method Create() para nuevas implementaciones.
    /// </summary>
    public Period(PeriodId id, ProgramId programId, int periodNumber)
        : base(id)
    {
        // Validar que el número de período sea positivo
        if (periodNumber < MinPeriodNumber)
        {
            throw new ArgumentOutOfRangeException(nameof(periodNumber), 
                "El número de período debe ser mayor o igual a 1.");
        }

        ProgramId = programId;
        PeriodNumber = periodNumber;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Factory method para crear un Period con validaciones de invariantes
    /// </summary>
    public static ErrorOr<Period> Create(PeriodId id, ProgramId programId, int periodNumber)
    {
        if (periodNumber < MinPeriodNumber)
        {
            return Error.Validation("Period.InvalidPeriodNumber", 
                "El número de período debe ser mayor o igual a 1.");
        }

        return new Period(id, programId, periodNumber);
    }

    public ErrorOr<Success> Update(int periodNumber)
    {
        if (periodNumber < MinPeriodNumber)
        {
            return Error.Validation("Period.InvalidPeriodNumber", 
                "El número de período debe ser mayor o igual a 1.");
        }

        PeriodNumber = periodNumber;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}