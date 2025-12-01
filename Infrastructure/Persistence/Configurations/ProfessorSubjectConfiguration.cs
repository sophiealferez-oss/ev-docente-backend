
using Domain.Entities.Professors;
using Domain.Entities.ProfessorSubjects;
using Domain.Entities.Subjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProfessorSubjectConfiguration : IEntityTypeConfiguration<ProfessorSubject>
{
    public void Configure(EntityTypeBuilder<ProfessorSubject> builder)
    {
        builder.ToTable("professors_subjects");

        builder.HasKey(ps => ps.Id);

        builder.Property(ps => ps.Id).HasConversion(
            professorSubjectId => professorSubjectId.Value,
            value => new ProfessorSubjectId(value)).HasColumnName("id_professor_subject");

        builder.Property(ps => ps.ProfessorId).HasConversion(
            professorId => professorId.Value,
            value => new ProfessorId(value)).HasColumnName("id_professor");

        builder.Property(ps => ps.SubjectId).HasConversion(
            subjectId => subjectId.Value,
            value => new SubjectId(value)).HasColumnName("id_subject");

        builder.HasIndex(ps => new { ps.ProfessorId, ps.SubjectId }).IsUnique();

        builder.Property(ps => ps.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(ps => ps.CreatedAt).HasColumnName("created_at");

        builder.HasOne(ps => ps.Professor)
            .WithMany(p => p.ProfessorSubjects)
            .HasForeignKey(ps => ps.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ps => ps.Subject)
            .WithMany(s => s.ProfessorSubjects)
            .HasForeignKey(ps => ps.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
