
using Domain.Entities.Cuts;
using Domain.Entities.ModuleSubjects;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CutConfiguration : IEntityTypeConfiguration<Cut>
{
    public void Configure(EntityTypeBuilder<Cut> builder)
    {
        builder.ToTable("cuts");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasConversion(
            cutId => cutId.Value,
            value => new CutId(value)).HasColumnName("id_cut");

        builder.Property(c => c.ModuleSubjectId).HasConversion(
            moduleSubjectId => moduleSubjectId.Value,
            value => new ModuleSubjectId(value)).HasColumnName("id_module_subject");

        builder.Property(c => c.CutNumber).IsRequired().HasColumnName("cut_number");
        builder.Property(c => c.DurationInDays).IsRequired().HasDefaultValue(7).HasColumnName("duration_in_days");
        
        // Status and date fields with snake_case naming
        builder.Property(c => c.Status).HasColumnName("status");
        builder.Property(c => c.ActiveFrom).HasColumnName("active_from");
        builder.Property(c => c.ActiveUntil).HasColumnName("active_until");
        builder.Property(c => c.ActivatedAt).HasColumnName("activated_at");
        builder.Property(c => c.FinalizedAt).HasColumnName("finalized_at");

        builder.HasIndex(c => new { c.ModuleSubjectId, c.CutNumber }).IsUnique();

        builder.Property(c => c.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
        builder.Property(c => c.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(c => c.ModuleSubject)
            .WithMany()
            .HasForeignKey(c => c.ModuleSubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice en Status para GetActiveCutAsync()
        builder.HasIndex(c => c.Status)
            .HasDatabaseName("IX_Cut_Status");

        // Índice compuesto para búsquedas frecuentes por ModuleSubject y Status
        builder.HasIndex(c => new { c.ModuleSubjectId, c.Status })
            .HasDatabaseName("IX_Cut_ModuleSubject_Status");
    }
}
