
using Domain.Entities.Modules;
using Domain.Entities.Periods;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> builder)
    {
        builder.ToTable("modules");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasConversion(
            moduleId => moduleId.Value,
            value => new ModuleId(value)).HasColumnName("id_module");

        builder.Property(m => m.PeriodId).HasConversion(
            periodId => periodId.Value,
            value => new PeriodId(value)).HasColumnName("id_period");

        builder.Property(m => m.ModuleNumber).IsRequired().HasColumnName("module_number");

        builder.HasIndex(m => new { m.PeriodId, m.ModuleNumber }).IsUnique();

        builder.Property(m => m.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(m => m.CreatedAt).HasColumnName("created_at");
        builder.Property(m => m.UpdatedAt).HasColumnName("updated_at");
        builder.Property(m => m.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(m => m.Period)
            .WithMany(p => p.Modules)
            .HasForeignKey(m => m.PeriodId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
