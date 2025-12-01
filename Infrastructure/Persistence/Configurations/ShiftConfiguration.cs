
using Domain.Entities.Shifts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        builder.ToTable("shifts");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasConversion(
            shiftId => shiftId.Value,
            value => new ShiftId(value)).HasColumnName("id_shift");

        builder.Property(s => s.Name).IsRequired().HasColumnName("name");
        builder.Property(s => s.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(s => s.CreatedAt).HasColumnName("created_at");
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");
        builder.Property(s => s.DeletedAt).HasColumnName("deleted_at");
    }
}
