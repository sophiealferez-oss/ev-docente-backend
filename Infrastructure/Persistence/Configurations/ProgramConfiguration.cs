
using Domain.Entities.Programs;
using Domain.Entities.ProgramTypes;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProgramConfiguration : IEntityTypeConfiguration<Program>
{
    public void Configure(EntityTypeBuilder<Program> builder)
    {
        builder.ToTable("programs");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasConversion(
            programId => programId.Value,
            value => new ProgramId(value)).HasColumnName("id_program");

        builder.Property(c => c.ProgramTypeId).HasConversion(
            programTypeId => programTypeId.Value,
            value => new ProgramTypeId(value)).HasColumnName("id_program_type");

        builder.Property(c => c.Name).IsRequired().HasColumnName("name");
        builder.Property(c => c.TotalPeriods).IsRequired().HasColumnName("total_periods");
        builder.Property(c => c.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
        builder.Property(c => c.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(c => c.ProgramType)
            .WithMany()
            .HasForeignKey(c => c.ProgramTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
