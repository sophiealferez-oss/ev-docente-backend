using Domain.Entities.Periods;
using Domain.Entities.Subjects;
using Domain.Primitives;
using ErrorOr;

namespace Domain.Entities.Modules;

public sealed class Module : AggregateRoot<ModuleId>
{
    public const int MinModuleNumber = 1;
    public const int MaxModuleNumber = 3;
    
    public PeriodId PeriodId { get; private set; }
    public int ModuleNumber { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Period Period { get; private set; } = null!;
    public ICollection<Subject> Subjects { get; private set; } = new List<Subject>();

    /// <summary>
    /// Constructor privado para EF Core
    /// </summary>
    private Module() {
        PeriodId = default!;
    }

    /// <summary>
    /// Constructor público que valida invariantes.
    /// Nota: Se mantiene público para compatibilidad con código existente,
    /// pero se recomienda usar el factory method Create() para nuevas implementaciones.
    /// </summary>
    public Module(ModuleId id, PeriodId periodId, int moduleNumber)
        : base(id)
    {
        // Validar que el número de módulo esté entre 1 y 3
        if (moduleNumber < MinModuleNumber || moduleNumber > MaxModuleNumber)
        {
            throw new ArgumentOutOfRangeException(nameof(moduleNumber), 
                $"El número de módulo debe estar entre {MinModuleNumber} y {MaxModuleNumber}.");
        }

        PeriodId = periodId;
        ModuleNumber = moduleNumber;
        IsDeleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Factory method para crear un Module con validaciones de invariantes
    /// </summary>
    public static ErrorOr<Module> Create(ModuleId id, PeriodId periodId, int moduleNumber)
    {
        if (moduleNumber < MinModuleNumber || moduleNumber > MaxModuleNumber)
        {
            return Error.Validation("Module.InvalidModuleNumber", 
                $"El número de módulo debe estar entre {MinModuleNumber} y {MaxModuleNumber}.");
        }

        return new Module(id, periodId, moduleNumber);
    }

    public ErrorOr<Success> Update(int moduleNumber)
    {
        if (moduleNumber < MinModuleNumber || moduleNumber > MaxModuleNumber)
        {
            return Error.Validation("Module.InvalidModuleNumber", 
                $"El número de módulo debe estar entre {MinModuleNumber} y {MaxModuleNumber}.");
        }

        ModuleNumber = moduleNumber;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}