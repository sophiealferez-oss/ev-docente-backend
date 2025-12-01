using Domain.Entities.Cuts;
using Domain.Entities.ShiftSchedules;
using Domain.Entities.Shifts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ShiftScheduleConfiguration : IEntityTypeConfiguration<ShiftSchedule>
{
    public void Configure(EntityTypeBuilder<ShiftSchedule> builder)
    {
        builder.ToTable("shift_schedules");

        builder.HasKey(ss => ss.Id);

        builder.Property(ss => ss.Id).HasConversion(
            shiftScheduleId => shiftScheduleId.Value,
            value => new ShiftScheduleId(value)).HasColumnName("id_shift_schedule");

        builder.Property(ss => ss.ShiftId).HasConversion(
            shiftId => shiftId.Value,
            value => new ShiftId(value)).HasColumnName("id_shift");

        builder.Property(ss => ss.CutId).HasConversion(
            cutId => cutId.Value,
            value => new CutId(value)).HasColumnName("id_cut");

        builder.Property(ss => ss.SubjectOrder)
            .IsRequired()
            .HasColumnName("subject_order");

        builder.Property(ss => ss.ScheduledDate)
            .IsRequired()
            .HasConversion(
                date => date.ToDateTime(TimeOnly.MinValue),
                dateTime => DateOnly.FromDateTime(dateTime))
            .HasColumnType("date")
            .HasColumnName("scheduled_date");

        builder.Property(ss => ss.ClassStartTime)
            .IsRequired()
            .HasConversion(
                time => time.ToTimeSpan(),
                span => TimeOnly.FromTimeSpan(span))
            .HasColumnName("class_start_time");

        builder.Property(ss => ss.ClassEndTime)
            .IsRequired()
            .HasConversion(
                time => time.ToTimeSpan(),
                span => TimeOnly.FromTimeSpan(span))
            .HasColumnName("class_end_time");

        builder.Property(ss => ss.EvaluationSendMinutesBefore)
            .IsRequired()
            .HasDefaultValue(10)
            .HasColumnName("evaluation_send_minutes_before");

        builder.Property(ss => ss.IsDeleted)
            .HasDefaultValue(false)
            .HasColumnName("is_deleted");

        builder.Property(ss => ss.IsClosed)
            .HasDefaultValue(false)
            .HasColumnName("is_closed");

        builder.Property(ss => ss.CreatedAt)
            .HasColumnName("created_at");

        builder.Property(ss => ss.UpdatedAt)
            .HasColumnName("updated_at");

        builder.Property(ss => ss.DeletedAt)
            .HasColumnName("deleted_at");

        builder.Property(ss => ss.ClosedAt)
            .HasColumnName("closed_at");

        builder.HasOne(ss => ss.Shift)
            .WithMany()
            .HasForeignKey(ss => ss.ShiftId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.Cut)
            .WithMany()
            .HasForeignKey(ss => ss.CutId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ss => new { ss.ShiftId, ss.SubjectOrder, ss.ScheduledDate })
            .IsUnique()
            .HasFilter("\"is_deleted\" = false");
    }
}

