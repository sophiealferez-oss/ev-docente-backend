
using Domain.Entities.CustomQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CustomQuestionAnswerConfiguration : IEntityTypeConfiguration<CustomQuestionAnswer>
{
    public void Configure(EntityTypeBuilder<CustomQuestionAnswer> builder)
    {
        builder.ToTable("custom_question_answers");

        builder.HasKey(cqa => cqa.Id);

        builder.Property(cqa => cqa.Id).HasConversion(
            customQuestionAnswerId => customQuestionAnswerId.Value,
            value => new CustomQuestionAnswerId(value)).HasColumnName("id_answer_custom");

        builder.Property(cqa => cqa.EvaluationSessionId).HasConversion(
            evaluationSessionId => evaluationSessionId.Value,
            value => new EvaluationSessionId(value)).HasColumnName("id_evaluation_session");

        builder.Property(cqa => cqa.CustomQuestionId).HasConversion(
            customQuestionId => customQuestionId.Value,
            value => new CustomQuestionId(value)).HasColumnName("id_custom_question");

        builder.Property(cqa => cqa.StudentAnswer).HasConversion<StudentAnswerTextConverter>().HasColumnName("student_answer");
        builder.Property(cqa => cqa.AnsweredAt).HasColumnName("answered_at");
        builder.Property(cqa => cqa.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(cqa => cqa.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(cqa => cqa.CustomQuestion)
            .WithMany()
            .HasForeignKey(cqa => cqa.CustomQuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Constraint único para prevenir respuestas duplicadas a preguntas personalizadas
        builder.HasIndex(cqa => new { cqa.EvaluationSessionId, cqa.CustomQuestionId })
            .IsUnique()
            .HasFilter("\"is_deleted\" = false")
            .HasDatabaseName("IX_CustomQuestionAnswer_Session_Question_Unique");
    }
}
