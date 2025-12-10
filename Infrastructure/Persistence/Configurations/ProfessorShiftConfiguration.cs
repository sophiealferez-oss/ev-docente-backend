using Domain.Entities;
using Domain.Entities.Professors;
using Domain.Entities.Shifts;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ProfessorShiftConfiguration : IEntityTypeConfiguration<ProfessorShift>
{
    public void Configure(EntityTypeBuilder<ProfessorShift> builder)
    {
        builder.ToTable("professor_shifts");

        builder.HasKey(ps => ps.Id);

        builder.Property(ps => ps.Id).HasConversion(
            id => id.Value,
            value => ProfessorShiftId.Create(value)).HasColumnName("id_professor_shift");

        builder.Property(ps => ps.ProfessorId).HasConversion(
            id => id.Value,
            value => new ProfessorId(value)).HasColumnName("id_professor");

        builder.Property(ps => ps.ShiftId).HasConversion(
            id => id.Value,
            value => new ShiftId(value)).HasColumnName("id_shift");

        // Relaciones
        builder.HasOne(ps => ps.Professor)
            .WithMany(p => p.ProfessorShifts)
            .HasForeignKey(ps => ps.ProfessorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ps => ps.Shift)
            .WithMany()
            .HasForeignKey(ps => ps.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}