using FlashCoffee.Domain.QuestionAggregator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashCoffee.Infrastructure.Persistence.Configuration;

public class QuestionEntityTypeConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions", "fc");

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Title)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(q => q.Severity)
            .HasColumnName(nameof(Question.Severity))
            .HasDefaultValue(QuestionLevel.Unknown);

        builder.Property(q => q.Type)
            .HasColumnName(nameof(Question.Type))
            .HasDefaultValue(QuestionType.SingleChoice);

        builder.Property<float[]>(q => q.EmbbededVector)
            .HasColumnName(nameof(Question.EmbbededVector))
            .HasColumnType("vector(1536)")
            .IsRequired();

        builder.Property(q => q.CreatedAt)
            .HasColumnName(nameof(Question.CreatedAt))
            .IsRequired();

        builder.Property(q => q.CreatedBy)
            .HasColumnName(nameof(Question.CreatedBy))
            .IsRequired();

        builder.Property(q => q.UpdatedAt)
            .HasColumnName(nameof(Question.UpdatedAt));

        builder.Property(q => q.UpdatedBy)
            .HasColumnName(nameof(Question.UpdatedBy));

        builder.OwnsMany<QuestionOption>("_options", y =>
        {
            y.WithOwner().HasForeignKey(nameof(QuestionOption.QuestionId));

            y.ToTable("QuestionOptions", "fc");

            y.HasKey(qo => qo.Id);

            y.Property(qo => qo.Text)
                .HasColumnName(nameof(QuestionOption.Text))
                .HasMaxLength(300)
                .IsRequired();
        });

        builder.OwnsMany<QuestionAnswer>("_answers", y =>
        {
            y.WithOwner().HasForeignKey(nameof(QuestionAnswer.QuestionId));

            y.ToTable("QuestionAnswers", "fc");

            y.HasKey(qo => qo.Id);

            y.Property(qo => qo.QuestionOptionId)
                .HasColumnName(nameof(QuestionAnswer.QuestionOptionId))
                .IsRequired();

            y.Property(qo => qo.Explaination)
                .HasColumnName(nameof(QuestionAnswer.Explaination))
                .HasMaxLength(300);
        });

        builder.Navigation("_answers")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        
        builder.Ignore(q => q.Answers);

        builder.Navigation("_options")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(q => q.Options);

        builder.HasOne<QuestionCategory>()
            .WithMany()
            .HasForeignKey(q => q.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany<QuestionTag>()
            .WithMany();
    }
}