using FlashCoffee.Domain.QuestionAggregator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashCoffee.Infrastructure.Persistence.Configuration;

public class QuestionCategoryEntityTypeConfiguration : IEntityTypeConfiguration<QuestionCategory>
{
    public void Configure(EntityTypeBuilder<QuestionCategory> builder)
    {
        builder.ToTable("QuestionCategories", "fc");

        builder.HasKey(qc => qc.Id);

        builder.Property(qc => qc.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(qc => qc.Description)
            .HasMaxLength(1000);

        builder.Property(c => c.ParentId)
            .HasColumnName(nameof(QuestionCategory.ParentId));

        builder.HasOne<QuestionCategory>()
            .WithMany()
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
