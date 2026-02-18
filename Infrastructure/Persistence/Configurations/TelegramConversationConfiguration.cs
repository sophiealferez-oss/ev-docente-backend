using Domain.Entities.Telegram;
using Domain.Entities.Students;
using Domain.Entities.EvaluationSessions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class TelegramConversationConfiguration : IEntityTypeConfiguration<TelegramConversation>
{
    public void Configure(EntityTypeBuilder<TelegramConversation> builder)
    {
        builder.ToTable("telegram_conversations");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasConversion(
            id => id.Value,
            value => new TelegramConversationId(value)).HasColumnName("id_telegram_conversation");

        builder.Property(c => c.ChatId)
            .IsRequired()
            .HasColumnName("chat_id");

        builder.Property(c => c.Username)
            .HasMaxLength(100)
            .HasColumnName("username");

        builder.Property(c => c.FirstName)
            .HasMaxLength(100)
            .HasColumnName("first_name");

        builder.Property(c => c.StudentId).HasConversion(
            studentId => studentId != null ? studentId.Value : (Guid?)null,
            value => value.HasValue ? new StudentId(value.Value) : null)
            .HasColumnName("id_student");

        builder.Property(c => c.CurrentEvaluationSessionId).HasConversion(
            id => id != null ? id.Value : (Guid?)null,
            value => value.HasValue ? new EvaluationSessionId(value.Value) : null)
            .HasColumnName("id_current_evaluation_session");

        builder.Property(c => c.State).IsRequired().HasColumnName("state");
        builder.Property(c => c.CurrentQuestionId).HasColumnName("current_question_id");
        builder.Property(c => c.CurrentQuestionType).HasMaxLength(20).HasColumnName("current_question_type");
        builder.Property(c => c.QuestionIndex).HasDefaultValue(0).HasColumnName("question_index");
        builder.Property(c => c.TotalQuestions).HasDefaultValue(0).HasColumnName("total_questions");
        builder.Property(c => c.ConversationStartedAt).HasColumnName("conversation_started_at");
        builder.Property(c => c.LastMessageAt).HasColumnName("last_message_at");
        builder.Property(c => c.EvaluationExpiresAt).HasColumnName("evaluation_expires_at");
        builder.Property(c => c.CreatedAt).IsRequired().HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");

        // Campos de auto-registro
        builder.Property(c => c.RegistrationFullName).HasMaxLength(100).HasColumnName("registration_full_name");
        builder.Property(c => c.RegistrationDocument).HasMaxLength(20).HasColumnName("registration_document");
        builder.Property(c => c.RegistrationModuleSubjectId).HasColumnName("registration_module_subject_id");
        builder.Property(c => c.RegistrationSubjectName).HasMaxLength(200).HasColumnName("registration_subject_name");
        builder.Property(c => c.RegistrationProgramName).HasMaxLength(200).HasColumnName("registration_program_name");

        // Relaciones
        builder.HasOne(c => c.Student).WithMany().HasForeignKey(c => c.StudentId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(c => c.CurrentEvaluationSession).WithMany().HasForeignKey(c => c.CurrentEvaluationSessionId).OnDelete(DeleteBehavior.SetNull);

        // Índices
        builder.HasIndex(c => c.ChatId).IsUnique().HasDatabaseName("IX_TelegramConversation_ChatId_Unique");
        builder.HasIndex(c => c.StudentId).HasDatabaseName("IX_TelegramConversation_StudentId");
        builder.HasIndex(c => c.State).HasDatabaseName("IX_TelegramConversation_State");
        builder.HasIndex(c => c.LastMessageAt).HasDatabaseName("IX_TelegramConversation_LastMessageAt");
        builder.HasIndex(c => new { c.State, c.LastMessageAt }).HasDatabaseName("IX_TelegramConversation_State_LastMessageAt");
    }
}
