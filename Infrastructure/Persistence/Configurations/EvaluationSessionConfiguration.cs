
using Domain.Entities.Programs;
using Domain.Entities.Cuts;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Entities.Professors;
using Domain.Entities.Students;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Shifts;
using Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static Domain.Entities.EvaluationSessions.EvaluationSessionStatus;

namespace Infrastructure.Persistence.Configurations;

public class EvaluationSessionConfiguration : IEntityTypeConfiguration<EvaluationSession>
{
    public void Configure(EntityTypeBuilder<EvaluationSession> builder)
    {
        builder.ToTable("evaluation_sessions");

        builder.HasKey(es => es.Id);

        builder.Property(es => es.Id).HasConversion(
            evaluationSessionId => evaluationSessionId.Value,
            value => new EvaluationSessionId(value)).HasColumnName("id_evaluation_session");

        // Relaciones prevalidadas (campos principales)
        builder.Property(es => es.StudentEnrollmentId).HasConversion(
            studentEnrollmentId => studentEnrollmentId.Value,
            value => new StudentEnrollmentId(value)).HasColumnName("id_student_enrollment");

        builder.Property(es => es.ProfessorSubjectId).HasConversion(
            professorSubjectId => professorSubjectId.Value,
            value => new ProfessorSubjectId(value)).HasColumnName("id_professor_subject");

        // Campos individuales (para compatibilidad)
        builder.Property(es => es.StudentId).HasConversion(
            studentId => studentId.Value,
            value => new StudentId(value)).HasColumnName("id_student");

        builder.Property(es => es.ProgramId).HasConversion(
            programId => programId.Value,
            value => new ProgramId(value)).HasColumnName("id_program");

        builder.Property(es => es.PeriodId).HasConversion(
            periodId => periodId.Value,
            value => new PeriodId(value)).HasColumnName("id_period");

        builder.Property(es => es.ModuleId).HasConversion(
            moduleId => moduleId.Value,
            value => new ModuleId(value)).HasColumnName("id_module");

        builder.Property(es => es.ModuleSubjectId).HasConversion(
            moduleSubjectId => moduleSubjectId.Value,
            value => new ModuleSubjectId(value)).HasColumnName("id_module_subject");

        builder.Property(es => es.CutId).HasConversion(
            cutId => cutId.Value,
            value => new CutId(value)).HasColumnName("id_cut");

        builder.Property(es => es.ProfessorId).HasConversion(
            professorId => professorId.Value,
            value => new ProfessorId(value)).HasColumnName("id_professor");

        builder.Property(es => es.ShiftId).HasConversion(
            shiftId => shiftId.Value,
            value => new ShiftId(value)).HasColumnName("id_shift");

        builder.Property(es => es.RegisteredAt).HasColumnName("registered_at");
        builder.Property(es => es.ScheduledDateTime).HasColumnName("scheduled_date_time");
        builder.Property(es => es.ScheduleExpiresAt).HasColumnName("schedule_expires_at");
        builder.Property(es => es.Status).HasDefaultValue(EvaluationSessionStatus.Scheduled).HasColumnName("status");
        builder.Property(es => es.Summary)
            .HasConversion<EvaluationSummaryConverter>()
            .HasMaxLength(800)
            .IsRequired(false)  // Allow nulls
            .HasColumnName("summary");
        builder.Property(es => es.TotalTokens).HasDefaultValue(0).HasColumnName("total_tokens");
        builder.Property(es => es.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(es => es.DeletedAt).HasColumnName("deleted_at");

        // Relaciones prevalidadas (principales)
        builder.HasOne(es => es.StudentEnrollment)
            .WithMany()
            .HasForeignKey(es => es.StudentEnrollmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(es => es.ProfessorSubject)
            .WithMany()
            .HasForeignKey(es => es.ProfessorSubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relaciones individuales (para compatibilidad y acceso directo)
        builder.HasOne(es => es.Student)
            .WithMany()
            .HasForeignKey(es => es.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(es => es.Program)
            .WithMany()
            .HasForeignKey(es => es.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(es => es.Period)
            .WithMany()
            .HasForeignKey(es => es.PeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(es => es.Module)
            .WithMany()
            .HasForeignKey(es => es.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(es => es.ModuleSubject)
            .WithMany()
            .HasForeignKey(es => es.ModuleSubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(es => es.Cut)
            .WithMany()
            .HasForeignKey(es => es.CutId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(es => es.Professor)
            .WithMany()
            .HasForeignKey(es => es.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(es => es.Shift)
            .WithMany()
            .HasForeignKey(es => es.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice en ScheduledDateTime para queries del EvaluationSchedulerService
        builder.HasIndex(es => es.ScheduledDateTime)
            .HasDatabaseName("IX_EvalSession_ScheduledDateTime");

        // Índice en Status para filtros frecuentes
        builder.HasIndex(es => es.Status)
            .HasDatabaseName("IX_EvalSession_Status");

        // Índice compuesto para búsquedas de sesiones únicas
        builder.HasIndex(es => new { es.StudentEnrollmentId, es.CutId })
            .IsUnique()
            .HasFilter("\"is_deleted\" = false")
            .HasDatabaseName("IX_EvalSession_StudentEnrollment_Cut_Unique");
    }
}
