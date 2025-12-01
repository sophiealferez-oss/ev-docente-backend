
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class PeriodConfiguration : IEntityTypeConfiguration<Period>
{
    public void Configure(EntityTypeBuilder<Period> builder)
    {
        builder.ToTable("periods");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasConversion(
            periodId => periodId.Value,
            value => new PeriodId(value)).HasColumnName("id_period");

        builder.Property(p => p.ProgramId).HasConversion(
            programId => programId.Value,
            value => new ProgramId(value)).HasColumnName("id_program");

        builder.Property(p => p.PeriodNumber).IsRequired().HasColumnName("period_number");

        builder.HasIndex(p => new { p.ProgramId, p.PeriodNumber }).IsUnique();

        builder.Property(p => p.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at");
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at");
        builder.Property(p => p.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(p => p.Program)
            .WithMany(c => c.Periods)
            .HasForeignKey(p => p.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
