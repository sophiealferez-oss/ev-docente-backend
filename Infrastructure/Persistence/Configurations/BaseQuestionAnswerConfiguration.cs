
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.BaseQuestions;
using Domain.Entities.EvaluationSessions;
using Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class BaseQuestionAnswerConfiguration : IEntityTypeConfiguration<BaseQuestionAnswer>
{
    public void Configure(EntityTypeBuilder<BaseQuestionAnswer> builder)
    {
        builder.ToTable("base_question_answers");

        builder.HasKey(bqa => bqa.Id);

        builder.Property(bqa => bqa.Id).HasConversion(
            baseQuestionAnswerId => baseQuestionAnswerId.Value,
            value => new BaseQuestionAnswerId(value)).HasColumnName("id_answer_base");

        builder.Property(bqa => bqa.EvaluationSessionId).HasConversion(
            evaluationSessionId => evaluationSessionId.Value,
            value => new EvaluationSessionId(value)).HasColumnName("id_evaluation_session");

        builder.Property(bqa => bqa.BaseQuestionId).HasConversion(
            baseQuestionId => baseQuestionId.Value,
            value => new BaseQuestionId(value)).HasColumnName("id_base_question");

        builder.Property(bqa => bqa.Score).HasConversion<ScoreConverter>().HasColumnName("score");
        builder.Property(bqa => bqa.StudentAnswer).HasConversion<StudentAnswerTextConverter>().HasColumnName("student_answer");
        builder.Property(bqa => bqa.AnsweredAt).HasColumnName("answered_at");
        builder.Property(bqa => bqa.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(bqa => bqa.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(bqa => bqa.BaseQuestion)
            .WithMany()
            .HasForeignKey(bqa => bqa.BaseQuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice en AnsweredAt para ordenamiento frecuente
        builder.HasIndex(bqa => bqa.AnsweredAt)
            .HasDatabaseName("IX_BaseQuestionAnswer_AnsweredAt");

        // Constraint único para prevenir respuestas duplicadas
        builder.HasIndex(bqa => new { bqa.EvaluationSessionId, bqa.BaseQuestionId })
            .IsUnique()
            .HasFilter("\"is_deleted\" = false")
            .HasDatabaseName("IX_BaseQuestionAnswer_Session_Question_Unique");
    }
}
