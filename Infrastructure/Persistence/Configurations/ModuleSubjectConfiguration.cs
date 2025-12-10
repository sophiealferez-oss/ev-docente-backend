using Domain.Entities.ModuleSubjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities.Subjects;
using Domain.Entities.Modules;

namespace Infrastructure.Persistence.Configurations;

public class ModuleSubjectConfiguration : IEntityTypeConfiguration<ModuleSubject>
{
    public void Configure(EntityTypeBuilder<ModuleSubject> builder)
    {
        builder.ToTable("module_subjects");

        builder.HasKey(ms => ms.Id);

        builder.Property(ms => ms.Id).HasConversion(
            moduleSubjectId => moduleSubjectId.Value,
            value => new ModuleSubjectId(value)).HasColumnName("id_module_subject");

        builder.Property(ms => ms.SubjectId).HasConversion(
            subjectId => subjectId.Value,
            value => new SubjectId(value)).HasColumnName("id_subject");

        builder.Property(ms => ms.ModuleId).HasConversion(
            moduleId => moduleId.Value,
            value => new ModuleId(value)).HasColumnName("id_module");

        builder.Property(ms => ms.SubjectNumber).IsRequired().HasColumnName("subject_number");

        builder.HasIndex(ms => new { ms.ModuleId, ms.SubjectNumber }).IsUnique();

        builder.Property(ms => ms.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(ms => ms.CreatedAt).HasColumnName("created_at");
        builder.Property(ms => ms.UpdatedAt).HasColumnName("updated_at");
        builder.Property(ms => ms.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(ms => ms.Subject)
            .WithMany()
            .HasForeignKey(ms => ms.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ms => ms.Module)
            .WithMany()
            .HasForeignKey(ms => ms.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}