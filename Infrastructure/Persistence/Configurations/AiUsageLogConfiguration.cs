using Domain.Entities.OpenAI;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.CustomQuestions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AiUsageLogConfiguration : IEntityTypeConfiguration<AiUsageLog>
{
    public void Configure(EntityTypeBuilder<AiUsageLog> builder)
    {
        builder.ToTable("ai_usage_logs");

        builder.HasKey(aul => aul.Id);

        builder.Property(aul => aul.Id).HasConversion(
            aiUsageLogId => aiUsageLogId.Value,
            value => new AiUsageLogId(value)).HasColumnName("id");

        builder.Property(aul => aul.EvaluationSessionId).HasConversion(
            evaluationSessionId => evaluationSessionId!.Value,
            value => new EvaluationSessionId(value)).HasColumnName("id_evaluation_session").IsRequired(false);

        builder.Property(aul => aul.CustomQuestionId).HasConversion(
            customQuestionId => customQuestionId!.Value,
            value => new CustomQuestionId(value)).HasColumnName("id_custom_question").IsRequired(false);

        builder.Property(aul => aul.Timestamp).HasColumnName("timestamp").IsRequired();
        builder.Property(aul => aul.TaskType).HasColumnName("task_type").HasMaxLength(100).IsRequired();
        builder.Property(aul => aul.ModelUsed).HasColumnName("model_used").HasMaxLength(100).IsRequired();
        builder.Property(aul => aul.InputTokens).HasColumnName("input_tokens").IsRequired();
        builder.Property(aul => aul.OutputTokens).HasColumnName("output_tokens").IsRequired();
        builder.Property(aul => aul.CacheReadTokens).HasColumnName("cache_read_tokens").IsRequired();
        builder.Property(aul => aul.CacheWriteTokens).HasColumnName("cache_write_tokens").IsRequired();
        builder.Property(aul => aul.TotalTokens).HasColumnName("total_tokens").IsRequired();

        builder.HasOne(aul => aul.EvaluationSession)
            .WithMany()
            .HasForeignKey(aul => aul.EvaluationSessionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(aul => aul.CustomQuestion)
            .WithMany()
            .HasForeignKey(aul => aul.CustomQuestionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
