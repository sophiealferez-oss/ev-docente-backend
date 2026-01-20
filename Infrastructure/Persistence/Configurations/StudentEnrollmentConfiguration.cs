
using Domain.Entities.Programs;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Students;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Shifts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.ValueObjects;

namespace Infrastructure.Persistence.Configurations;

public class StudentEnrollmentConfiguration : IEntityTypeConfiguration<StudentEnrollment>
{
    public void Configure(EntityTypeBuilder<StudentEnrollment> builder)
    {
        builder.ToTable("student_enrollments");

        builder.HasKey(se => se.Id);

        builder.Property(se => se.Id).HasConversion(
            studentEnrollmentId => studentEnrollmentId.Value,
            value => new StudentEnrollmentId(value)).HasColumnName("id_enrollment");

        builder.Property(se => se.StudentId).HasConversion(
            studentId => studentId.Value,
            value => new StudentId(value)).HasColumnName("id_student");

        builder.Property(se => se.ProgramId).HasConversion(
            programId => programId.Value,
            value => new ProgramId(value)).HasColumnName("id_program");

        builder.Property(se => se.PeriodId).HasConversion(
            periodId => periodId.Value,
            value => new PeriodId(value)).HasColumnName("id_period");

        builder.Property(se => se.ModuleId).HasConversion(
            moduleId => moduleId.Value,
            value => new ModuleId(value)).HasColumnName("id_module");

        builder.Property(se => se.ModuleSubjectId).HasConversion(
            moduleSubjectId => moduleSubjectId == null ? (Guid?)null : moduleSubjectId.Value,
            value => value == null ? null : new ModuleSubjectId(value.Value)).HasColumnName("id_module_subject");

        builder.Property(se => se.StudentShiftId).HasConversion(
            studentShiftId => studentShiftId.Value,
            value => new StudentShiftId(value)).HasColumnName("id_student_shift");


        builder.Property(se => se.EnrolledAt).HasColumnName("enrolled_at");


        builder.HasOne(se => se.Student)
            .WithMany()
            .HasForeignKey(se => se.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(se => se.Program)
            .WithMany()
            .HasForeignKey(se => se.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(se => se.Period)
            .WithMany()
            .HasForeignKey(se => se.PeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(se => se.Module)
            .WithMany()
            .HasForeignKey(se => se.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(se => se.ModuleSubject)
            .WithMany()
            .HasForeignKey(se => se.ModuleSubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(se => se.StudentShift)
            .WithMany()
            .HasForeignKey(se => se.StudentShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice compuesto para búsquedas frecuentes por Student y ModuleSubject
        builder.HasIndex(se => new { se.StudentId, se.ModuleSubjectId })
            .HasDatabaseName("IX_StudentEnroll_Student_ModuleSubject");

        // Valor por defecto para IsDeleted
        builder.Property(se => se.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(se => se.DeletedAt).HasColumnName("deleted_at");
    }
}
