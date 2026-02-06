using Domain.Entities.Professors;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Entities;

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

        builder.Property(p => p.FullName).HasColumnName("full_name");
        builder.Property(p => p.Document)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("document");
        builder.Property(p => p.Email)
            .HasMaxLength(150)
            .HasColumnName("email");
        builder.Property(p => p.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at");
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at");
        builder.Property(p => p.DeletedAt).HasColumnName("deleted_at");

        builder.HasIndex(p => p.Document)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false");

        builder.HasMany(p => p.ProfessorShifts)
            .WithOne(ps => ps.Professor)
            .HasForeignKey(ps => ps.ProfessorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}