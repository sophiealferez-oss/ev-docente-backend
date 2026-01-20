using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class StudentShiftConfiguration : IEntityTypeConfiguration<StudentShift>
{
    public void Configure(EntityTypeBuilder<StudentShift> builder)
    {
        builder.ToTable("StudentShifts");

        builder.HasKey(ss => ss.Id);

        builder.Property(ss => ss.Id)
            .HasConversion(id => id.Value, value => StudentShiftId.Create(value));

        builder.HasOne(ss => ss.Student)
            .WithMany(s => s.StudentShifts)
            .HasForeignKey(ss => ss.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ss => ss.Shift)
            .WithMany()
            .HasForeignKey(ss => ss.ShiftId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(ss => new { ss.StudentId, ss.ShiftId })
            .IsUnique();
    }
}