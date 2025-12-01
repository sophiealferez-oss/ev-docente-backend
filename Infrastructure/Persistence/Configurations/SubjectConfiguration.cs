
using Domain.Entities.Modules;
using Domain.Entities.Subjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("subjects");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasConversion(
            subjectId => subjectId.Value,
            value => new SubjectId(value)).HasColumnName("id_subject");

        builder.Property(s => s.ModuleId).HasConversion(
            moduleId => moduleId.Value,
            value => new ModuleId(value)).HasColumnName("id_module");

        builder.Property(s => s.SubjectNumber).IsRequired().HasColumnName("subject_number");

        builder.HasIndex(s => new { s.ModuleId, s.SubjectNumber }).IsUnique();

        builder.Property(s => s.Name).HasColumnName("name");
        builder.Property(s => s.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(s => s.CreatedAt).HasColumnName("created_at");
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");
        builder.Property(s => s.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(s => s.Module)
            .WithMany(m => m.Subjects)
            .HasForeignKey(s => s.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
