using Domain.Entities.WhatsApp;
using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class WhatsAppMessageConfiguration : IEntityTypeConfiguration<WhatsAppMessage>
{
    public void Configure(EntityTypeBuilder<WhatsAppMessage> builder)
    {
        builder.ToTable("whatsapp_messages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasConversion(
            id => id.Value,
            value => new WhatsAppMessageId(value)).HasColumnName("id_whatsapp_message");

        builder.Property(m => m.MetaMessageId)
            .HasMaxLength(100)
            .HasColumnName("meta_message_id");

        builder.Property(m => m.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("phone_number");

        builder.Property(m => m.Direction)
            .IsRequired()
            .HasColumnName("direction");

        builder.Property(m => m.Type)
            .IsRequired()
            .HasColumnName("type");

        builder.Property(m => m.Content)
            .HasMaxLength(4096)
            .HasColumnName("content");

        builder.Property(m => m.TemplateName)
            .HasMaxLength(100)
            .HasColumnName("template_name");

        builder.Property(m => m.Status)
            .IsRequired()
            .HasColumnName("status");

        builder.Property(m => m.ErrorCode)
            .HasMaxLength(50)
            .HasColumnName("error_code");

        builder.Property(m => m.ErrorMessage)
            .HasMaxLength(500)
            .HasColumnName("error_message");

        builder.Property(m => m.StudentId).HasConversion(
            studentId => studentId != null ? studentId.Value : (Guid?)null,
            value => value.HasValue ? new StudentId(value.Value) : null)
            .HasColumnName("id_student");

        builder.Property(m => m.EvaluationSessionId).HasConversion(
            evaluationSessionId => evaluationSessionId != null ? evaluationSessionId.Value : (Guid?)null,
            value => value.HasValue ? new EvaluationSessionId(value.Value) : null)
            .HasColumnName("id_evaluation_session");

        builder.Property(m => m.RetryCount)
            .HasDefaultValue(0)
            .HasColumnName("retry_count");

        builder.Property(m => m.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(m => m.SentAt)
            .HasColumnName("sent_at");

        builder.Property(m => m.DeliveredAt)
            .HasColumnName("delivered_at");

        builder.Property(m => m.ReadAt)
            .HasColumnName("read_at");

        // Relaciones
        builder.HasOne(m => m.Student)
            .WithMany()
            .HasForeignKey(m => m.StudentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(m => m.EvaluationSession)
            .WithMany()
            .HasForeignKey(m => m.EvaluationSessionId)
            .OnDelete(DeleteBehavior.SetNull);

        // Índices
        builder.HasIndex(m => m.MetaMessageId)
            .IsUnique()
            .HasFilter("\"meta_message_id\" IS NOT NULL")
            .HasDatabaseName("IX_WhatsAppMessage_MetaMessageId");

        builder.HasIndex(m => m.PhoneNumber)
            .HasDatabaseName("IX_WhatsAppMessage_PhoneNumber");

        builder.HasIndex(m => m.Status)
            .HasDatabaseName("IX_WhatsAppMessage_Status");

        builder.HasIndex(m => m.StudentId)
            .HasDatabaseName("IX_WhatsAppMessage_StudentId");

        builder.HasIndex(m => m.CreatedAt)
            .HasDatabaseName("IX_WhatsAppMessage_CreatedAt");

        // Índice compuesto para obtener mensajes pendientes de reintento
        builder.HasIndex(m => new { m.Status, m.RetryCount })
            .HasDatabaseName("IX_WhatsAppMessage_Status_RetryCount");
    }
}
