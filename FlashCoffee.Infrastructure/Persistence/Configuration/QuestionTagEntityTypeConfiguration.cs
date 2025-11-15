using FlashCoffee.Domain.QuestionAggregator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlashCoffee.Infrastructure.Persistence.Configuration;

public class QuestionTagEntityTypeConfiguration : IEntityTypeConfiguration<QuestionTag>
{
    public void Configure(EntityTypeBuilder<QuestionTag> builder)
    {
        builder.ToTable("QuestionTags", "fc");

        builder.HasKey(qt => qt.Id);

        builder.Property(qt => qt.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(qt => qt.Description)
            .HasMaxLength(1000);
    }
}
