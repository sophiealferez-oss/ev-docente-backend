
using Domain.Entities.Professors;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.ProfessorSubjects;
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

        builder.Property(ps => ps.ModuleSubjectId).HasConversion(
            moduleSubjectId => moduleSubjectId.Value,
            value => new ModuleSubjectId(value)).HasColumnName("id_module_subject");

        // Índice único con filtro de soft delete para prevenir duplicados en registros activos
        builder.HasIndex(ps => new { ps.ProfessorId, ps.ModuleSubjectId })
            .IsUnique()
            .HasFilter("\"is_deleted\" = false")
            .HasDatabaseName("IX_ProfSubject_Professor_ModuleSubject_Unique");

        builder.Property(ps => ps.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(ps => ps.DeletedAt).HasColumnName("deleted_at");
        builder.Property(ps => ps.CreatedAt).HasColumnName("created_at");

        builder.HasOne(ps => ps.Professor)
            .WithMany(p => p.ProfessorSubjects)
            .HasForeignKey(ps => ps.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ps => ps.ModuleSubject)
            .WithMany()
            .HasForeignKey(ps => ps.ModuleSubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
