using Domain.Entities.Professors;
using Domain.Entities.Shifts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
{
    public void Configure(EntityTypeBuilder<Professor> builder)
    {
        builder.ToTable("professors");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasConversion(
            professorId => professorId.Value,
            value => new ProfessorId(value)).HasColumnName("id_professor");

        builder.Property(p => p.ShiftId).HasConversion(
            shiftId => shiftId == null ? (Guid?)null : shiftId.Value,
            value => value == null ? null : new ShiftId(value.Value)).HasColumnName("id_shift");

        builder.Property(p => p.FullName).HasColumnName("full_name");
        builder.Property(p => p.Document)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("document");
        builder.Property(p => p.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at");
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at");
        builder.Property(p => p.DeletedAt).HasColumnName("deleted_at");

        builder.HasIndex(p => p.Document)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false");

        builder.HasOne(p => p.Shift)
            .WithMany()
            .HasForeignKey(p => p.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}