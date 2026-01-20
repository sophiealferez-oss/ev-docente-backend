using Domain.Entities.Students;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.Modules;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Cuts;
using Domain.Entities.Professors;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Shifts;
using Domain.Primitives;
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.ValueObjects;
using Domain.DomainEvents.EvaluationSession;
using ErrorOr;
using Domain.DomainErrors;

namespace Domain.Entities.EvaluationSessions;

public sealed class EvaluationSession : AggregateRoot<EvaluationSessionId>
{
    // Relaciones prevalidadas (campos principales)
    public StudentEnrollmentId StudentEnrollmentId { get; private set; }
    public ProfessorSubjectId ProfessorSubjectId { get; private set; }

    // Campos individuales (derivados de las relaciones para compatibilidad)
    public StudentId StudentId { get; private set; }
    public ProgramId ProgramId { get; private set; }
    public PeriodId PeriodId { get; private set; }
    public ModuleId ModuleId { get; private set; }
    public ModuleSubjectId ModuleSubjectId { get; private set; }
    public CutId CutId { get; private set; }
    public ProfessorId ProfessorId { get; private set; }
    public ShiftId ShiftId { get; private set; }  // Nuevo campo
    public DateTime RegisteredAt { get; private set; }
    public DateTime? ScheduledDateTime { get; private set; }
    public DateTime? ScheduleExpiresAt { get; private set; }
    public string Status { get; private set; }
    public EvaluationSummary Summary { get; private set; } = null!;
    public int TotalTokens { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    // Relaciones prevalidadas
    public StudentEnrollment StudentEnrollment { get; private set; } = null!;
    public ProfessorSubject ProfessorSubject { get; private set; } = null!;

    // Relaciones individuales (para compatibilidad y acceso directo)
    public Student Student { get; private set; } = null!;
    public Cut Cut { get; private set; } = null!;
    public Program Program { get; private set; } = null!;
    public Period Period { get; private set; } = null!;
    public Domain.Entities.Modules.Module Module { get; private set; } = null!;
    public ModuleSubject ModuleSubject { get; private set; } = null!;
    public Professor Professor { get; private set; } = null!;
    public Shift Shift { get; private set; } = null!;  // Nueva relación

    public ICollection<BaseQuestionAnswer> BaseQuestionAnswers { get; private set; } = new List<BaseQuestionAnswer>();
    public ICollection<CustomQuestionAnswer> CustomQuestionAnswers { get; private set; } = new List<CustomQuestionAnswer>();
    public ICollection<CustomQuestion> CustomQuestions { get; private set; } = new List<CustomQuestion>();

    private EvaluationSession() {
        StudentEnrollmentId = default!;
        ProfessorSubjectId = default!;
        StudentId = default!;
        ProgramId = default!;
        PeriodId = default!;
        ModuleId = default!;
        ModuleSubjectId = default!;
        CutId = default!;
        ProfessorId = default!;
        ShiftId = default!;  // Nuevo campo
        Status = default!;
    }

    private EvaluationSession(
        EvaluationSessionId id,
        StudentEnrollmentId studentEnrollmentId,
        ProfessorSubjectId professorSubjectId,
        CutId cutId,
        StudentId studentId,
        ProgramId programId,
        PeriodId periodId,
        ModuleId moduleId,
        ModuleSubjectId moduleSubjectId,
        ProfessorId professorId,
        ShiftId shiftId)
        : base(id)
    {
        StudentEnrollmentId = studentEnrollmentId;
        ProfessorSubjectId = professorSubjectId;
        CutId = cutId;
        StudentId = studentId;
        ProgramId = programId;
        PeriodId = periodId;
        ModuleId = moduleId;
        ModuleSubjectId = moduleSubjectId;
        ProfessorId = professorId;
        ShiftId = shiftId;  // Nuevo campo
        RegisteredAt = DateTime.UtcNow;
        ScheduledDateTime = null;
        ScheduleExpiresAt = null;
        Status = EvaluationSessionStatus.Scheduled;
        TotalTokens = 0;
        IsDeleted = false;
    }

    public static ErrorOr<EvaluationSession> Create(
        EvaluationSessionId id,
        StudentEnrollmentId studentEnrollmentId,
        ProfessorSubjectId professorSubjectId,
        CutId cutId,
        StudentId studentId,
        ProgramId programId,
        PeriodId periodId,
        ModuleId moduleId,
        ModuleSubjectId moduleSubjectId,
        ProfessorId professorId,
        ShiftId shiftId)
    {
        var evaluationSession = new EvaluationSession(
            id,
            studentEnrollmentId,
            professorSubjectId,
            cutId,
            studentId,
            programId,
            periodId,
            moduleId,
            moduleSubjectId,
            professorId,
            shiftId);

        // Emitir evento de dominio
        evaluationSession.AddDomainEvent(new EvaluationSessionCreatedDomainEvent(
            id,
            studentId.Value,
            professorId.Value,
            moduleSubjectId.Value));

        return evaluationSession;
    }

    public ErrorOr<Success> UpdateStatus(string status)
    {
        // Validar que el estado sea válido
        if (!EvaluationSessionStatus.IsValid(status))
        {
            return Errors.EvaluationSession.InvalidStatus;
        }

        Status = status;

        return Result.Success;
    }

    public ErrorOr<Success> UpdateSummary(string summary)
    {
        var summaryResult = EvaluationSummary.Create(summary);
        if (summaryResult.IsError)
        {
            return summaryResult.Errors;
        }

        Summary = summaryResult.Value;

        return Result.Success;
    }

    public void ScheduleEvaluation(DateTime scheduledDateTimeUtc, DateTime? expiresAtUtc = null)
    {
        var normalizedScheduled = DateTime.SpecifyKind(scheduledDateTimeUtc, DateTimeKind.Utc);
        ScheduledDateTime = normalizedScheduled;
        ScheduleExpiresAt = expiresAtUtc.HasValue
            ? DateTime.SpecifyKind(expiresAtUtc.Value, DateTimeKind.Utc)
            : normalizedScheduled;
        // Cuando se programa una evaluación, el estado debe ser SCHEDULED
        if (Status != EvaluationSessionStatus.InProgress && Status != EvaluationSessionStatus.Completed)
        {
            Status = EvaluationSessionStatus.Scheduled;
        }
    }

    public void MarkAsInProgress()
    {
        if (Status == EvaluationSessionStatus.Scheduled)
        {
            Status = EvaluationSessionStatus.InProgress;
        }
    }

    public ErrorOr<Success> ValidateAccess(DateTime? utcNow = null)
    {
        if (ScheduledDateTime == null)
        {
            return Errors.EvaluationSession.NotScheduled;
        }

        var now = utcNow ?? DateTime.UtcNow;
        var scheduledUtc = DateTime.SpecifyKind(ScheduledDateTime.Value, DateTimeKind.Utc);
        var expiresUtc = ScheduleExpiresAt.HasValue
            ? DateTime.SpecifyKind(ScheduleExpiresAt.Value, DateTimeKind.Utc)
            : scheduledUtc;

        if (now < scheduledUtc)
        {
            return Errors.EvaluationSession.NotYetAvailable;
        }

        if (now > expiresUtc)
        {
            return Errors.EvaluationSession.SessionExpired;
        }

        // Si llegamos aquí, es el mismo día y ya pasó la hora programada
        // Cambiar estado automáticamente de SCHEDULED a IN_PROGRESS si aplica
        if (Status == EvaluationSessionStatus.Scheduled)
        {
            MarkAsInProgress();
        }

        // Solo se puede acceder si está en estado IN_PROGRESS
        if (!EvaluationSessionStatus.CanAccess(Status))
        {
            if (Status == EvaluationSessionStatus.Scheduled)
            {
                return Errors.EvaluationSession.NotYetAvailable;
            }
            if (Status == EvaluationSessionStatus.Completed)
            {
                return Errors.EvaluationSession.AlreadyCompleted;
            }
            return Errors.EvaluationSession.InvalidStatusForAccess;
        }

        return Result.Success;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    // Propiedad para acceso al valor primitivo (necesario para EF Core)
    public string SummaryValue => Summary?.Value ?? string.Empty;

    public void AddTokens(int tokens)
    {
        TotalTokens += tokens;
    }

}
