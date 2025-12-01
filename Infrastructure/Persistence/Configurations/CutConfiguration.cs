
using Domain.Entities.Cuts;
using Domain.Entities.Subjects;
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

        builder.Property(c => c.SubjectId).HasConversion(
            subjectId => subjectId.Value,
            value => new SubjectId(value)).HasColumnName("id_subject");

        builder.Property(c => c.CutNumber).IsRequired().HasColumnName("cut_number");
        builder.Property(c => c.DurationInDays).IsRequired().HasDefaultValue(7).HasColumnName("duration_in_days");

        builder.HasIndex(c => new { c.SubjectId, c.CutNumber }).IsUnique();

        builder.Property(c => c.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
        builder.Property(c => c.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(c => c.Subject)
            .WithMany(s => s.Cuts)
            .HasForeignKey(c => c.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
