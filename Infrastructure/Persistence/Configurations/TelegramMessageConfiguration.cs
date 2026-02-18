using Domain.Entities.Telegram;
using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TelegramMessageConfiguration : IEntityTypeConfiguration<TelegramMessage>
{
    public void Configure(EntityTypeBuilder<TelegramMessage> builder)
    {
        builder.ToTable("telegram_messages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasConversion(
            id => id.Value,
            value => new TelegramMessageId(value)).HasColumnName("id_telegram_message");

        builder.Property(m => m.TelegramMessageIdValue).HasColumnName("telegram_message_id");
        builder.Property(m => m.ChatId).IsRequired().HasColumnName("chat_id");
        builder.Property(m => m.Direction).IsRequired().HasColumnName("direction");
        builder.Property(m => m.Type).IsRequired().HasColumnName("type");
        builder.Property(m => m.Content).HasMaxLength(4096).HasColumnName("content");
        builder.Property(m => m.Status).IsRequired().HasColumnName("status");
        builder.Property(m => m.ErrorCode).HasMaxLength(50).HasColumnName("error_code");
        builder.Property(m => m.ErrorMessage).HasMaxLength(500).HasColumnName("error_message");

        builder.Property(m => m.StudentId).HasConversion(
            studentId => studentId != null ? studentId.Value : (Guid?)null,
            value => value.HasValue ? new StudentId(value.Value) : null)
            .HasColumnName("id_student");

        builder.Property(m => m.EvaluationSessionId).HasConversion(
            id => id != null ? id.Value : (Guid?)null,
            value => value.HasValue ? new EvaluationSessionId(value.Value) : null)
            .HasColumnName("id_evaluation_session");

        builder.Property(m => m.RetryCount).HasDefaultValue(0).HasColumnName("retry_count");
        builder.Property(m => m.CreatedAt).IsRequired().HasColumnName("created_at");
        builder.Property(m => m.SentAt).HasColumnName("sent_at");
        builder.Property(m => m.DeliveredAt).HasColumnName("delivered_at");
        builder.Property(m => m.ReadAt).HasColumnName("read_at");

        // Relaciones
        builder.HasOne(m => m.Student).WithMany().HasForeignKey(m => m.StudentId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(m => m.EvaluationSession).WithMany().HasForeignKey(m => m.EvaluationSessionId).OnDelete(DeleteBehavior.SetNull);

        // Índices
        builder.HasIndex(m => m.TelegramMessageIdValue).HasDatabaseName("IX_TelegramMessage_TelegramMessageId");
        builder.HasIndex(m => m.ChatId).HasDatabaseName("IX_TelegramMessage_ChatId");
        builder.HasIndex(m => m.Status).HasDatabaseName("IX_TelegramMessage_Status");
        builder.HasIndex(m => m.StudentId).HasDatabaseName("IX_TelegramMessage_StudentId");
        builder.HasIndex(m => m.CreatedAt).HasDatabaseName("IX_TelegramMessage_CreatedAt");
    }
}
