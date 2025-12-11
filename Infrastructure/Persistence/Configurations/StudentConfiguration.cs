
using Domain.Entities.Students;
using Domain.Entities.Shifts;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("students");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasConversion(
            studentId => studentId.Value,
            value => new StudentId(value)).HasColumnName("id_student");

        builder.Property(s => s.ShiftId).HasConversion(
            shiftId => shiftId.Value,
            value => new ShiftId(value)).HasColumnName("id_shift");

        builder.Property(s => s.Document).HasColumnName("document");
        builder.HasIndex(s => s.Document)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false")
            .HasDatabaseName("IX_Student_Document_Unique");

        builder.Property(s => s.PhoneNumber).HasColumnName("phone_number");
        builder.HasIndex(s => s.PhoneNumber)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false")
            .HasDatabaseName("IX_Student_PhoneNumber_Unique");
        
        builder.Property(s => s.FullName).HasColumnName("full_name");
        builder.Property(s => s.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(s => s.CreatedAt).HasColumnName("created_at");
        builder.Property(s => s.UpdatedAt).HasColumnName("updated_at");
        builder.Property(s => s.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(s => s.Shift)
            .WithMany()
            .HasForeignKey(s => s.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
