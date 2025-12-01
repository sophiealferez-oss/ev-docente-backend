
using Domain.Entities.BaseQuestions;
using Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class BaseQuestionConfiguration : IEntityTypeConfiguration<BaseQuestion>
{
    public void Configure(EntityTypeBuilder<BaseQuestion> builder)
    {
        builder.ToTable("base_questions");

        builder.HasKey(bq => bq.Id);

        builder.Property(bq => bq.Id).HasConversion(
            baseQuestionId => baseQuestionId.Value,
            value => new BaseQuestionId(value)).HasColumnName("id_base_question");

        builder.Property(bq => bq.Statement).HasConversion<BaseQuestionTextConverter>().IsRequired().HasColumnName("statement");
        builder.Property(bq => bq.Order).IsRequired().HasColumnName("order");
        builder.Property(bq => bq.QuestionType).IsRequired().HasColumnName("question_type");
        builder.Property(bq => bq.CutNumber).IsRequired().HasColumnName("cut_number");

        builder.Property(bq => bq.IsDeleted).HasDefaultValue(false).HasColumnName("is_deleted");
        builder.Property(bq => bq.CreatedAt).HasColumnName("created_at");
        builder.Property(bq => bq.UpdatedAt).HasColumnName("updated_at");
        builder.Property(bq => bq.DeletedAt).HasColumnName("deleted_at");
    }
}
