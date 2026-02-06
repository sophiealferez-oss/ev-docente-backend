using Domain.Entities.WhatsApp;
using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class WhatsAppConversationConfiguration : IEntityTypeConfiguration<WhatsAppConversation>
{
    public void Configure(EntityTypeBuilder<WhatsAppConversation> builder)
    {
        builder.ToTable("whatsapp_conversations");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasConversion(
            id => id.Value,
            value => new WhatsAppConversationId(value)).HasColumnName("id_whatsapp_conversation");

        builder.Property(c => c.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20)
            .HasColumnName("phone_number");

        builder.Property(c => c.StudentId).HasConversion(
            studentId => studentId != null ? studentId.Value : (Guid?)null,
            value => value.HasValue ? new StudentId(value.Value) : null)
            .HasColumnName("id_student");

        builder.Property(c => c.CurrentEvaluationSessionId).HasConversion(
            evaluationSessionId => evaluationSessionId != null ? evaluationSessionId.Value : (Guid?)null,
            value => value.HasValue ? new EvaluationSessionId(value.Value) : null)
            .HasColumnName("id_current_evaluation_session");

        builder.Property(c => c.State)
            .IsRequired()
            .HasColumnName("state");

        builder.Property(c => c.CurrentQuestionId)
            .HasColumnName("current_question_id");

        builder.Property(c => c.CurrentQuestionType)
            .HasMaxLength(20)
            .HasColumnName("current_question_type");

        builder.Property(c => c.QuestionIndex)
            .HasDefaultValue(0)
            .HasColumnName("question_index");

        builder.Property(c => c.TotalQuestions)
            .HasDefaultValue(0)
            .HasColumnName("total_questions");

        builder.Property(c => c.ConversationStartedAt)
            .HasColumnName("conversation_started_at");

        builder.Property(c => c.LastMessageAt)
            .HasColumnName("last_message_at");

        builder.Property(c => c.MetaWindowExpiresAt)
            .HasColumnName("meta_window_expires_at");

        builder.Property(c => c.EvaluationExpiresAt)
            .HasColumnName("evaluation_expires_at");

        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at");

        // Campos de auto-registro
        builder.Property(c => c.RegistrationFullName)
            .HasMaxLength(100)
            .HasColumnName("registration_full_name");

        builder.Property(c => c.RegistrationDocument)
            .HasMaxLength(20)
            .HasColumnName("registration_document");

        builder.Property(c => c.RegistrationModuleSubjectId)
            .HasColumnName("registration_module_subject_id");

        builder.Property(c => c.RegistrationSubjectName)
            .HasMaxLength(200)
            .HasColumnName("registration_subject_name");

        builder.Property(c => c.RegistrationProgramName)
            .HasMaxLength(200)
            .HasColumnName("registration_program_name");

        // Relaciones
        builder.HasOne(c => c.Student)
            .WithMany()
            .HasForeignKey(c => c.StudentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(c => c.CurrentEvaluationSession)
            .WithMany()
            .HasForeignKey(c => c.CurrentEvaluationSessionId)
            .OnDelete(DeleteBehavior.SetNull);

        // Índices
        // Una sola conversación activa por número de teléfono
        builder.HasIndex(c => c.PhoneNumber)
            .IsUnique()
            .HasDatabaseName("IX_WhatsAppConversation_PhoneNumber_Unique");

        builder.HasIndex(c => c.StudentId)
            .HasDatabaseName("IX_WhatsAppConversation_StudentId");

        builder.HasIndex(c => c.State)
            .HasDatabaseName("IX_WhatsAppConversation_State");

        builder.HasIndex(c => c.LastMessageAt)
            .HasDatabaseName("IX_WhatsAppConversation_LastMessageAt");

        // Índice compuesto para buscar conversaciones activas expiradas
        builder.HasIndex(c => new { c.State, c.LastMessageAt })
            .HasDatabaseName("IX_WhatsAppConversation_State_LastMessageAt");
    }
}
