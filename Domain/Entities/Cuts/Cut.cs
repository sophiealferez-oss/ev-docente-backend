using Domain.Entities.ModuleSubjects;
using Domain.Primitives;
using Domain.DomainErrors;
using Domain.DomainEvents.Cut;
using ErrorOr;

namespace Domain.Entities.Cuts;

public sealed class Cut : AggregateRoot<CutId>
{
    public const int MinCutNumber = 1;
    public const int MaxCutNumber = 3;
    public const int DefaultDurationInDays = 7;
    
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

    /// <summary>
    /// Constructor privado para EF Core
    /// </summary>
    private Cut() {
        ModuleSubjectId = default!;
        Status = CutStatuses.Pending;
    }

    /// <summary>
    /// Constructor privado usado por el factory method
    /// </summary>
    private Cut(CutId id, ModuleSubjectId moduleSubjectId, int cutNumber, int durationInDays)
        : base(id)
    {
        ModuleSubjectId = moduleSubjectId;
        CutNumber = cutNumber;
        DurationInDays = durationInDays;
        IsDeleted = false;
        Status = CutStatuses.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Factory method para crear un Cut con validaciones de invariantes
    /// </summary>
    public static ErrorOr<Cut> Create(CutId id, ModuleSubjectId moduleSubjectId, int cutNumber, int durationInDays = DefaultDurationInDays)
    {
        // Validar que el número de corte esté entre 1 y 3
        if (cutNumber < MinCutNumber || cutNumber > MaxCutNumber)
        {
            return Errors.Cut.CutNumberInvalidRange;
        }

        // Validar que la duración sea positiva
        if (durationInDays <= 0)
        {
            return Error.Validation("Cut.InvalidDuration", "La duración en días debe ser mayor a 0.");
        }

        var cut = new Cut(id, moduleSubjectId, cutNumber, durationInDays);
        
        // Emitir evento de dominio
        cut.AddDomainEvent(new CutCreatedDomainEvent(id, moduleSubjectId.Value, cutNumber));
        
        return cut;
    }

    /// <summary>
    /// Actualiza los datos del corte con validaciones
    /// </summary>
    public ErrorOr<Success> Update(int cutNumber, int? durationInDays = null)
    {
        // Validar que el número de corte esté entre 1 y 3
        if (cutNumber < MinCutNumber || cutNumber > MaxCutNumber)
        {
            return Errors.Cut.CutNumberInvalidRange;
        }

        // Validar duración si se proporciona
        if (durationInDays.HasValue && durationInDays.Value <= 0)
        {
            return Error.Validation("Cut.InvalidDuration", "La duración en días debe ser mayor a 0.");
        }

        CutNumber = cutNumber;
        if (durationInDays.HasValue)
        {
            DurationInDays = durationInDays.Value;
        }
        UpdatedAt = DateTime.UtcNow;

        // Emitir evento de dominio
        AddDomainEvent(new CutUpdatedDomainEvent(Id, ModuleSubjectId.Value, cutNumber));

        return Result.Success;
    }

    /// <summary>
    /// Activa el corte. No se puede activar un corte ya cerrado.
    /// </summary>
    public ErrorOr<Success> Activate(DateTime? activeFromUtc = null, DateTime? activeUntilUtc = null)
    {
        // No se puede activar un corte ya cerrado
        if (Status == CutStatuses.Closed)
        {
            return Error.Validation("Cut.AlreadyClosed", "No se puede activar un corte que ya ha sido cerrado.");
        }

        // No se puede activar un corte ya activo
        if (Status == CutStatuses.Active)
        {
            return Error.Validation("Cut.AlreadyActive", "El corte ya se encuentra activo.");
        }

        Status = CutStatuses.Active;
        ActiveFrom = activeFromUtc ?? DateTime.UtcNow;
        ActiveUntil = activeUntilUtc;
        ActivatedAt = DateTime.UtcNow;
        FinalizedAt = null;

        return Result.Success;
    }

    /// <summary>
    /// Finaliza el corte. No se puede finalizar un corte que no está activo.
    /// </summary>
    public ErrorOr<Success> FinalizeCut(DateTime? finalizedAtUtc = null)
    {
        // No se puede finalizar un corte que no está activo
        if (Status != CutStatuses.Active)
        {
            return Error.Validation("Cut.NotActive", "Solo se puede finalizar un corte activo.");
        }

        Status = CutStatuses.Closed;
        FinalizedAt = finalizedAtUtc ?? DateTime.UtcNow;
        ActiveUntil = FinalizedAt;

        return Result.Success;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}
