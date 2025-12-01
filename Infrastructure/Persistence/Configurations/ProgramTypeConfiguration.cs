
using Domain.Entities.ProgramTypes;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProgramTypeConfiguration : IEntityTypeConfiguration<ProgramType>
{
    public void Configure(EntityTypeBuilder<ProgramType> builder)
    {
        builder.ToTable("program_types");

        builder.HasKey(ct => ct.Id);

        builder.Property(ct => ct.Id).HasConversion(
            programTypeId => programTypeId.Value,
            value => new ProgramTypeId(value)).HasColumnName("id_program_type");

        builder.Property(ct => ct.Code).IsRequired().HasColumnName("code");
        builder.HasIndex(ct => ct.Code).IsUnique();

        
        builder.Property(ct => ct.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(ct => ct.CreatedAt).HasColumnName("created_at");
        builder.Property(ct => ct.UpdatedAt).HasColumnName("updated_at");
        builder.Property(ct => ct.DeletedAt).HasColumnName("deleted_at");
    }
}
