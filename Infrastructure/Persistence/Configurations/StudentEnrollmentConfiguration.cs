
using Domain.Entities.Programs;
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Domain.Entities.StudentEnrollments;
using Domain.Entities.Students;
using Domain.Entities.Subjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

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

        builder.Property(se => se.SubjectId).HasConversion(
            subjectId => subjectId == null ? (Guid?)null : subjectId.Value,
            value => value == null ? null : new SubjectId(value.Value)).HasColumnName("id_subject");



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

        builder.HasOne(se => se.Subject)
            .WithMany()
            .HasForeignKey(se => se.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
