using Domain.Entities.OpenAI;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.CustomQuestions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class AiUsageLogConfiguration : IEntityTypeConfiguration<AiUsageLog>
{
    public void Configure(EntityTypeBuilder<AiUsageLog> builder)
    {
        builder.ToTable("AiUsageLogs");

        builder.HasKey(aul => aul.Id);

        builder.Property(aul => aul.Id).HasConversion(
            aiUsageLogId => aiUsageLogId.Value,
            value => new AiUsageLogId(value)).HasColumnName("Id");

        builder.Property(aul => aul.EvaluationSessionId).HasConversion(
            evaluationSessionId => evaluationSessionId!.Value,
            value => new EvaluationSessionId(value)).HasColumnName("EvaluationSessionId").IsRequired(false);

        builder.Property(aul => aul.CustomQuestionId).HasConversion(
            customQuestionId => customQuestionId!.Value,
            value => new CustomQuestionId(value)).HasColumnName("CustomQuestionId").IsRequired(false);

        builder.Property(aul => aul.Timestamp).HasColumnName("Timestamp").IsRequired();
        builder.Property(aul => aul.TaskType).HasColumnName("TaskType").HasMaxLength(100).IsRequired();
        builder.Property(aul => aul.ModelUsed).HasColumnName("ModelUsed").HasMaxLength(100).IsRequired();
        builder.Property(aul => aul.InputTokens).HasColumnName("InputTokens").IsRequired();
        builder.Property(aul => aul.OutputTokens).HasColumnName("OutputTokens").IsRequired();
        builder.Property(aul => aul.CacheReadTokens).HasColumnName("CacheReadTokens").IsRequired();
        builder.Property(aul => aul.CacheWriteTokens).HasColumnName("CacheWriteTokens").IsRequired();
        builder.Property(aul => aul.TotalTokens).HasColumnName("TotalTokens").IsRequired();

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

