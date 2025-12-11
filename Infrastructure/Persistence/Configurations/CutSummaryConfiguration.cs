using Domain.Entities.CutSummaries;
using Domain.Entities.Cuts;
using Domain.Entities.Professors;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.EvaluationSessions;
using Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CutSummaryConfiguration : IEntityTypeConfiguration<CutSummary>
{
    public void Configure(EntityTypeBuilder<CutSummary> builder)
    {
        builder.ToTable("cut_summaries");

        builder.HasKey(cs => cs.Id);

        builder.Property(cs => cs.Id).HasConversion(
            cutSummaryId => cutSummaryId.Value,
            value => new CutSummaryId(value)).HasColumnName("id_cut_summary");

        builder.Property(cs => cs.CutId).HasConversion(
            cutId => cutId.Value,
            value => new CutId(value)).HasColumnName("id_cut");

        builder.Property(cs => cs.ProfessorId).HasConversion(
            professorId => professorId.Value,
            value => new ProfessorId(value)).HasColumnName("id_professor");

        builder.Property(cs => cs.ModuleSubjectId).HasConversion(
            moduleSubjectId => moduleSubjectId.Value,
            value => new ModuleSubjectId(value)).HasColumnName("id_module_subject");

        builder.Property(cs => cs.ModuleId).HasConversion(
            moduleId => moduleId.Value,
            value => new ModuleId(value)).HasColumnName("id_module");

        builder.Property(cs => cs.ProgramId).HasConversion(
            programId => programId.Value,
            value => new ProgramId(value)).HasColumnName("id_program");

        builder.Property(cs => cs.PeriodId).HasConversion(
            periodId => periodId.Value,
            value => new PeriodId(value)).HasColumnName("id_period");

        builder.Property(cs => cs.Summary)
            .HasConversion<CutSummaryValueConverter>()
            .HasMaxLength(1500)
            .IsRequired()
            .HasColumnName("summary");

        builder.Property(cs => cs.AverageScore)
            .IsRequired()
            .HasColumnName("average_score");

        builder.Property(cs => cs.TotalEvaluations)
            .IsRequired()
            .HasColumnName("total_evaluations");

        builder.Property(cs => cs.AverageScoresByCategoryJson)
            .IsRequired()
            .HasColumnName("average_scores_by_category_json");

        builder.Property(cs => cs.TotalTokens)
            .IsRequired()
            .HasDefaultValue(0)
            .HasColumnName("total_tokens");

        builder.Property(cs => cs.CreatedAt).HasColumnName("created_at");

        // Relationships
        builder.HasOne(cs => cs.Cut)
            .WithMany()
            .HasForeignKey(cs => cs.CutId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cs => cs.Professor)
            .WithMany()
            .HasForeignKey(cs => cs.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cs => cs.ModuleSubject)
            .WithMany()
            .HasForeignKey(cs => cs.ModuleSubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cs => cs.Module)
            .WithMany()
            .HasForeignKey(cs => cs.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cs => cs.Program)
            .WithMany()
            .HasForeignKey(cs => cs.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cs => cs.Period)
            .WithMany()
            .HasForeignKey(cs => cs.PeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        // Many-to-many relationship with EvaluationSessions
        builder.HasMany(cs => cs.EvaluationSessions)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "cut_summary_evaluation_sessions",
                j => j.HasOne<EvaluationSession>()
                    .WithMany()
                    .HasForeignKey("id_evaluation_session")
                    .OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<CutSummary>()
                    .WithMany()
                    .HasForeignKey("id_cut_summary")
                    .OnDelete(DeleteBehavior.Restrict),
                j =>
                {
                    j.HasKey("id_cut_summary", "id_evaluation_session");
                });

        // Index for unique constraint
        builder.HasIndex(cs => new { cs.CutId, cs.ProfessorId, cs.ModuleSubjectId, cs.ModuleId, cs.ProgramId, cs.PeriodId })
            .IsUnique()
            .HasDatabaseName("IX_CutSummary_Cut_Professor_ModuleSubject_Module_Program_Period");
    }
}







