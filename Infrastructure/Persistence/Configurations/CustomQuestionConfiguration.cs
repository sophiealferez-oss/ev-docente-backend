
using Domain.Entities.BaseQuestionAnswers;
using Domain.Entities.CustomQuestions;
using Domain.Entities.EvaluationSessions;
using Domain.Entities.Professors;
using Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CustomQuestionConfiguration : IEntityTypeConfiguration<CustomQuestion>
{
    public void Configure(EntityTypeBuilder<CustomQuestion> builder)
    {
        builder.ToTable("custom_questions");

        builder.HasKey(cq => cq.Id);

        builder.Property(cq => cq.Id).HasConversion(
            customQuestionId => customQuestionId.Value,
            value => new CustomQuestionId(value)).HasColumnName("id_custom_question");

        builder.Property(cq => cq.BaseQuestionAnswerId).HasConversion(
            baseQuestionAnswerId => baseQuestionAnswerId.Value,
            value => new BaseQuestionAnswerId(value)).HasColumnName("id_answer_base");

        builder.Property(cq => cq.ProfessorId).HasConversion(
            professorId => professorId == null ? (Guid?)null : professorId.Value,
            value => value == null ? null : new ProfessorId(value.Value)).HasColumnName("id_professor");

        builder.Property(cq => cq.EvaluationSessionId).HasConversion(
            evaluationSessionId => evaluationSessionId.Value,
            value => new EvaluationSessionId(value)).HasColumnName("id_evaluation_session");

        builder.Property(cq => cq.StatementCustom).HasConversion<CustomQuestionTextConverter>().IsRequired().HasColumnName("statement_custom");
        builder.Property(cq => cq.CreatedAt).HasColumnName("created_at");
        builder.Property(cq => cq.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(cq => cq.DeletedAt).HasColumnName("deleted_at");

        builder.HasOne(cq => cq.BaseQuestionAnswer)
            .WithMany()
            .HasForeignKey(cq => cq.BaseQuestionAnswerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cq => cq.Professor)
            .WithMany()
            .HasForeignKey(cq => cq.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cq => cq.EvaluationSession)
            .WithMany(es => es.CustomQuestions)
            .HasForeignKey(cq => cq.EvaluationSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
