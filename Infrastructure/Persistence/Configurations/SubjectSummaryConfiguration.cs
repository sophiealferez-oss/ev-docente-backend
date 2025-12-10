using Domain.Entities.SubjectSummaries;
using Domain.Entities.ModuleSubjects;
using Domain.Entities.Professors;
using Domain.Entities.Modules;
using Domain.Entities.Programs;
using Domain.Entities.Periods;
using Domain.Entities.CutSummaries;
using Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class SubjectSummaryConfiguration : IEntityTypeConfiguration<SubjectSummary>
{
    public void Configure(EntityTypeBuilder<SubjectSummary> builder)
    {
        builder.ToTable("subject_summaries");

        builder.HasKey(ss => ss.Id);

        builder.Property(ss => ss.Id).HasConversion(
            subjectSummaryId => subjectSummaryId.Value,
            value => new SubjectSummaryId(value)).HasColumnName("id_subject_summary");

        builder.Property(ss => ss.ModuleSubjectId).HasConversion(
            moduleSubjectId => moduleSubjectId.Value,
            value => new ModuleSubjectId(value)).HasColumnName("id_module_subject");

        builder.Property(ss => ss.ProfessorId).HasConversion(
            professorId => professorId.Value,
            value => new ProfessorId(value)).HasColumnName("id_professor");

        builder.Property(ss => ss.ModuleId).HasConversion(
            moduleId => moduleId.Value,
            value => new ModuleId(value)).HasColumnName("id_module");

        builder.Property(ss => ss.ProgramId).HasConversion(
            programId => programId.Value,
            value => new ProgramId(value)).HasColumnName("id_program");

        builder.Property(ss => ss.PeriodId).HasConversion(
            periodId => periodId.Value,
            value => new PeriodId(value)).HasColumnName("id_period");

        builder.Property(ss => ss.CutSummary1Id).HasConversion(
            cutSummaryId => cutSummaryId == null ? (Guid?)null : cutSummaryId.Value,
            value => value == null ? null : new CutSummaryId(value.Value))
            .IsRequired(false)
            .HasColumnName("id_cut_summary_1");

        builder.Property(ss => ss.CutSummary2Id).HasConversion(
            cutSummaryId => cutSummaryId == null ? (Guid?)null : cutSummaryId.Value,
            value => value == null ? null : new CutSummaryId(value.Value))
            .IsRequired(false)
            .HasColumnName("id_cut_summary_2");

        builder.Property(ss => ss.CutSummary3Id).HasConversion(
            cutSummaryId => cutSummaryId == null ? (Guid?)null : cutSummaryId.Value,
            value => value == null ? null : new CutSummaryId(value.Value))
            .IsRequired(false)
            .HasColumnName("id_cut_summary_3");

        builder.Property(ss => ss.FinalSummary)
            .HasConversion<SubjectFinalSummaryValueConverter>()
            .HasMaxLength(1500)
            .IsRequired()
            .HasColumnName("final_summary");

        builder.Property(ss => ss.TotalTokens)
            .IsRequired()
            .HasDefaultValue(0)
            .HasColumnName("total_tokens");

        builder.Property(ss => ss.CreatedAt).HasColumnName("created_at");

        // Relationships
        builder.HasOne(ss => ss.ModuleSubject)
            .WithMany()
            .HasForeignKey(ss => ss.ModuleSubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.Professor)
            .WithMany()
            .HasForeignKey(ss => ss.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.Module)
            .WithMany()
            .HasForeignKey(ss => ss.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.Program)
            .WithMany()
            .HasForeignKey(ss => ss.ProgramId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.Period)
            .WithMany()
            .HasForeignKey(ss => ss.PeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.CutSummary1)
            .WithMany()
            .HasForeignKey(ss => ss.CutSummary1Id)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.CutSummary2)
            .WithMany()
            .HasForeignKey(ss => ss.CutSummary2Id)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ss => ss.CutSummary3)
            .WithMany()
            .HasForeignKey(ss => ss.CutSummary3Id)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Index for unique constraint
        builder.HasIndex(ss => new { ss.ModuleSubjectId, ss.ProfessorId, ss.ModuleId, ss.ProgramId, ss.PeriodId })
            .IsUnique()
            .HasDatabaseName("IX_SubjectSummary_ModuleSubject_Professor_Module_Program_Period");
    }
}

